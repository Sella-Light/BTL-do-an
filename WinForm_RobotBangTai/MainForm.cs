using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RobotBangTai
{
    /// <summary>
    /// Giao dien dieu khien canh tay robot 3 bac tu do + bang tai phan loai mau.
    /// - Giao dien (vi tri, kich thuoc nut...) nam trong MainForm.Designer.cs:
    ///   mo bang Visual Studio Designer de keo tha / chinh sua.
    /// - File nay chi chua phan XU LY: ket noi, gui lenh, nhan du lieu.
    /// Giao tiep voi ESP32 dong thoi qua USB va Bluetooth (ca hai la cong COM), moi lenh 1 dong.
    /// Lenh gui qua duong "dang dung"; duong con lai du phong, tu chuyen khi duong chinh loi.
    /// </summary>
    public partial class MainForm : Form
    {
        // ---------------- Ket noi kep USB + Bluetooth ----------------
        private class LinkSlot
        {
            public ILink Link;
            public CheckBox Enable;
            public Label State;
            public DateTime LastRx = DateTime.MinValue;
            public DateTime LastTry = DateTime.MinValue;
            public bool Connecting;
            public bool FailLogged;
            // "Khoe" = dang mo va nhan duoc du lieu (STAT moi 200ms) trong 2 giay gan nhat
            public bool Healthy
            {
                get { return Link.IsOpen && (DateTime.Now - LastRx).TotalMilliseconds < 2000; }
            }
        }
        private readonly SerialLink usbLink = new SerialLink("USB");
        private readonly SerialLink btLink = new SerialLink("Bluetooth");
        private LinkSlot usb, bt, active;
        private bool wantConnected = false;
        private readonly System.Windows.Forms.Timer watchdog = new System.Windows.Forms.Timer();

        // ---------------- Trang thai giao dien ----------------
        private TrackBar[] trk;
        private Label[] lblAng;
        private Label[] lblCount;
        private readonly int[] pendingAng = { -1, -1, -1, -1 };
        private readonly DateTime[] lastUserMove = new DateTime[4];
        private int pendingConvSpd = -1;
        private double[] curXYZ = null;          // toa do dau kep hien tai (tinh bang FK)
        private readonly List<Control> manualControls = new List<Control>();
        private readonly Dictionary<string, string> colRef = new Dictionary<string, string>();
        private readonly System.Windows.Forms.Timer sendTimer = new System.Windows.Forms.Timer();
        private bool loadingCfg = false;
        private bool isAuto = false;
        private string lastModeChar = "";

        public MainForm()
        {
            InitializeComponent();     // tao giao dien (MainForm.Designer.cs)
        }

        // Khoi tao phan chay that (khong dat trong constructor de Designer mo form khong bi loi)
        private void MainForm_Load(object sender, EventArgs e)
        {
            trk = new[] { trkBase, trkShoulder, trkElbow, trkGrip };
            lblAng = new[] { lblAngBase, lblAngShoulder, lblAngElbow, lblAngGrip };
            lblCount = new[] { lblCountR, lblCountG, lblCountB, lblCountX };

            // Cac control chi dung duoc o che do THU CONG
            manualControls.AddRange(new Control[] {
                trkBase, trkShoulder, trkElbow, trkGrip, btnGripOpen, btnGripClose,
                btnSavePose, btnGoto, btnSaveGripOpen, btnSaveGripClose,
                btnConvOn, btnConvOff, btnTest, btnGoXYZ });

            // Bang vi tri
            foreach (string n in new[] { "HOME", "ABOVE", "PICK", "BIN_R", "BIN_G", "BIN_B", "BIN_X", "KẸP mở/đóng" })
            {
                var it = new ListViewItem(n) { Name = n };
                it.SubItems.Add("—"); it.SubItems.Add("—"); it.SubItems.Add("—");
                lvPose.Items.Add(it);
            }

            cboPrefer.SelectedIndex = 0;
            cboPose.SelectedIndex = 0;
            cboTest.SelectedIndex = 0;

            usb = new LinkSlot { Link = usbLink, Enable = chkUsb, State = lblUsbState };
            bt = new LinkSlot { Link = btLink, Enable = chkBt, State = lblBtState };
            foreach (LinkSlot sl in new[] { usb, bt })
            {
                LinkSlot slot = sl;
                slot.Link.LineReceived += line => PostUI(() => OnLine(slot, line));
                slot.Link.Disconnected += () => PostUI(() => OnLinkLost(slot, "mất kết nối"));
            }

            watchdog.Interval = 400;
            watchdog.Tick += Watchdog_Tick;
            watchdog.Start();

            sendTimer.Interval = 60;
            sendTimer.Tick += SendTimer_Tick;
            sendTimer.Start();

            RefreshPorts();
            UpdateLinkLabels();
        }

        // =====================================================================
        //  SU KIEN NUT BAM (gan trong Designer)
        // =====================================================================
        private void btnRefresh_Click(object sender, EventArgs e) { RefreshPorts(); }
        private void btnConnect_Click(object sender, EventArgs e) { ToggleConnect(); }
        private void cboPrefer_SelectedIndexChanged(object sender, EventArgs e) { EvaluateActive(); }

        private void btnAuto_Click(object sender, EventArgs e) { Send("MODE AUTO"); }
        private void btnManual_Click(object sender, EventArgs e) { Send("MODE MANUAL"); }
        private void btnStop_Click(object sender, EventArgs e) { Send("STOP"); }
        private void btnHome_Click(object sender, EventArgs e) { Send("HOME"); }

        private void btnGripOpen_Click(object sender, EventArgs e) { Send("GRIP OPEN"); }
        private void btnGripClose_Click(object sender, EventArgs e) { Send("GRIP CLOSE"); }

        private void btnSavePose_Click(object sender, EventArgs e) { Send("SAVEPOSE " + cboPose.Text); }
        private void btnGoto_Click(object sender, EventArgs e) { Send("GOTO " + cboPose.Text); }
        private void btnSaveGripOpen_Click(object sender, EventArgs e) { Send("SAVEGRIP OPEN"); }
        private void btnSaveGripClose_Click(object sender, EventArgs e) { Send("SAVEGRIP CLOSE"); }

        private void btnConvOn_Click(object sender, EventArgs e) { Send("CONV ON"); }
        private void btnConvOff_Click(object sender, EventArgs e) { Send("CONV OFF"); }

        private void btnReadColor_Click(object sender, EventArgs e) { Send("READCOLOR"); }
        private void btnLearnR_Click(object sender, EventArgs e) { Send("LEARN R"); }
        private void btnLearnG_Click(object sender, EventArgs e) { Send("LEARN G"); }
        private void btnLearnB_Click(object sender, EventArgs e) { Send("LEARN B"); }
        private void btnTest_Click(object sender, EventArgs e) { Send("TEST " + cboTest.Text); }

        private void btnCountReset_Click(object sender, EventArgs e) { Send("COUNTRESET"); }

        // ---------------- Toa do (dong hoc nguoc) ----------------
        // Nhap X, Y, Z (cm) -> giai IK -> gui goc 3 servo xuong ESP32
        private void btnGoXYZ_Click(object sender, EventArgs e)
        {
            double x = (double)numX.Value, y = (double)numY.Value, z = (double)numZ.Value;
            string err;
            List<IkSolution> sols = Kinematics.Inverse(x, y, z, out err);
            if (sols.Count == 0)
            {
                Log("IK: không đi tới được (" + x.ToString("0.0", CultureInfo.InvariantCulture) + ", " +
                    y.ToString("0.0", CultureInfo.InvariantCulture) + ", " +
                    z.ToString("0.0", CultureInfo.InvariantCulture) + ") – " + err);
                MessageBox.Show(err, "Không giải được động học ngược", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            IkSolution best = sols[0];
            int[] a = new int[3];
            for (int i = 0; i < 3; i++) a[i] = (int)Math.Round(best.Servo[i]);
            Log(string.Format(CultureInfo.InvariantCulture,
                "IK ({0:0.0}, {1:0.0}, {2:0.0}) cm → servo đế {3}°, vai {4}°, khuỷu {5}° (khuỷu {6})",
                x, y, z, a[0], a[1], a[2], best.ElbowUp ? "trên" : "dưới"));
            for (int i = 0; i < 3; i++)
            {
                Send("SERVO " + i + " " + a[i]);
                pendingAng[i] = -1;
                lastUserMove[i] = DateTime.MinValue;   // cho phep thanh truot cap nhat theo STAT
            }
        }

        // Chep toa do hien tai vao o nhap
        private void btnCopyXYZ_Click(object sender, EventArgs e)
        {
            if (curXYZ == null) return;
            NumericUpDown[] nums = { numX, numY, numZ };
            for (int i = 0; i < 3; i++)
            {
                decimal v = (decimal)Math.Round(curXYZ[i], 1);
                nums[i].Value = Math.Max(nums[i].Minimum, Math.Min(nums[i].Maximum, v));
            }
        }
        private void btnClearLog_Click(object sender, EventArgs e) { txtLog.Clear(); }
        private void btnGetCfg_Click(object sender, EventArgs e) { Send("GETCFG"); }

        // Keo thanh truot khop (dung chung cho 4 thanh)
        private void trkJoint_Scroll(object sender, EventArgs e)
        {
            int i = Array.IndexOf(trk, sender);
            if (i < 0) return;
            pendingAng[i] = trk[i].Value;
            lastUserMove[i] = DateTime.Now;
            lblAng[i].Text = trk[i].Value + "°";
        }

        private void trkConv_Scroll(object sender, EventArgs e)
        {
            lblConvSpd.Text = trkConv.Value + "%";
            pendingConvSpd = trkConv.Value;
        }

        private void numSpeed_ValueChanged(object sender, EventArgs e)
        {
            if (!loadingCfg && trk != null)
                Send("SPEED " + numSpeed.Value.ToString(CultureInfo.InvariantCulture));
        }
        private void numTravel_ValueChanged(object sender, EventArgs e)
        {
            if (!loadingCfg && trk != null) Send("SET TRAVEL " + numTravel.Value);
        }
        private void numTol_ValueChanged(object sender, EventArgs e)
        {
            if (!loadingCfg && trk != null) Send("SET TOL " + numTol.Value);
        }

        private void lvPose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvPose.SelectedItems.Count > 0 && cboPose.Items.Contains(lvPose.SelectedItems[0].Text))
                cboPose.SelectedItem = lvPose.SelectedItems[0].Text;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            sendTimer.Stop();
            watchdog.Stop();
            if (active != null) { try { active.Link.Write("STOP\n"); } catch { } }
            wantConnected = false;
            usbLink.Close();
            btLink.Close();
        }

        // =====================================================================
        //  KET NOI KEP: USB + BLUETOOTH (ca hai deu la cong COM)
        // =====================================================================
        // Dien danh sach cong COM cho ca o USB va o Bluetooth
        private void RefreshPorts()
        {
            string[] names = SerialPort.GetPortNames();
            Array.Sort(names, (a, b) => PortNum(a).CompareTo(PortNum(b)));
            FillPortCombo(cboPort, names, 0);
            FillPortCombo(cboBtPort, names, 1);
        }
        private static int PortNum(string p)
        {
            int n;
            return int.TryParse(p.Replace("COM", ""), out n) ? n : 999;
        }
        private static void FillPortCombo(ComboBox cbo, string[] names, int defaultIndex)
        {
            string cur = cbo.Text;
            cbo.Items.Clear();
            cbo.Items.AddRange(names);
            if (cbo.Items.Contains(cur)) cbo.SelectedItem = cur;
            else if (cbo.Items.Count > defaultIndex) cbo.SelectedIndex = defaultIndex;
            else if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        private void PostUI(Action a)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(a); } catch { }
        }

        private void ToggleConnect()
        {
            if (wantConnected)
            {
                wantConnected = false;
                usbLink.Close();
                btLink.Close();
                active = null;
                btnConnect.Text = "Kết nối";
                cboPort.Enabled = cboBtPort.Enabled = true;
                Log("Đã ngắt tất cả kết nối");
                UpdateLinkLabels();
                return;
            }
            if (!chkUsb.Checked && !chkBt.Checked)
            {
                MessageBox.Show("Hãy bật ít nhất một kiểu kết nối (USB hoặc Bluetooth).", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chkUsb.Checked && chkBt.Checked && cboPort.Text == cboBtPort.Text)
            {
                MessageBox.Show("Cổng USB và cổng Bluetooth đang trùng nhau. Hãy chọn 2 cổng COM khác nhau.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            wantConnected = true;
            usb.LastTry = bt.LastTry = DateTime.MinValue;
            usb.FailLogged = bt.FailLogged = false;
            btnConnect.Text = "Ngắt kết nối";
            cboPort.Enabled = cboBtPort.Enabled = false;
            Watchdog_Tick(null, EventArgs.Empty);
        }

        // Moi 400ms: mo lai duong bi dut, phat hien duong "im lang", chon duong dang dung
        private void Watchdog_Tick(object sender, EventArgs e)
        {
            if (wantConnected)
            {
                foreach (LinkSlot slot in new[] { usb, bt })
                {
                    if (!slot.Enable.Checked)
                    {
                        if (slot.Link.IsOpen) { slot.Link.Close(); Log("Đã tắt " + slot.Link.Name); }
                        continue;
                    }
                    // Mo nhung khong nhan duoc gi > 4s (rut cap, Bluetooth mat song) -> dong de mo lai
                    if (slot.Link.IsOpen && (DateTime.Now - slot.LastRx).TotalMilliseconds > 4000)
                        OnLinkLost(slot, "không nhận được dữ liệu");
                    if (!slot.Link.IsOpen && !slot.Connecting &&
                        (DateTime.Now - slot.LastTry).TotalMilliseconds > 3000)
                        TryOpen(slot);
                }
                EvaluateActive();
            }
            UpdateLinkLabels();
        }

        private void TryOpen(LinkSlot slot)
        {
            slot.LastTry = DateTime.Now;
            if (slot == usb)
            {
                if (cboPort.SelectedItem == null) return;
                usbLink.PortName = cboPort.Text;
            }
            else
            {
                if (cboBtPort.SelectedItem == null) return;
                btLink.PortName = cboBtPort.Text;
            }
            slot.Connecting = true;
            Task.Run(() =>
            {
                string err = null;
                try { slot.Link.Open(); }
                catch (Exception ex) { err = ex.Message; }
                PostUI(() =>
                {
                    slot.Connecting = false;
                    if (!wantConnected || !slot.Enable.Checked) { slot.Link.Close(); return; }
                    if (err == null)
                    {
                        slot.LastRx = DateTime.Now;      // cho 4s de nhan du lieu dau tien
                        slot.FailLogged = false;
                        Log("Đã mở " + slot.Link.Name + " (" + slot.Link.Detail + ")");
                    }
                    else if (!slot.FailLogged)
                    {
                        Log(slot.Link.Name + " chưa kết nối được: " + err + " (sẽ tự thử lại)");
                        slot.FailLogged = true;
                    }
                    UpdateLinkLabels();
                });
            });
        }

        private void OnLinkLost(LinkSlot slot, string reason)
        {
            if (slot.Link.IsOpen) slot.Link.Close();
            if (wantConnected && slot.Enable.Checked)
                Log("⚠ " + slot.Link.Name + " " + reason + " → sẽ tự kết nối lại");
            slot.LastRx = DateTime.MinValue;
            EvaluateActive();
            UpdateLinkLabels();
        }

        private void OnLine(LinkSlot slot, string line)
        {
            slot.LastRx = DateTime.Now;
            if (active == null) EvaluateActive();
            if (slot == active) HandleLine(line);
        }

        // Chon duong dang dung: uu tien duong nguoi dung chon, neu loi thi dung duong con lai
        private void EvaluateActive()
        {
            if (usb == null || bt == null) return;
            if (!wantConnected) { active = null; return; }
            LinkSlot pref = cboPrefer.SelectedIndex == 1 ? bt : usb;
            LinkSlot other = pref == usb ? bt : usb;
            LinkSlot next = null;
            if (pref.Enable.Checked && pref.Healthy) next = pref;
            else if (other.Enable.Checked && other.Healthy) next = other;
            if (next == active) return;

            LinkSlot old = active;
            active = next;
            if (next == null)
            {
                if (old != null) Log("⚠ MẤT TẤT CẢ KẾT NỐI tới ESP32 – đang thử kết nối lại...");
            }
            else
            {
                Log(old == null
                    ? "Đang dùng " + next.Link.Name + " (" + next.Link.Detail + ")"
                    : "↪ Chuyển sang " + next.Link.Name + " (" + next.Link.Detail + ")");
                Send("GETCFG");
            }
            UpdateLinkLabels();
        }

        private void UpdateLinkLabels()
        {
            if (usb == null || bt == null) return;
            foreach (LinkSlot slot in new[] { usb, bt })
            {
                string t; Color c;
                if (!slot.Enable.Checked) { t = "tắt"; c = Color.Gray; }
                else if (!wantConnected) { t = "—"; c = Color.Gray; }
                else if (slot.Healthy) { t = slot == active ? "● đang dùng" : "● dự phòng"; c = Color.Green; }
                else if (slot.Connecting) { t = "đang nối..."; c = Color.DarkOrange; }
                else if (slot.Link.IsOpen) { t = "chờ dữ liệu"; c = Color.DarkOrange; }
                else { t = "✖ lỗi"; c = Color.Firebrick; }
                slot.State.Text = t;
                slot.State.ForeColor = c;
            }
            if (!wantConnected) { lblConn.Text = "Chưa kết nối"; lblConn.ForeColor = Color.Firebrick; }
            else if (active == null) { lblConn.Text = "Đang tìm kết nối tới ESP32..."; lblConn.ForeColor = Color.DarkOrange; }
            else
            {
                LinkSlot other = active == usb ? bt : usb;
                lblConn.Text = "Đang dùng: " + active.Link.Name + " (" + active.Link.Detail + ")  |  Dự phòng: " +
                               (other.Enable.Checked && other.Healthy ? "sẵn sàng" : "không có");
                lblConn.ForeColor = Color.Green;
            }
        }

        private void Send(string cmd)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                LinkSlot slot = active;
                if (slot == null) { Log("(không có kết nối) " + cmd); return; }
                try
                {
                    slot.Link.Write(cmd + "\n");
                    if (!cmd.StartsWith("SERVO")) Log("> " + cmd + "   [" + slot.Link.Name + "]");
                    return;
                }
                catch (Exception ex)
                {
                    Log(slot.Link.Name + " lỗi gửi: " + ex.Message);
                    OnLinkLost(slot, "lỗi gửi");      // tu chuyen duong, gui lai 1 lan
                }
            }
        }

        // Gui goc thanh truot theo nhip 60ms de khong lam ngap duong truyen
        private void SendTimer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                if (pendingAng[i] >= 0)
                {
                    Send("SERVO " + i + " " + pendingAng[i]);
                    pendingAng[i] = -1;
                }
            }
            if (pendingConvSpd >= 0)
            {
                Send("CONVSPD " + pendingConvSpd);
                pendingConvSpd = -1;
            }
        }

        // =====================================================================
        //  XU LY DU LIEU TU ESP32
        // =====================================================================
        private static int ToInt(string s)
        {
            int v;
            int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
            return v;
        }

        private void HandleLine(string line)
        {
            if (line.Length == 0) return;
            string[] p = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = p[0];

            if (cmd != "STAT" || chkShowStat.Checked) Log("< " + line);

            switch (cmd)
            {
                case "STAT":
                    if (p.Length >= 9) HandleStat(p);
                    break;

                case "COLOR":
                    if (p.Length >= 5) ShowColor(p[1], p[2], p[3], p[4]);
                    break;

                case "COUNT":
                    if (p.Length >= 5)
                    {
                        int total = 0;
                        for (int i = 0; i < 4; i++)
                        {
                            int v = ToInt(p[i + 1]);
                            lblCount[i].Text = v.ToString();
                            total += v;
                        }
                        lblTotal.Text = total.ToString();
                    }
                    break;

                case "POSE":
                    if (p.Length >= 5) SetPoseRow(p[1], p[2], p[3], p[4]);
                    break;

                case "GRIPCFG":
                    if (p.Length >= 3) SetPoseRow("KẸP mở/đóng", p[1], p[2], "");
                    break;

                case "COLREF":
                    if (p.Length >= 5)
                    {
                        colRef[p[1]] = string.Format("R={0}  G={1}  B={2}", p[2], p[3], p[4]);
                        lblColRef.Text = "Mẫu đã học (µs):" +
                            "\nĐỏ:        " + (colRef.ContainsKey("R") ? colRef["R"] : "—") +
                            "\nXanh lá:   " + (colRef.ContainsKey("G") ? colRef["G"] : "—") +
                            "\nXanh dương: " + (colRef.ContainsKey("B") ? colRef["B"] : "—");
                    }
                    break;

                case "CFG":   // CFG travel tol speed convspd
                    if (p.Length >= 5)
                    {
                        loadingCfg = true;
                        numTravel.Value = Math.Max(numTravel.Minimum, Math.Min(numTravel.Maximum, ToInt(p[1])));
                        numTol.Value = Math.Max(numTol.Minimum, Math.Min(numTol.Maximum, ToInt(p[2])));
                        decimal sp;
                        if (decimal.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out sp))
                            numSpeed.Value = Math.Max(numSpeed.Minimum, Math.Min(numSpeed.Maximum, sp));
                        int cs = Math.Max(0, Math.Min(100, ToInt(p[4])));
                        trkConv.Value = cs;
                        lblConvSpd.Text = cs + "%";
                        loadingCfg = false;
                    }
                    break;
            }
        }

        // STAT <A/M> <state> <conv> <ir> <a0> <a1> <a2> <a3>
        private void HandleStat(string[] p)
        {
            isAuto = p[1] == "A";
            if (p[1] != lastModeChar)
            {
                lastModeChar = p[1];
                foreach (Control c in manualControls) c.Enabled = !isAuto;
                btnAuto.BackColor = isAuto ? Color.LightGreen : SystemColors.Control;
                btnManual.BackColor = isAuto ? SystemColors.Control : Color.LightGreen;
            }
            lblMode.Text = "Chế độ: " + (isAuto ? "TỰ ĐỘNG" : "THỦ CÔNG");
            lblState.Text = "Trạng thái: " + p[2];
            lblConvState.Text = "Băng tải: " + (p[3] == "1" ? "ĐANG CHẠY" : "DỪNG");
            lblIR.Text = "Hồng ngoại: " + (p[4] == "1" ? "CÓ VẬT" : "trống");
            lblIR.ForeColor = p[4] == "1" ? Color.OrangeRed : SystemColors.ControlText;

            for (int i = 0; i < 4; i++)
            {
                // Khong ghi de khi nguoi dung vua keo thanh truot
                if ((DateTime.Now - lastUserMove[i]).TotalMilliseconds < 800) continue;
                int a = Math.Max(0, Math.Min(180, ToInt(p[5 + i])));
                trk[i].Value = a;
                lblAng[i].Text = a + "°";
            }

            // Dong hoc thuan: tinh toa do dau kep tu goc 3 servo (de, vai, khuyu)
            curXYZ = Kinematics.ForwardServo(new double[] { ToInt(p[5]), ToInt(p[6]), ToInt(p[7]) });
            lblCoordNow.Text = string.Format(CultureInfo.InvariantCulture,
                "X = {0:0.0}   Y = {1:0.0}   Z = {2:0.0}", curXYZ[0], curXYZ[1], curXYZ[2]);
        }

        private void ShowColor(string c, string r, string g, string b)
        {
            switch (c)
            {
                case "R": pnlColor.BackColor = Color.Red; lblColorName.Text = "ĐỎ"; lblColorName.ForeColor = Color.Red; break;
                case "G": pnlColor.BackColor = Color.LimeGreen; lblColorName.Text = "XANH LÁ"; lblColorName.ForeColor = Color.Green; break;
                case "B": pnlColor.BackColor = Color.RoyalBlue; lblColorName.Text = "XANH DƯƠNG"; lblColorName.ForeColor = Color.RoyalBlue; break;
                default: pnlColor.BackColor = Color.Gray; lblColorName.Text = "KHÁC"; lblColorName.ForeColor = Color.Gray; break;
            }
            lblRGB.Text = string.Format("R={0}  G={1}  B={2} (µs)", r, g, b);
        }

        private void SetPoseRow(string name, string a, string b, string c)
        {
            ListViewItem it = lvPose.Items[name];
            if (it == null) return;
            it.SubItems[1].Text = a;
            it.SubItems[2].Text = b;
            it.SubItems[3].Text = c;
        }

        private void Log(string msg)
        {
            if (txtLog.TextLength > 60000) txtLog.Clear();
            txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine);
        }
    }
}
