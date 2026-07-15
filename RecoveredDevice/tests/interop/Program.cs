using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using AutoLead;

// Harness interop: chay CHINH code khoi phuc (DeviceCommunicator that) lam client,
// ket noi toi mock TCP Python (dong vai thiet bi), gui request theo dung wire cua `command`
// va thu response. Muc tieu: chung minh byte UTF-16LE cua .NET <-> decode Python khop tuyet doi,
// ke ca fragmentation (mock cat response o byte 7).

namespace AutoLead.Interop
{
    internal sealed class Harness : IDeviceConnectDelegate
    {
        private readonly List<string> _received = new List<string>();
        private readonly List<string> _sentWire = new List<string>();
        private readonly ManualResetEventSlim _connected = new ManualResetEventSlim(false);
        public string ConnectError;

        public void onConnectFailed(string msg) { ConnectError = msg; _connected.Set(); }
        public void onConnectSuccess() { _connected.Set(); }
        public void onReceivedCommand(string command) { lock (_received) { _received.Add(command); } }
        public void onSendCommand(string command) { lock (_sentWire) { _sentWire.Add(command); } }

        public bool WaitConnect(int ms) => _connected.Wait(ms);
        public List<string> Received() { lock (_received) { return new List<string>(_received); } }
        public List<string> SentWire() { lock (_sentWire) { return new List<string>(_sentWire); } }
    }

    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length < 1) { Console.Error.WriteLine("usage: InteropHarness <port> [outfile]"); return 64; }
            int port = int.Parse(args[0]);
            string outfile = args.Length >= 2 ? args[1] : null;

            // Cac request phu duoc cac nhom lenh trong Command.cs / DEVICE_TCP.md.
            string[] requests =
            {
                "GetIDFA=1",
                "getinfo=1",
                "touch=100 200",
                "swipe=10 20 30 40 0.5",
                "Backup=app1||f.bak||cmt||t||r",
                "open=com.example.app",
            };

            var comm = new DeviceCommunicator();
            var h = new Harness();
            comm.connect("127.0.0.1", h, port);
            if (!h.WaitConnect(5000)) { Console.Error.WriteLine("connect timeout"); return 2; }
            if (h.ConnectError != null) { Console.Error.WriteLine("connect failed: " + h.ConnectError); return 3; }

            foreach (var r in requests)
            {
                // Dung khuon giong het `command`: Encoding.Unicode.GetBytes(name+"="+payload+"{|}")
                byte[] bytes = Encoding.Unicode.GetBytes(r + "{|}");
                comm.sendData(bytes);
                Thread.Sleep(120);
            }
            Thread.Sleep(600); // cho response cuoi (mock cat byte 7)

            var received = h.Received();
            var sentWire = h.SentWire();

            var sb = new StringBuilder();
            sb.Append("{\"sent\":[");
            AppendList(sb, requests);
            sb.Append("],\"sent_wire\":[");
            AppendList(sb, sentWire);
            sb.Append("],\"received\":[");
            AppendList(sb, received);
            sb.Append("]}");
            // Ghi JSON ra file rieng de KHONG lan voi Console.WriteLine cua code that (DeviceCommunicator log).
            if (outfile != null) System.IO.File.WriteAllText(outfile, sb.ToString(), new UTF8Encoding(false));
            else Console.Out.Write(sb.ToString());
            return 0;
        }

        private static void AppendList(StringBuilder sb, IList<string> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(JsonStr(items[i]));
            }
        }

        private static string JsonStr(string s)
        {
            var sb = new StringBuilder("\"");
            foreach (char c in s)
            {
                if (c == '"' || c == '\\') sb.Append('\\').Append(c);
                else if (c == '\n') sb.Append("\\n");
                else if (c == '\r') sb.Append("\\r");
                else if (c < 0x20) sb.Append(' ');
                else sb.Append(c);
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
