using System;
using System.IO.Ports;
using System.Text;

namespace RobotBangTai
{
    /// <summary>
    /// Mot duong ket noi toi ESP32 (USB hoac Bluetooth - ca hai deu la cong COM). Du lieu la cac dong van ban.
    /// Cac su kien duoc goi tu luong nen, form phai BeginInvoke ve luong giao dien.
    /// </summary>
    public interface ILink
    {
        string Name { get; }
        string Detail { get; }
        bool IsOpen { get; }
        void Open();                 // co the chan toi ~1.5s -> goi tu luong nen
        void Close();
        void Write(string text);
        event Action<string> LineReceived;
        event Action Disconnected;
    }

    /// <summary>Tach dong (ket thuc bang '\n') tu dong byte nhan duoc.</summary>
    internal class LineSplitter
    {
        private readonly StringBuilder sb = new StringBuilder();
        public void Feed(string data, Action<string> onLine)
        {
            foreach (char ch in data)
            {
                if (ch == '\n')
                {
                    string line = sb.ToString().Trim();
                    sb.Clear();
                    if (line.Length > 0) onLine(line);
                }
                else if (sb.Length < 2000) sb.Append(ch);
                else sb.Clear();
            }
        }
        public void Reset() { sb.Clear(); }
    }

    // =====================================================================
    //  CONG COM: dung cho ca USB va Bluetooth (Bluetooth SPP hien thanh cong COM)
    // =====================================================================
    public class SerialLink : ILink
    {
        private readonly SerialPort port = new SerialPort();
        private readonly LineSplitter splitter = new LineSplitter();
        private readonly object lk = new object();

        private readonly string name;
        public string PortName { get; set; }
        public string Name { get { return name; } }
        public string Detail { get { return PortName; } }
        public bool IsOpen { get { try { return port.IsOpen; } catch { return false; } } }

        public event Action<string> LineReceived;
        public event Action Disconnected;

        public SerialLink(string name)
        {
            this.name = name;
            port.DataReceived += Port_DataReceived;
            port.ErrorReceived += (s, e) => { };
        }

        public void Open()
        {
            Close();
            port.PortName = PortName;
            port.BaudRate = 115200;
            port.Encoding = Encoding.ASCII;
            port.DtrEnable = false;   // tranh reset ESP32 khi mo cong
            port.RtsEnable = false;
            port.WriteTimeout = 1000;
            lock (lk) splitter.Reset();
            port.Open();
        }

        public void Close()
        {
            try { if (port.IsOpen) port.Close(); } catch { }
        }

        public void Write(string text)
        {
            port.Write(text);
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data;
            try { data = port.ReadExisting(); }
            catch
            {
                Close();
                var d = Disconnected; if (d != null) d();
                return;
            }
            lock (lk)
            {
                splitter.Feed(data, line => { var h = LineReceived; if (h != null) h(line); });
            }
        }
    }
}
