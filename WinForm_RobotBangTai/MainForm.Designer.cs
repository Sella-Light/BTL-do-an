namespace RobotBangTai
{
    partial class MainForm
    {
        /// <summary>
        /// Bien can thiet cho Designer.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Giai phong tai nguyen.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Phuong thuc ho tro Designer - co the chinh bang trinh thiet ke cua Visual Studio.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpConn = new System.Windows.Forms.GroupBox();
            this.chkUsb = new System.Windows.Forms.CheckBox();
            this.cboPort = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblUsbState = new System.Windows.Forms.Label();
            this.chkBt = new System.Windows.Forms.CheckBox();
            this.cboBtPort = new System.Windows.Forms.ComboBox();
            this.lblBtState = new System.Windows.Forms.Label();
            this.lblPreferCap = new System.Windows.Forms.Label();
            this.cboPrefer = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblConn = new System.Windows.Forms.Label();
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.btnAuto = new System.Windows.Forms.Button();
            this.btnManual = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblIR = new System.Windows.Forms.Label();
            this.lblConvState = new System.Windows.Forms.Label();
            this.grpArm = new System.Windows.Forms.GroupBox();
            this.lblJointBase = new System.Windows.Forms.Label();
            this.trkBase = new System.Windows.Forms.TrackBar();
            this.lblAngBase = new System.Windows.Forms.Label();
            this.lblJointShoulder = new System.Windows.Forms.Label();
            this.trkShoulder = new System.Windows.Forms.TrackBar();
            this.lblAngShoulder = new System.Windows.Forms.Label();
            this.lblJointElbow = new System.Windows.Forms.Label();
            this.trkElbow = new System.Windows.Forms.TrackBar();
            this.lblAngElbow = new System.Windows.Forms.Label();
            this.lblJointGrip = new System.Windows.Forms.Label();
            this.trkGrip = new System.Windows.Forms.TrackBar();
            this.lblAngGrip = new System.Windows.Forms.Label();
            this.lblSpeedCap = new System.Windows.Forms.Label();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblSpeedUnit = new System.Windows.Forms.Label();
            this.btnGripOpen = new System.Windows.Forms.Button();
            this.btnGripClose = new System.Windows.Forms.Button();
            this.grpTeach = new System.Windows.Forms.GroupBox();
            this.lblPoseCap = new System.Windows.Forms.Label();
            this.cboPose = new System.Windows.Forms.ComboBox();
            this.btnSavePose = new System.Windows.Forms.Button();
            this.btnGoto = new System.Windows.Forms.Button();
            this.btnSaveGripOpen = new System.Windows.Forms.Button();
            this.btnSaveGripClose = new System.Windows.Forms.Button();
            this.lvPose = new System.Windows.Forms.ListView();
            this.colPoseName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPoseBase = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPoseShoulder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPoseElbow = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblTeachHint = new System.Windows.Forms.Label();
            this.grpConv = new System.Windows.Forms.GroupBox();
            this.btnConvOn = new System.Windows.Forms.Button();
            this.btnConvOff = new System.Windows.Forms.Button();
            this.lblConvSpdCap = new System.Windows.Forms.Label();
            this.trkConv = new System.Windows.Forms.TrackBar();
            this.lblConvSpd = new System.Windows.Forms.Label();
            this.lblTravelCap = new System.Windows.Forms.Label();
            this.numTravel = new System.Windows.Forms.NumericUpDown();
            this.lblTravelNote = new System.Windows.Forms.Label();
            this.grpColor = new System.Windows.Forms.GroupBox();
            this.pnlColor = new System.Windows.Forms.Panel();
            this.lblColorName = new System.Windows.Forms.Label();
            this.lblRGB = new System.Windows.Forms.Label();
            this.btnReadColor = new System.Windows.Forms.Button();
            this.btnLearnR = new System.Windows.Forms.Button();
            this.btnLearnG = new System.Windows.Forms.Button();
            this.btnLearnB = new System.Windows.Forms.Button();
            this.lblColRef = new System.Windows.Forms.Label();
            this.lblTolCap = new System.Windows.Forms.Label();
            this.numTol = new System.Windows.Forms.NumericUpDown();
            this.lblTestCap = new System.Windows.Forms.Label();
            this.cboTest = new System.Windows.Forms.ComboBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.lblColorHint = new System.Windows.Forms.Label();
            this.grpCount = new System.Windows.Forms.GroupBox();
            this.lblCountCapR = new System.Windows.Forms.Label();
            this.lblCountR = new System.Windows.Forms.Label();
            this.lblCountCapG = new System.Windows.Forms.Label();
            this.lblCountG = new System.Windows.Forms.Label();
            this.lblCountCapB = new System.Windows.Forms.Label();
            this.lblCountB = new System.Windows.Forms.Label();
            this.lblCountCapX = new System.Windows.Forms.Label();
            this.lblCountX = new System.Windows.Forms.Label();
            this.lblTotalCap = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCountReset = new System.Windows.Forms.Button();
            this.grpCoord = new System.Windows.Forms.GroupBox();
            this.lblCoordCap = new System.Windows.Forms.Label();
            this.lblCoordNow = new System.Windows.Forms.Label();
            this.lblXCap = new System.Windows.Forms.Label();
            this.numX = new System.Windows.Forms.NumericUpDown();
            this.lblYCap = new System.Windows.Forms.Label();
            this.numY = new System.Windows.Forms.NumericUpDown();
            this.lblZCap = new System.Windows.Forms.Label();
            this.numZ = new System.Windows.Forms.NumericUpDown();
            this.btnGoXYZ = new System.Windows.Forms.Button();
            this.btnCopyXYZ = new System.Windows.Forms.Button();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.chkShowStat = new System.Windows.Forms.CheckBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnGetCfg = new System.Windows.Forms.Button();
            this.grpConn.SuspendLayout();
            this.grpMode.SuspendLayout();
            this.grpArm.SuspendLayout();
            this.grpTeach.SuspendLayout();
            this.grpConv.SuspendLayout();
            this.grpColor.SuspendLayout();
            this.grpCount.SuspendLayout();
            this.grpCoord.SuspendLayout();
            this.grpLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkShoulder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkElbow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkGrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkConv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTravel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZ)).BeginInit();
            this.SuspendLayout();
            // 
            // grpConn
            // 
            this.grpConn.Controls.Add(this.chkUsb);
            this.grpConn.Controls.Add(this.cboPort);
            this.grpConn.Controls.Add(this.btnRefresh);
            this.grpConn.Controls.Add(this.lblUsbState);
            this.grpConn.Controls.Add(this.chkBt);
            this.grpConn.Controls.Add(this.cboBtPort);
            this.grpConn.Controls.Add(this.lblBtState);
            this.grpConn.Controls.Add(this.lblPreferCap);
            this.grpConn.Controls.Add(this.cboPrefer);
            this.grpConn.Controls.Add(this.btnConnect);
            this.grpConn.Controls.Add(this.lblConn);
            this.grpConn.Location = new System.Drawing.Point(10, 10);
            this.grpConn.Name = "grpConn";
            this.grpConn.Size = new System.Drawing.Size(360, 150);
            this.grpConn.TabIndex = 0;
            this.grpConn.TabStop = false;
            this.grpConn.Text = "1. Kết nối (USB + Bluetooth dự phòng)";
            // 
            // chkUsb
            // 
            this.chkUsb.Checked = true;
            this.chkUsb.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUsb.Location = new System.Drawing.Point(10, 25);
            this.chkUsb.Name = "chkUsb";
            this.chkUsb.Size = new System.Drawing.Size(95, 25);
            this.chkUsb.TabIndex = 0;
            this.chkUsb.Text = "USB";
            this.chkUsb.UseVisualStyleBackColor = true;
            // 
            // cboPort
            // 
            this.cboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPort.FormattingEnabled = true;
            this.cboPort.Location = new System.Drawing.Point(110, 25);
            this.cboPort.Name = "cboPort";
            this.cboPort.Size = new System.Drawing.Size(80, 25);
            this.cboPort.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(193, 24);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(62, 58);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Làm mới cổng";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblUsbState
            // 
            this.lblUsbState.Location = new System.Drawing.Point(258, 25);
            this.lblUsbState.Name = "lblUsbState";
            this.lblUsbState.Size = new System.Drawing.Size(97, 25);
            this.lblUsbState.TabIndex = 3;
            this.lblUsbState.Text = "—";
            this.lblUsbState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkBt
            // 
            this.chkBt.Checked = true;
            this.chkBt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBt.Location = new System.Drawing.Point(10, 56);
            this.chkBt.Name = "chkBt";
            this.chkBt.Size = new System.Drawing.Size(95, 25);
            this.chkBt.TabIndex = 4;
            this.chkBt.Text = "Bluetooth";
            this.chkBt.UseVisualStyleBackColor = true;
            // 
            // cboBtPort
            // 
            this.cboBtPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBtPort.FormattingEnabled = true;
            this.cboBtPort.Location = new System.Drawing.Point(110, 56);
            this.cboBtPort.Name = "cboBtPort";
            this.cboBtPort.Size = new System.Drawing.Size(80, 25);
            this.cboBtPort.TabIndex = 5;
            // 
            // lblBtState
            // 
            this.lblBtState.Location = new System.Drawing.Point(258, 56);
            this.lblBtState.Name = "lblBtState";
            this.lblBtState.Size = new System.Drawing.Size(97, 25);
            this.lblBtState.TabIndex = 6;
            this.lblBtState.Text = "—";
            this.lblBtState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPreferCap
            // 
            this.lblPreferCap.Location = new System.Drawing.Point(10, 88);
            this.lblPreferCap.Name = "lblPreferCap";
            this.lblPreferCap.Size = new System.Drawing.Size(55, 25);
            this.lblPreferCap.TabIndex = 7;
            this.lblPreferCap.Text = "Ưu tiên:";
            this.lblPreferCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboPrefer
            // 
            this.cboPrefer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrefer.FormattingEnabled = true;
            this.cboPrefer.Items.AddRange(new object[] {
            "USB",
            "Bluetooth"});
            this.cboPrefer.Location = new System.Drawing.Point(65, 88);
            this.cboPrefer.Name = "cboPrefer";
            this.cboPrefer.Size = new System.Drawing.Size(90, 25);
            this.cboPrefer.TabIndex = 8;
            this.cboPrefer.SelectedIndexChanged += new System.EventHandler(this.cboPrefer_SelectedIndexChanged);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(240, 85);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(110, 30);
            this.btnConnect.TabIndex = 9;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblConn
            // 
            this.lblConn.ForeColor = System.Drawing.Color.Firebrick;
            this.lblConn.Location = new System.Drawing.Point(10, 118);
            this.lblConn.Name = "lblConn";
            this.lblConn.Size = new System.Drawing.Size(340, 25);
            this.lblConn.TabIndex = 10;
            this.lblConn.Text = "Chưa kết nối";
            this.lblConn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpMode
            // 
            this.grpMode.Controls.Add(this.btnAuto);
            this.grpMode.Controls.Add(this.btnManual);
            this.grpMode.Controls.Add(this.btnHome);
            this.grpMode.Controls.Add(this.btnStop);
            this.grpMode.Controls.Add(this.lblMode);
            this.grpMode.Controls.Add(this.lblState);
            this.grpMode.Controls.Add(this.lblIR);
            this.grpMode.Controls.Add(this.lblConvState);
            this.grpMode.Location = new System.Drawing.Point(10, 165);
            this.grpMode.Name = "grpMode";
            this.grpMode.Size = new System.Drawing.Size(360, 125);
            this.grpMode.TabIndex = 1;
            this.grpMode.TabStop = false;
            this.grpMode.Text = "2. Chế độ";
            // 
            // btnAuto
            // 
            this.btnAuto.Location = new System.Drawing.Point(10, 25);
            this.btnAuto.Name = "btnAuto";
            this.btnAuto.Size = new System.Drawing.Size(80, 35);
            this.btnAuto.TabIndex = 0;
            this.btnAuto.Text = "TỰ ĐỘNG";
            this.btnAuto.UseVisualStyleBackColor = true;
            this.btnAuto.Click += new System.EventHandler(this.btnAuto_Click);
            // 
            // btnManual
            // 
            this.btnManual.Location = new System.Drawing.Point(95, 25);
            this.btnManual.Name = "btnManual";
            this.btnManual.Size = new System.Drawing.Size(80, 35);
            this.btnManual.TabIndex = 1;
            this.btnManual.Text = "THỦ CÔNG";
            this.btnManual.UseVisualStyleBackColor = true;
            this.btnManual.Click += new System.EventHandler(this.btnManual_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnHome.Location = new System.Drawing.Point(180, 25);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(75, 35);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "HOMING";
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.IndianRed;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(260, 25);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 35);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "DỪNG KHẨN";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblMode
            // 
            this.lblMode.Location = new System.Drawing.Point(10, 65);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(170, 22);
            this.lblMode.TabIndex = 4;
            this.lblMode.Text = "Chế độ: —";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblState
            // 
            this.lblState.Location = new System.Drawing.Point(185, 65);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(170, 22);
            this.lblState.TabIndex = 5;
            this.lblState.Text = "Trạng thái: —";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIR
            // 
            this.lblIR.Location = new System.Drawing.Point(10, 90);
            this.lblIR.Name = "lblIR";
            this.lblIR.Size = new System.Drawing.Size(170, 22);
            this.lblIR.TabIndex = 6;
            this.lblIR.Text = "Hồng ngoại: —";
            this.lblIR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblConvState
            // 
            this.lblConvState.Location = new System.Drawing.Point(185, 90);
            this.lblConvState.Name = "lblConvState";
            this.lblConvState.Size = new System.Drawing.Size(170, 22);
            this.lblConvState.TabIndex = 7;
            this.lblConvState.Text = "Băng tải: —";
            this.lblConvState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpArm
            // 
            this.grpArm.Controls.Add(this.lblJointBase);
            this.grpArm.Controls.Add(this.trkBase);
            this.grpArm.Controls.Add(this.lblAngBase);
            this.grpArm.Controls.Add(this.lblJointShoulder);
            this.grpArm.Controls.Add(this.trkShoulder);
            this.grpArm.Controls.Add(this.lblAngShoulder);
            this.grpArm.Controls.Add(this.lblJointElbow);
            this.grpArm.Controls.Add(this.trkElbow);
            this.grpArm.Controls.Add(this.lblAngElbow);
            this.grpArm.Controls.Add(this.lblJointGrip);
            this.grpArm.Controls.Add(this.trkGrip);
            this.grpArm.Controls.Add(this.lblAngGrip);
            this.grpArm.Controls.Add(this.lblSpeedCap);
            this.grpArm.Controls.Add(this.numSpeed);
            this.grpArm.Controls.Add(this.lblSpeedUnit);
            this.grpArm.Controls.Add(this.btnGripOpen);
            this.grpArm.Controls.Add(this.btnGripClose);
            this.grpArm.Location = new System.Drawing.Point(10, 295);
            this.grpArm.Name = "grpArm";
            this.grpArm.Size = new System.Drawing.Size(360, 315);
            this.grpArm.TabIndex = 2;
            this.grpArm.TabStop = false;
            this.grpArm.Text = "3. Cánh tay (thủ công)";
            // 
            // lblJointBase
            // 
            this.lblJointBase.Location = new System.Drawing.Point(10, 30);
            this.lblJointBase.Name = "lblJointBase";
            this.lblJointBase.Size = new System.Drawing.Size(60, 25);
            this.lblJointBase.TabIndex = 0;
            this.lblJointBase.Text = "Đế";
            this.lblJointBase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trkBase
            // 
            this.trkBase.LargeChange = 10;
            this.trkBase.Location = new System.Drawing.Point(70, 25);
            this.trkBase.Maximum = 180;
            this.trkBase.Name = "trkBase";
            this.trkBase.Size = new System.Drawing.Size(220, 45);
            this.trkBase.TabIndex = 1;
            this.trkBase.TickFrequency = 15;
            this.trkBase.Value = 90;
            this.trkBase.Scroll += new System.EventHandler(this.trkJoint_Scroll);
            // 
            // lblAngBase
            // 
            this.lblAngBase.Location = new System.Drawing.Point(295, 30);
            this.lblAngBase.Name = "lblAngBase";
            this.lblAngBase.Size = new System.Drawing.Size(55, 25);
            this.lblAngBase.TabIndex = 2;
            this.lblAngBase.Text = "90°";
            this.lblAngBase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblJointShoulder
            // 
            this.lblJointShoulder.Location = new System.Drawing.Point(10, 85);
            this.lblJointShoulder.Name = "lblJointShoulder";
            this.lblJointShoulder.Size = new System.Drawing.Size(60, 25);
            this.lblJointShoulder.TabIndex = 3;
            this.lblJointShoulder.Text = "Vai";
            this.lblJointShoulder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trkShoulder
            // 
            this.trkShoulder.LargeChange = 10;
            this.trkShoulder.Location = new System.Drawing.Point(70, 80);
            this.trkShoulder.Maximum = 180;
            this.trkShoulder.Name = "trkShoulder";
            this.trkShoulder.Size = new System.Drawing.Size(220, 45);
            this.trkShoulder.TabIndex = 4;
            this.trkShoulder.TickFrequency = 15;
            this.trkShoulder.Value = 90;
            this.trkShoulder.Scroll += new System.EventHandler(this.trkJoint_Scroll);
            // 
            // lblAngShoulder
            // 
            this.lblAngShoulder.Location = new System.Drawing.Point(295, 85);
            this.lblAngShoulder.Name = "lblAngShoulder";
            this.lblAngShoulder.Size = new System.Drawing.Size(55, 25);
            this.lblAngShoulder.TabIndex = 5;
            this.lblAngShoulder.Text = "90°";
            this.lblAngShoulder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblJointElbow
            // 
            this.lblJointElbow.Location = new System.Drawing.Point(10, 140);
            this.lblJointElbow.Name = "lblJointElbow";
            this.lblJointElbow.Size = new System.Drawing.Size(60, 25);
            this.lblJointElbow.TabIndex = 6;
            this.lblJointElbow.Text = "Khuỷu";
            this.lblJointElbow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trkElbow
            // 
            this.trkElbow.LargeChange = 10;
            this.trkElbow.Location = new System.Drawing.Point(70, 135);
            this.trkElbow.Maximum = 180;
            this.trkElbow.Name = "trkElbow";
            this.trkElbow.Size = new System.Drawing.Size(220, 45);
            this.trkElbow.TabIndex = 7;
            this.trkElbow.TickFrequency = 15;
            this.trkElbow.Value = 90;
            this.trkElbow.Scroll += new System.EventHandler(this.trkJoint_Scroll);
            // 
            // lblAngElbow
            // 
            this.lblAngElbow.Location = new System.Drawing.Point(295, 140);
            this.lblAngElbow.Name = "lblAngElbow";
            this.lblAngElbow.Size = new System.Drawing.Size(55, 25);
            this.lblAngElbow.TabIndex = 8;
            this.lblAngElbow.Text = "90°";
            this.lblAngElbow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblJointGrip
            // 
            this.lblJointGrip.Location = new System.Drawing.Point(10, 195);
            this.lblJointGrip.Name = "lblJointGrip";
            this.lblJointGrip.Size = new System.Drawing.Size(60, 25);
            this.lblJointGrip.TabIndex = 9;
            this.lblJointGrip.Text = "Kẹp";
            this.lblJointGrip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trkGrip
            // 
            this.trkGrip.LargeChange = 10;
            this.trkGrip.Location = new System.Drawing.Point(70, 190);
            this.trkGrip.Maximum = 180;
            this.trkGrip.Name = "trkGrip";
            this.trkGrip.Size = new System.Drawing.Size(220, 45);
            this.trkGrip.TabIndex = 10;
            this.trkGrip.TickFrequency = 15;
            this.trkGrip.Value = 90;
            this.trkGrip.Scroll += new System.EventHandler(this.trkJoint_Scroll);
            // 
            // lblAngGrip
            // 
            this.lblAngGrip.Location = new System.Drawing.Point(295, 195);
            this.lblAngGrip.Name = "lblAngGrip";
            this.lblAngGrip.Size = new System.Drawing.Size(55, 25);
            this.lblAngGrip.TabIndex = 11;
            this.lblAngGrip.Text = "90°";
            this.lblAngGrip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSpeedCap
            // 
            this.lblSpeedCap.Location = new System.Drawing.Point(10, 245);
            this.lblSpeedCap.Name = "lblSpeedCap";
            this.lblSpeedCap.Size = new System.Drawing.Size(90, 25);
            this.lblSpeedCap.TabIndex = 12;
            this.lblSpeedCap.Text = "Tốc độ servo:";
            this.lblSpeedCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSpeed
            // 
            this.numSpeed.DecimalPlaces = 1;
            this.numSpeed.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numSpeed.Location = new System.Drawing.Point(100, 246);
            this.numSpeed.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numSpeed.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            65536});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(60, 25);
            this.numSpeed.TabIndex = 13;
            this.numSpeed.Value = new decimal(new int[] {
            15,
            0,
            0,
            65536});
            this.numSpeed.ValueChanged += new System.EventHandler(this.numSpeed_ValueChanged);
            // 
            // lblSpeedUnit
            // 
            this.lblSpeedUnit.Location = new System.Drawing.Point(165, 245);
            this.lblSpeedUnit.Name = "lblSpeedUnit";
            this.lblSpeedUnit.Size = new System.Drawing.Size(90, 25);
            this.lblSpeedUnit.TabIndex = 14;
            this.lblSpeedUnit.Text = "(độ / 20ms)";
            this.lblSpeedUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGripOpen
            // 
            this.btnGripOpen.Location = new System.Drawing.Point(10, 275);
            this.btnGripOpen.Name = "btnGripOpen";
            this.btnGripOpen.Size = new System.Drawing.Size(165, 30);
            this.btnGripOpen.TabIndex = 15;
            this.btnGripOpen.Text = "Mở kẹp";
            this.btnGripOpen.UseVisualStyleBackColor = true;
            this.btnGripOpen.Click += new System.EventHandler(this.btnGripOpen_Click);
            // 
            // btnGripClose
            // 
            this.btnGripClose.Location = new System.Drawing.Point(185, 275);
            this.btnGripClose.Name = "btnGripClose";
            this.btnGripClose.Size = new System.Drawing.Size(165, 30);
            this.btnGripClose.TabIndex = 16;
            this.btnGripClose.Text = "Đóng kẹp";
            this.btnGripClose.UseVisualStyleBackColor = true;
            this.btnGripClose.Click += new System.EventHandler(this.btnGripClose_Click);
            // 
            // grpTeach
            // 
            this.grpTeach.Controls.Add(this.lblPoseCap);
            this.grpTeach.Controls.Add(this.cboPose);
            this.grpTeach.Controls.Add(this.btnSavePose);
            this.grpTeach.Controls.Add(this.btnGoto);
            this.grpTeach.Controls.Add(this.btnSaveGripOpen);
            this.grpTeach.Controls.Add(this.btnSaveGripClose);
            this.grpTeach.Controls.Add(this.lvPose);
            this.grpTeach.Controls.Add(this.lblTeachHint);
            this.grpTeach.Location = new System.Drawing.Point(380, 10);
            this.grpTeach.Name = "grpTeach";
            this.grpTeach.Size = new System.Drawing.Size(360, 335);
            this.grpTeach.TabIndex = 3;
            this.grpTeach.TabStop = false;
            this.grpTeach.Text = "4. Dạy vị trí";
            // 
            // lblPoseCap
            // 
            this.lblPoseCap.Location = new System.Drawing.Point(10, 25);
            this.lblPoseCap.Name = "lblPoseCap";
            this.lblPoseCap.Size = new System.Drawing.Size(45, 25);
            this.lblPoseCap.TabIndex = 0;
            this.lblPoseCap.Text = "Vị trí:";
            this.lblPoseCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboPose
            // 
            this.cboPose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPose.FormattingEnabled = true;
            this.cboPose.Items.AddRange(new object[] {
            "HOME",
            "ABOVE",
            "PICK",
            "BIN_R",
            "BIN_G",
            "BIN_B",
            "BIN_X"});
            this.cboPose.Location = new System.Drawing.Point(55, 25);
            this.cboPose.Name = "cboPose";
            this.cboPose.Size = new System.Drawing.Size(90, 25);
            this.cboPose.TabIndex = 1;
            // 
            // btnSavePose
            // 
            this.btnSavePose.Location = new System.Drawing.Point(150, 24);
            this.btnSavePose.Name = "btnSavePose";
            this.btnSavePose.Size = new System.Drawing.Size(115, 27);
            this.btnSavePose.TabIndex = 2;
            this.btnSavePose.Text = "Lưu góc hiện tại";
            this.btnSavePose.UseVisualStyleBackColor = true;
            this.btnSavePose.Click += new System.EventHandler(this.btnSavePose_Click);
            // 
            // btnGoto
            // 
            this.btnGoto.Location = new System.Drawing.Point(270, 24);
            this.btnGoto.Name = "btnGoto";
            this.btnGoto.Size = new System.Drawing.Size(80, 27);
            this.btnGoto.TabIndex = 3;
            this.btnGoto.Text = "Đi tới";
            this.btnGoto.UseVisualStyleBackColor = true;
            this.btnGoto.Click += new System.EventHandler(this.btnGoto_Click);
            // 
            // btnSaveGripOpen
            // 
            this.btnSaveGripOpen.Location = new System.Drawing.Point(10, 57);
            this.btnSaveGripOpen.Name = "btnSaveGripOpen";
            this.btnSaveGripOpen.Size = new System.Drawing.Size(165, 27);
            this.btnSaveGripOpen.TabIndex = 4;
            this.btnSaveGripOpen.Text = "Lưu góc kẹp MỞ";
            this.btnSaveGripOpen.UseVisualStyleBackColor = true;
            this.btnSaveGripOpen.Click += new System.EventHandler(this.btnSaveGripOpen_Click);
            // 
            // btnSaveGripClose
            // 
            this.btnSaveGripClose.Location = new System.Drawing.Point(185, 57);
            this.btnSaveGripClose.Name = "btnSaveGripClose";
            this.btnSaveGripClose.Size = new System.Drawing.Size(165, 27);
            this.btnSaveGripClose.TabIndex = 5;
            this.btnSaveGripClose.Text = "Lưu góc kẹp ĐÓNG";
            this.btnSaveGripClose.UseVisualStyleBackColor = true;
            this.btnSaveGripClose.Click += new System.EventHandler(this.btnSaveGripClose_Click);
            // 
            // lvPose
            // 
            this.lvPose.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPoseName,
            this.colPoseBase,
            this.colPoseShoulder,
            this.colPoseElbow});
            this.lvPose.FullRowSelect = true;
            this.lvPose.GridLines = true;
            this.lvPose.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvPose.HideSelection = false;
            this.lvPose.Location = new System.Drawing.Point(10, 90);
            this.lvPose.Name = "lvPose";
            this.lvPose.Size = new System.Drawing.Size(340, 180);
            this.lvPose.TabIndex = 6;
            this.lvPose.View = System.Windows.Forms.View.Details;
            this.lvPose.SelectedIndexChanged += new System.EventHandler(this.lvPose_SelectedIndexChanged);
            // 
            // colPoseName
            // 
            this.colPoseName.Text = "Vị trí";
            this.colPoseName.Width = 110;
            // 
            // colPoseBase
            // 
            this.colPoseBase.Text = "Đế";
            this.colPoseBase.Width = 70;
            // 
            // colPoseShoulder
            // 
            this.colPoseShoulder.Text = "Vai";
            this.colPoseShoulder.Width = 70;
            // 
            // colPoseElbow
            // 
            this.colPoseElbow.Text = "Khuỷu";
            this.colPoseElbow.Width = 70;
            // 
            // lblTeachHint
            // 
            this.lblTeachHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblTeachHint.Location = new System.Drawing.Point(10, 272);
            this.lblTeachHint.Name = "lblTeachHint";
            this.lblTeachHint.Size = new System.Drawing.Size(340, 58);
            this.lblTeachHint.TabIndex = 7;
            this.lblTeachHint.Text = "Cách dạy: chỉnh thanh trượt cho tay tới đúng chỗ → chọn tên vị trí → bấm \"Lưu góc hiện tại\". ABOVE = phía trên điểm gắp, PICK = hạ xuống gắp, BIN_x = khay thả.";
            this.lblTeachHint.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // grpConv
            // 
            this.grpConv.Controls.Add(this.btnConvOn);
            this.grpConv.Controls.Add(this.btnConvOff);
            this.grpConv.Controls.Add(this.lblConvSpdCap);
            this.grpConv.Controls.Add(this.trkConv);
            this.grpConv.Controls.Add(this.lblConvSpd);
            this.grpConv.Controls.Add(this.lblTravelCap);
            this.grpConv.Controls.Add(this.numTravel);
            this.grpConv.Controls.Add(this.lblTravelNote);
            this.grpConv.Location = new System.Drawing.Point(380, 350);
            this.grpConv.Name = "grpConv";
            this.grpConv.Size = new System.Drawing.Size(360, 260);
            this.grpConv.TabIndex = 4;
            this.grpConv.TabStop = false;
            this.grpConv.Text = "5. Băng tải";
            // 
            // btnConvOn
            // 
            this.btnConvOn.Location = new System.Drawing.Point(10, 25);
            this.btnConvOn.Name = "btnConvOn";
            this.btnConvOn.Size = new System.Drawing.Size(165, 30);
            this.btnConvOn.TabIndex = 0;
            this.btnConvOn.Text = "Chạy băng";
            this.btnConvOn.UseVisualStyleBackColor = true;
            this.btnConvOn.Click += new System.EventHandler(this.btnConvOn_Click);
            // 
            // btnConvOff
            // 
            this.btnConvOff.Location = new System.Drawing.Point(185, 25);
            this.btnConvOff.Name = "btnConvOff";
            this.btnConvOff.Size = new System.Drawing.Size(165, 30);
            this.btnConvOff.TabIndex = 1;
            this.btnConvOff.Text = "Dừng băng";
            this.btnConvOff.UseVisualStyleBackColor = true;
            this.btnConvOff.Click += new System.EventHandler(this.btnConvOff_Click);
            // 
            // lblConvSpdCap
            // 
            this.lblConvSpdCap.Location = new System.Drawing.Point(10, 65);
            this.lblConvSpdCap.Name = "lblConvSpdCap";
            this.lblConvSpdCap.Size = new System.Drawing.Size(55, 25);
            this.lblConvSpdCap.TabIndex = 2;
            this.lblConvSpdCap.Text = "Tốc độ:";
            this.lblConvSpdCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trkConv
            // 
            this.trkConv.Location = new System.Drawing.Point(65, 60);
            this.trkConv.Maximum = 100;
            this.trkConv.Name = "trkConv";
            this.trkConv.Size = new System.Drawing.Size(225, 45);
            this.trkConv.TabIndex = 3;
            this.trkConv.TickFrequency = 10;
            this.trkConv.Value = 70;
            this.trkConv.Scroll += new System.EventHandler(this.trkConv_Scroll);
            // 
            // lblConvSpd
            // 
            this.lblConvSpd.Location = new System.Drawing.Point(295, 65);
            this.lblConvSpd.Name = "lblConvSpd";
            this.lblConvSpd.Size = new System.Drawing.Size(55, 25);
            this.lblConvSpd.TabIndex = 4;
            this.lblConvSpd.Text = "70%";
            this.lblConvSpd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTravelCap
            // 
            this.lblTravelCap.Location = new System.Drawing.Point(10, 110);
            this.lblTravelCap.Name = "lblTravelCap";
            this.lblTravelCap.Size = new System.Drawing.Size(250, 25);
            this.lblTravelCap.TabIndex = 5;
            this.lblTravelCap.Text = "Thời gian từ cảm biến tới điểm gắp (ms):";
            this.lblTravelCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTravel
            // 
            this.numTravel.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numTravel.Location = new System.Drawing.Point(260, 111);
            this.numTravel.Maximum = new decimal(new int[] {
            20000,
            0,
            0,
            0});
            this.numTravel.Name = "numTravel";
            this.numTravel.Size = new System.Drawing.Size(90, 25);
            this.numTravel.TabIndex = 6;
            this.numTravel.ValueChanged += new System.EventHandler(this.numTravel_ValueChanged);
            // 
            // lblTravelNote
            // 
            this.lblTravelNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblTravelNote.Location = new System.Drawing.Point(10, 140);
            this.lblTravelNote.Name = "lblTravelNote";
            this.lblTravelNote.Size = new System.Drawing.Size(340, 22);
            this.lblTravelNote.TabIndex = 7;
            this.lblTravelNote.Text = "Để 0 nếu cảm biến đặt ngay tại điểm gắp.";
            this.lblTravelNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpColor
            // 
            this.grpColor.Controls.Add(this.pnlColor);
            this.grpColor.Controls.Add(this.lblColorName);
            this.grpColor.Controls.Add(this.lblRGB);
            this.grpColor.Controls.Add(this.btnReadColor);
            this.grpColor.Controls.Add(this.btnLearnR);
            this.grpColor.Controls.Add(this.btnLearnG);
            this.grpColor.Controls.Add(this.btnLearnB);
            this.grpColor.Controls.Add(this.lblColRef);
            this.grpColor.Controls.Add(this.lblTolCap);
            this.grpColor.Controls.Add(this.numTol);
            this.grpColor.Controls.Add(this.lblTestCap);
            this.grpColor.Controls.Add(this.cboTest);
            this.grpColor.Controls.Add(this.btnTest);
            this.grpColor.Controls.Add(this.lblColorHint);
            this.grpColor.Location = new System.Drawing.Point(750, 10);
            this.grpColor.Name = "grpColor";
            this.grpColor.Size = new System.Drawing.Size(350, 335);
            this.grpColor.TabIndex = 5;
            this.grpColor.TabStop = false;
            this.grpColor.Text = "6. Cảm biến màu";
            // 
            // pnlColor
            // 
            this.pnlColor.BackColor = System.Drawing.Color.LightGray;
            this.pnlColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlColor.Location = new System.Drawing.Point(10, 25);
            this.pnlColor.Name = "pnlColor";
            this.pnlColor.Size = new System.Drawing.Size(80, 80);
            this.pnlColor.TabIndex = 0;
            // 
            // lblColorName
            // 
            this.lblColorName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblColorName.Location = new System.Drawing.Point(100, 25);
            this.lblColorName.Name = "lblColorName";
            this.lblColorName.Size = new System.Drawing.Size(240, 40);
            this.lblColorName.TabIndex = 1;
            this.lblColorName.Text = "—";
            this.lblColorName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRGB
            // 
            this.lblRGB.Location = new System.Drawing.Point(100, 68);
            this.lblRGB.Name = "lblRGB";
            this.lblRGB.Size = new System.Drawing.Size(240, 30);
            this.lblRGB.TabIndex = 2;
            this.lblRGB.Text = "R=—  G=—  B=— (µs)";
            this.lblRGB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnReadColor
            // 
            this.btnReadColor.Location = new System.Drawing.Point(10, 115);
            this.btnReadColor.Name = "btnReadColor";
            this.btnReadColor.Size = new System.Drawing.Size(100, 30);
            this.btnReadColor.TabIndex = 3;
            this.btnReadColor.Text = "Đọc màu";
            this.btnReadColor.UseVisualStyleBackColor = true;
            this.btnReadColor.Click += new System.EventHandler(this.btnReadColor_Click);
            // 
            // btnLearnR
            // 
            this.btnLearnR.BackColor = System.Drawing.Color.MistyRose;
            this.btnLearnR.Location = new System.Drawing.Point(115, 115);
            this.btnLearnR.Name = "btnLearnR";
            this.btnLearnR.Size = new System.Drawing.Size(72, 30);
            this.btnLearnR.TabIndex = 4;
            this.btnLearnR.Text = "Học ĐỎ";
            this.btnLearnR.Click += new System.EventHandler(this.btnLearnR_Click);
            // 
            // btnLearnG
            // 
            this.btnLearnG.BackColor = System.Drawing.Color.Honeydew;
            this.btnLearnG.Location = new System.Drawing.Point(192, 115);
            this.btnLearnG.Name = "btnLearnG";
            this.btnLearnG.Size = new System.Drawing.Size(75, 30);
            this.btnLearnG.TabIndex = 5;
            this.btnLearnG.Text = "Học XANH LÁ";
            this.btnLearnG.Click += new System.EventHandler(this.btnLearnG_Click);
            // 
            // btnLearnB
            // 
            this.btnLearnB.BackColor = System.Drawing.Color.AliceBlue;
            this.btnLearnB.Location = new System.Drawing.Point(272, 115);
            this.btnLearnB.Name = "btnLearnB";
            this.btnLearnB.Size = new System.Drawing.Size(70, 30);
            this.btnLearnB.TabIndex = 6;
            this.btnLearnB.Text = "Học X.DƯƠNG";
            this.btnLearnB.Click += new System.EventHandler(this.btnLearnB_Click);
            // 
            // lblColRef
            // 
            this.lblColRef.Location = new System.Drawing.Point(10, 150);
            this.lblColRef.Name = "lblColRef";
            this.lblColRef.Size = new System.Drawing.Size(330, 75);
            this.lblColRef.TabIndex = 7;
            this.lblColRef.Text = "Mẫu đã học (µs):\r\nĐỏ:        —\r\nXanh lá:   —\r\nXanh dương: —";
            this.lblColRef.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // lblTolCap
            // 
            this.lblTolCap.Location = new System.Drawing.Point(10, 228);
            this.lblTolCap.Name = "lblTolCap";
            this.lblTolCap.Size = new System.Drawing.Size(265, 25);
            this.lblTolCap.TabIndex = 8;
            this.lblTolCap.Text = "Ngưỡng sai lệch (0 = luôn chọn màu gần nhất):";
            this.lblTolCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numTol
            // 
            this.numTol.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numTol.Location = new System.Drawing.Point(275, 229);
            this.numTol.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numTol.Name = "numTol";
            this.numTol.Size = new System.Drawing.Size(65, 25);
            this.numTol.TabIndex = 9;
            this.numTol.ValueChanged += new System.EventHandler(this.numTol_ValueChanged);
            // 
            // lblTestCap
            // 
            this.lblTestCap.Location = new System.Drawing.Point(10, 268);
            this.lblTestCap.Name = "lblTestCap";
            this.lblTestCap.Size = new System.Drawing.Size(140, 25);
            this.lblTestCap.TabIndex = 10;
            this.lblTestCap.Text = "Chạy thử gắp-thả màu:";
            this.lblTestCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTest
            // 
            this.cboTest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTest.FormattingEnabled = true;
            this.cboTest.Items.AddRange(new object[] {
            "R",
            "G",
            "B",
            "X"});
            this.cboTest.Location = new System.Drawing.Point(150, 268);
            this.cboTest.Name = "cboTest";
            this.cboTest.Size = new System.Drawing.Size(60, 25);
            this.cboTest.TabIndex = 11;
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(215, 266);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(125, 28);
            this.btnTest.TabIndex = 12;
            this.btnTest.Text = "Chạy thử";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // lblColorHint
            // 
            this.lblColorHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblColorHint.Location = new System.Drawing.Point(10, 298);
            this.lblColorHint.Name = "lblColorHint";
            this.lblColorHint.Size = new System.Drawing.Size(330, 32);
            this.lblColorHint.TabIndex = 13;
            this.lblColorHint.Text = "Học màu: đặt phôi mẫu dưới cảm biến rồi bấm nút Học tương ứng.";
            this.lblColorHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpCount
            // 
            this.grpCount.Controls.Add(this.lblCountCapR);
            this.grpCount.Controls.Add(this.lblCountR);
            this.grpCount.Controls.Add(this.lblCountCapG);
            this.grpCount.Controls.Add(this.lblCountG);
            this.grpCount.Controls.Add(this.lblCountCapB);
            this.grpCount.Controls.Add(this.lblCountB);
            this.grpCount.Controls.Add(this.lblCountCapX);
            this.grpCount.Controls.Add(this.lblCountX);
            this.grpCount.Controls.Add(this.lblTotalCap);
            this.grpCount.Controls.Add(this.lblTotal);
            this.grpCount.Controls.Add(this.btnCountReset);
            this.grpCount.Location = new System.Drawing.Point(750, 350);
            this.grpCount.Name = "grpCount";
            this.grpCount.Size = new System.Drawing.Size(350, 165);
            this.grpCount.TabIndex = 6;
            this.grpCount.TabStop = false;
            this.grpCount.Text = "7. Thống kê";
            // 
            // lblCountCapR
            // 
            this.lblCountCapR.ForeColor = System.Drawing.Color.Red;
            this.lblCountCapR.Location = new System.Drawing.Point(10, 25);
            this.lblCountCapR.Name = "lblCountCapR";
            this.lblCountCapR.Size = new System.Drawing.Size(80, 35);
            this.lblCountCapR.TabIndex = 0;
            this.lblCountCapR.Text = "Đỏ:";
            this.lblCountCapR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountR
            // 
            this.lblCountR.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCountR.ForeColor = System.Drawing.Color.Red;
            this.lblCountR.Location = new System.Drawing.Point(90, 25);
            this.lblCountR.Name = "lblCountR";
            this.lblCountR.Size = new System.Drawing.Size(70, 35);
            this.lblCountR.TabIndex = 1;
            this.lblCountR.Text = "0";
            this.lblCountR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountCapG
            // 
            this.lblCountCapG.ForeColor = System.Drawing.Color.Green;
            this.lblCountCapG.Location = new System.Drawing.Point(180, 25);
            this.lblCountCapG.Name = "lblCountCapG";
            this.lblCountCapG.Size = new System.Drawing.Size(80, 35);
            this.lblCountCapG.TabIndex = 2;
            this.lblCountCapG.Text = "Xanh lá:";
            this.lblCountCapG.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountG
            // 
            this.lblCountG.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCountG.ForeColor = System.Drawing.Color.Green;
            this.lblCountG.Location = new System.Drawing.Point(260, 25);
            this.lblCountG.Name = "lblCountG";
            this.lblCountG.Size = new System.Drawing.Size(70, 35);
            this.lblCountG.TabIndex = 3;
            this.lblCountG.Text = "0";
            this.lblCountG.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountCapB
            // 
            this.lblCountCapB.ForeColor = System.Drawing.Color.Blue;
            this.lblCountCapB.Location = new System.Drawing.Point(10, 70);
            this.lblCountCapB.Name = "lblCountCapB";
            this.lblCountCapB.Size = new System.Drawing.Size(80, 35);
            this.lblCountCapB.TabIndex = 4;
            this.lblCountCapB.Text = "Xanh dương:";
            this.lblCountCapB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountB
            // 
            this.lblCountB.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCountB.ForeColor = System.Drawing.Color.Blue;
            this.lblCountB.Location = new System.Drawing.Point(90, 70);
            this.lblCountB.Name = "lblCountB";
            this.lblCountB.Size = new System.Drawing.Size(70, 35);
            this.lblCountB.TabIndex = 5;
            this.lblCountB.Text = "0";
            this.lblCountB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountCapX
            // 
            this.lblCountCapX.ForeColor = System.Drawing.Color.Gray;
            this.lblCountCapX.Location = new System.Drawing.Point(180, 70);
            this.lblCountCapX.Name = "lblCountCapX";
            this.lblCountCapX.Size = new System.Drawing.Size(80, 35);
            this.lblCountCapX.TabIndex = 6;
            this.lblCountCapX.Text = "Khác:";
            this.lblCountCapX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountX
            // 
            this.lblCountX.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCountX.ForeColor = System.Drawing.Color.Gray;
            this.lblCountX.Location = new System.Drawing.Point(260, 70);
            this.lblCountX.Name = "lblCountX";
            this.lblCountX.Size = new System.Drawing.Size(70, 35);
            this.lblCountX.TabIndex = 7;
            this.lblCountX.Text = "0";
            this.lblCountX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalCap
            // 
            this.lblTotalCap.Location = new System.Drawing.Point(10, 120);
            this.lblTotalCap.Name = "lblTotalCap";
            this.lblTotalCap.Size = new System.Drawing.Size(80, 35);
            this.lblTotalCap.TabIndex = 8;
            this.lblTotalCap.Text = "Tổng:";
            this.lblTotalCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(90, 120);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(100, 35);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCountReset
            // 
            this.btnCountReset.Location = new System.Drawing.Point(230, 125);
            this.btnCountReset.Name = "btnCountReset";
            this.btnCountReset.Size = new System.Drawing.Size(110, 30);
            this.btnCountReset.TabIndex = 10;
            this.btnCountReset.Text = "Đặt lại";
            this.btnCountReset.UseVisualStyleBackColor = true;
            this.btnCountReset.Click += new System.EventHandler(this.btnCountReset_Click);
            // 
            // grpCoord
            // 
            this.grpCoord.Controls.Add(this.lblCoordCap);
            this.grpCoord.Controls.Add(this.lblCoordNow);
            this.grpCoord.Controls.Add(this.lblXCap);
            this.grpCoord.Controls.Add(this.numX);
            this.grpCoord.Controls.Add(this.lblYCap);
            this.grpCoord.Controls.Add(this.numY);
            this.grpCoord.Controls.Add(this.lblZCap);
            this.grpCoord.Controls.Add(this.numZ);
            this.grpCoord.Controls.Add(this.btnGoXYZ);
            this.grpCoord.Controls.Add(this.btnCopyXYZ);
            this.grpCoord.Location = new System.Drawing.Point(750, 520);
            this.grpCoord.Name = "grpCoord";
            this.grpCoord.Size = new System.Drawing.Size(350, 90);
            this.grpCoord.TabIndex = 7;
            this.grpCoord.TabStop = false;
            this.grpCoord.Text = "8. Tọa độ đầu kẹp (cm)";
            // 
            // lblCoordCap
            // 
            this.lblCoordCap.Location = new System.Drawing.Point(10, 22);
            this.lblCoordCap.Name = "lblCoordCap";
            this.lblCoordCap.Size = new System.Drawing.Size(60, 24);
            this.lblCoordCap.TabIndex = 0;
            this.lblCoordCap.Text = "Hiện tại:";
            this.lblCoordCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCoordNow
            // 
            this.lblCoordNow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCoordNow.Location = new System.Drawing.Point(70, 22);
            this.lblCoordNow.Name = "lblCoordNow";
            this.lblCoordNow.Size = new System.Drawing.Size(270, 24);
            this.lblCoordNow.TabIndex = 1;
            this.lblCoordNow.Text = "X = —   Y = —   Z = —";
            this.lblCoordNow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblXCap
            // 
            this.lblXCap.Location = new System.Drawing.Point(10, 53);
            this.lblXCap.Name = "lblXCap";
            this.lblXCap.Size = new System.Drawing.Size(16, 24);
            this.lblXCap.TabIndex = 2;
            this.lblXCap.Text = "X";
            this.lblXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numX
            // 
            this.numX.DecimalPlaces = 1;
            this.numX.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numX.Location = new System.Drawing.Point(26, 54);
            this.numX.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numX.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            this.numX.Name = "numX";
            this.numX.Size = new System.Drawing.Size(55, 25);
            this.numX.TabIndex = 3;
            this.numX.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            // 
            // lblYCap
            // 
            this.lblYCap.Location = new System.Drawing.Point(85, 53);
            this.lblYCap.Name = "lblYCap";
            this.lblYCap.Size = new System.Drawing.Size(16, 24);
            this.lblYCap.TabIndex = 4;
            this.lblYCap.Text = "Y";
            this.lblYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numY
            // 
            this.numY.DecimalPlaces = 1;
            this.numY.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numY.Location = new System.Drawing.Point(101, 54);
            this.numY.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numY.Minimum = new decimal(new int[] {
            30,
            0,
            0,
            -2147483648});
            this.numY.Name = "numY";
            this.numY.Size = new System.Drawing.Size(55, 25);
            this.numY.TabIndex = 5;
            // 
            // lblZCap
            // 
            this.lblZCap.Location = new System.Drawing.Point(160, 53);
            this.lblZCap.Name = "lblZCap";
            this.lblZCap.Size = new System.Drawing.Size(16, 24);
            this.lblZCap.TabIndex = 6;
            this.lblZCap.Text = "Z";
            this.lblZCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numZ
            // 
            this.numZ.DecimalPlaces = 1;
            this.numZ.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numZ.Location = new System.Drawing.Point(176, 54);
            this.numZ.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.numZ.Name = "numZ";
            this.numZ.Size = new System.Drawing.Size(55, 25);
            this.numZ.TabIndex = 7;
            this.numZ.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnGoXYZ
            // 
            this.btnGoXYZ.Location = new System.Drawing.Point(236, 52);
            this.btnGoXYZ.Name = "btnGoXYZ";
            this.btnGoXYZ.Size = new System.Drawing.Size(55, 28);
            this.btnGoXYZ.TabIndex = 8;
            this.btnGoXYZ.Text = "Đi tới";
            this.btnGoXYZ.UseVisualStyleBackColor = true;
            this.btnGoXYZ.Click += new System.EventHandler(this.btnGoXYZ_Click);
            // 
            // btnCopyXYZ
            // 
            this.btnCopyXYZ.Location = new System.Drawing.Point(295, 52);
            this.btnCopyXYZ.Name = "btnCopyXYZ";
            this.btnCopyXYZ.Size = new System.Drawing.Size(45, 28);
            this.btnCopyXYZ.TabIndex = 9;
            this.btnCopyXYZ.Text = "Lấy";
            this.btnCopyXYZ.UseVisualStyleBackColor = true;
            this.btnCopyXYZ.Click += new System.EventHandler(this.btnCopyXYZ_Click);
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Controls.Add(this.chkShowStat);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Controls.Add(this.btnGetCfg);
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.grpLog.Location = new System.Drawing.Point(10, 615);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(1090, 160);
            this.grpLog.TabIndex = 8;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Nhật ký";
            // 
            // txtLog
            // 
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Location = new System.Drawing.Point(10, 22);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(950, 128);
            this.txtLog.TabIndex = 0;
            // 
            // chkShowStat
            // 
            this.chkShowStat.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.chkShowStat.Location = new System.Drawing.Point(970, 22);
            this.chkShowStat.Name = "chkShowStat";
            this.chkShowStat.Size = new System.Drawing.Size(110, 25);
            this.chkShowStat.TabIndex = 1;
            this.chkShowStat.Text = "Hiện STAT";
            this.chkShowStat.UseVisualStyleBackColor = true;
            // 
            // btnClearLog
            // 
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClearLog.Location = new System.Drawing.Point(970, 52);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(110, 28);
            this.btnClearLog.TabIndex = 2;
            this.btnClearLog.Text = "Xóa log";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // btnGetCfg
            // 
            this.btnGetCfg.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnGetCfg.Location = new System.Drawing.Point(970, 85);
            this.btnGetCfg.Name = "btnGetCfg";
            this.btnGetCfg.Size = new System.Drawing.Size(110, 28);
            this.btnGetCfg.TabIndex = 3;
            this.btnGetCfg.Text = "Đọc cấu hình";
            this.btnGetCfg.UseVisualStyleBackColor = true;
            this.btnGetCfg.Click += new System.EventHandler(this.btnGetCfg_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1110, 785);
            this.Controls.Add(this.grpConn);
            this.Controls.Add(this.grpMode);
            this.Controls.Add(this.grpArm);
            this.Controls.Add(this.grpTeach);
            this.Controls.Add(this.grpConv);
            this.Controls.Add(this.grpColor);
            this.Controls.Add(this.grpCount);
            this.Controls.Add(this.grpCoord);
            this.Controls.Add(this.grpLog);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.AutoScroll = true;
            this.MinimumSize = new System.Drawing.Size(640, 480);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Điều khiển cánh tay robot & băng tải phân loại màu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpConn.ResumeLayout(false);
            this.grpConn.PerformLayout();
            this.grpMode.ResumeLayout(false);
            this.grpArm.ResumeLayout(false);
            this.grpArm.PerformLayout();
            this.grpTeach.ResumeLayout(false);
            this.grpConv.ResumeLayout(false);
            this.grpConv.PerformLayout();
            this.grpColor.ResumeLayout(false);
            this.grpColor.PerformLayout();
            this.grpCount.ResumeLayout(false);
            this.grpCoord.ResumeLayout(false);
            this.grpCoord.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkShoulder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkElbow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkGrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkConv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTravel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZ)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpConn;
        private System.Windows.Forms.CheckBox chkUsb;
        private System.Windows.Forms.ComboBox cboPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblUsbState;
        private System.Windows.Forms.CheckBox chkBt;
        private System.Windows.Forms.ComboBox cboBtPort;
        private System.Windows.Forms.Label lblBtState;
        private System.Windows.Forms.Label lblPreferCap;
        private System.Windows.Forms.ComboBox cboPrefer;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblConn;
        private System.Windows.Forms.GroupBox grpMode;
        private System.Windows.Forms.Button btnAuto;
        private System.Windows.Forms.Button btnManual;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblIR;
        private System.Windows.Forms.Label lblConvState;
        private System.Windows.Forms.GroupBox grpArm;
        private System.Windows.Forms.Label lblJointBase;
        private System.Windows.Forms.TrackBar trkBase;
        private System.Windows.Forms.Label lblAngBase;
        private System.Windows.Forms.Label lblJointShoulder;
        private System.Windows.Forms.TrackBar trkShoulder;
        private System.Windows.Forms.Label lblAngShoulder;
        private System.Windows.Forms.Label lblJointElbow;
        private System.Windows.Forms.TrackBar trkElbow;
        private System.Windows.Forms.Label lblAngElbow;
        private System.Windows.Forms.Label lblJointGrip;
        private System.Windows.Forms.TrackBar trkGrip;
        private System.Windows.Forms.Label lblAngGrip;
        private System.Windows.Forms.Label lblSpeedCap;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.Label lblSpeedUnit;
        private System.Windows.Forms.Button btnGripOpen;
        private System.Windows.Forms.Button btnGripClose;
        private System.Windows.Forms.GroupBox grpTeach;
        private System.Windows.Forms.Label lblPoseCap;
        private System.Windows.Forms.ComboBox cboPose;
        private System.Windows.Forms.Button btnSavePose;
        private System.Windows.Forms.Button btnGoto;
        private System.Windows.Forms.Button btnSaveGripOpen;
        private System.Windows.Forms.Button btnSaveGripClose;
        private System.Windows.Forms.ListView lvPose;
        private System.Windows.Forms.ColumnHeader colPoseName;
        private System.Windows.Forms.ColumnHeader colPoseBase;
        private System.Windows.Forms.ColumnHeader colPoseShoulder;
        private System.Windows.Forms.ColumnHeader colPoseElbow;
        private System.Windows.Forms.Label lblTeachHint;
        private System.Windows.Forms.GroupBox grpConv;
        private System.Windows.Forms.Button btnConvOn;
        private System.Windows.Forms.Button btnConvOff;
        private System.Windows.Forms.Label lblConvSpdCap;
        private System.Windows.Forms.TrackBar trkConv;
        private System.Windows.Forms.Label lblConvSpd;
        private System.Windows.Forms.Label lblTravelCap;
        private System.Windows.Forms.NumericUpDown numTravel;
        private System.Windows.Forms.Label lblTravelNote;
        private System.Windows.Forms.GroupBox grpColor;
        private System.Windows.Forms.Panel pnlColor;
        private System.Windows.Forms.Label lblColorName;
        private System.Windows.Forms.Label lblRGB;
        private System.Windows.Forms.Button btnReadColor;
        private System.Windows.Forms.Button btnLearnR;
        private System.Windows.Forms.Button btnLearnG;
        private System.Windows.Forms.Button btnLearnB;
        private System.Windows.Forms.Label lblColRef;
        private System.Windows.Forms.Label lblTolCap;
        private System.Windows.Forms.NumericUpDown numTol;
        private System.Windows.Forms.Label lblTestCap;
        private System.Windows.Forms.ComboBox cboTest;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Label lblColorHint;
        private System.Windows.Forms.GroupBox grpCount;
        private System.Windows.Forms.Label lblCountCapR;
        private System.Windows.Forms.Label lblCountR;
        private System.Windows.Forms.Label lblCountCapG;
        private System.Windows.Forms.Label lblCountG;
        private System.Windows.Forms.Label lblCountCapB;
        private System.Windows.Forms.Label lblCountB;
        private System.Windows.Forms.Label lblCountCapX;
        private System.Windows.Forms.Label lblCountX;
        private System.Windows.Forms.Label lblTotalCap;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCountReset;
        private System.Windows.Forms.GroupBox grpCoord;
        private System.Windows.Forms.Label lblCoordCap;
        private System.Windows.Forms.Label lblCoordNow;
        private System.Windows.Forms.Label lblXCap;
        private System.Windows.Forms.NumericUpDown numX;
        private System.Windows.Forms.Label lblYCap;
        private System.Windows.Forms.NumericUpDown numY;
        private System.Windows.Forms.Label lblZCap;
        private System.Windows.Forms.NumericUpDown numZ;
        private System.Windows.Forms.Button btnGoXYZ;
        private System.Windows.Forms.Button btnCopyXYZ;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.CheckBox chkShowStat;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnGetCfg;
    }
}
