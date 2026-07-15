using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Renci.SshNet;
using Renci.SshNet.Common;

namespace AutoLead;

internal class sshcommand
{
	public struct RECT
	{
		public int left;

		public int top;

		public int right;

		public int bottom;
	}

	public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

	private struct profile
	{
		public byte[] header;

		public byte length;

		public byte[] body;

		public byte iplen;

		public byte[] ip;

		public byte[] s1;

		public byte portlen;

		public byte[] port;

		public byte[] end;
	}

	private Process[] myProcess = Process.GetProcessesByName("program name here");

	public const int WM_LBUTTONDOWN = 513;

	public const int WM_LBUTTONUP = 514;

	[DllImport("User32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern int SendMessageA(IntPtr hwnd, int wMsg, int wParam, uint lParam);

	[DllImport("user32.dll")]
	private static extern IntPtr FindWindow(string sClass, string sWindow);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int msg, int Param, StringBuilder text);

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "SendMessage")]
	public static extern int SendMessage1(IntPtr hWnd, int msg, IntPtr Param, IntPtr text);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetDlgItem(int hwnd, int childID);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetWindowText(IntPtr hwnd, IntPtr windowString, int maxcount);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetWindowLong(IntPtr hwnd, int nIndex);

	[DllImport("user32", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumThreadWindows(int threadId, EnumWindowsProc callback, IntPtr lParam);

	[DllImport("user32", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumChildWindows(IntPtr hwndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

	[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

	[DllImport("user32.dll")]
	public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	public static extern IntPtr SendMessage(IntPtr hWnd, uint msg, int wParam, int lParam);

	public static void RefreshTrayArea()
	{
		IntPtr hwndParent = FindWindow("Shell_TrayWnd", null);
		IntPtr hwndParent2 = FindWindowEx(hwndParent, IntPtr.Zero, "TrayNotifyWnd", null);
		IntPtr hwndParent3 = FindWindowEx(hwndParent2, IntPtr.Zero, "SysPager", null);
		IntPtr intPtr = FindWindowEx(hwndParent3, IntPtr.Zero, "ToolbarWindow32", "Notification Area");
		if (intPtr == IntPtr.Zero)
		{
			intPtr = FindWindowEx(hwndParent3, IntPtr.Zero, "ToolbarWindow32", "User Promoted Notification Area");
			IntPtr hwndParent4 = FindWindow("NotifyIconOverflowWindow", null);
			IntPtr windowHandle = FindWindowEx(hwndParent4, IntPtr.Zero, "ToolbarWindow32", "Overflow Notification Area");
			RefreshTrayArea(windowHandle);
		}
		RefreshTrayArea(intPtr);
	}

	private static void RefreshTrayArea(IntPtr windowHandle)
	{
		GetClientRect(windowHandle, out var lpRect);
		for (int i = 0; i < lpRect.right; i += 5)
		{
			for (int j = 0; j < lpRect.bottom; j += 5)
			{
				SendMessage(windowHandle, 512u, 0, (j << 16) + i);
			}
		}
	}

	public static string ControlGetText(IntPtr hwnd)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		int num = SendMessage(hwnd, 13, stringBuilder.Capacity, stringBuilder);
		return stringBuilder.ToString();
	}

	public static void ControlClick(IntPtr hwnd)
	{
		int num = SendMessage1(hwnd, 513, IntPtr.Zero, IntPtr.Zero);
		SendMessage1(hwnd, 514, IntPtr.Zero, IntPtr.Zero);
	}

	public static IntPtr ControlGetHandle(IntPtr parentHandle, string _controlClass, int ID)
	{
		IntPtr result;
		if (parentHandle == IntPtr.Zero)
		{
			result = IntPtr.Zero;
		}
		else
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			int num = -1;
			while (num != ID)
			{
				zero = FindWindowEx(parentHandle, intPtr, _controlClass, null);
				num = (int)GetWindowLong(zero, -12);
				intPtr = zero;
				if (zero == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
			}
			result = intPtr;
		}
		return result;
	}

	public static IntPtr ControlGetHandle(string _text, string _class, string _controlClass, int ID)
	{
		IntPtr intPtr = FindWindow(_class, _text);
		IntPtr result;
		if (intPtr == IntPtr.Zero)
		{
			result = IntPtr.Zero;
		}
		else
		{
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			int num = -1;
			while (num != ID)
			{
				zero = FindWindowEx(intPtr, intPtr2, _controlClass, null);
				num = (int)GetWindowLong(zero, -12);
				intPtr2 = zero;
				if (zero == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
			}
			result = intPtr2;
		}
		return result;
	}

	public static IntPtr FindWindowInProcess(Process process, Func<string, bool> compareTitle)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			foreach (object thread in process.Threads)
			{
				ProcessThread processThread = (ProcessThread)thread;
				intPtr = FindWindowInThread(processThread.Id, compareTitle);
				if (intPtr != IntPtr.Zero)
				{
					break;
				}
			}
		}
		catch (Exception)
		{
			return IntPtr.Zero;
		}
		return intPtr;
	}

	private static IntPtr FindWindowInThread(int threadId, Func<string, bool> compareTitle)
	{
		IntPtr windowHandle = IntPtr.Zero;
		EnumThreadWindows(threadId, delegate(IntPtr hWnd, IntPtr lParam)
		{
			StringBuilder stringBuilder = new StringBuilder(200);
			GetWindowText(hWnd, stringBuilder, 200);
			if (compareTitle(stringBuilder.ToString()))
			{
				windowHandle = hWnd;
				return false;
			}
			return true;
		}, IntPtr.Zero);
		return windowHandle;
	}

	public static void closeallbitvise()
	{
		Process[] processesByName = Process.GetProcessesByName("BvSsh");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			process.Kill();
		}
	}

	public static void closebitvise(int port)
	{
		Process[] processesByName = Process.GetProcessesByName("BvSsh");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			IntPtr hWnd = FindWindowInProcess(process, (string s) => s.StartsWith("Bitvise SSH Client"));
			StringBuilder stringBuilder = new StringBuilder(200);
			GetWindowText(hWnd, stringBuilder, 200);
			string text = stringBuilder.ToString();
			Regex regex = new Regex("_(.*?).bscp");
			Match match = regex.Match(text);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				if (value == port.ToString())
				{
					process.Kill();
				}
			}
			else if (text.Contains("-"))
			{
				try
				{
					process.Kill();
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private static void createProfile(string IPforward, string Portforward, string fileLocation)
	{
		profile profile2 = default(profile);
		Stream stream = File.Open(AppDomain.CurrentDomain.BaseDirectory + "1.bscp", FileMode.Open);
		BinaryReader binaryReader = new BinaryReader(stream);
		long length = stream.Length;
		profile2.header = binaryReader.ReadBytes(21);
		profile2.length = binaryReader.ReadByte();
		profile2.body = binaryReader.ReadBytes((int)length - 189);
		profile2.iplen = binaryReader.ReadByte();
		profile2.ip = binaryReader.ReadBytes(profile2.iplen);
		profile2.s1 = binaryReader.ReadBytes(3);
		profile2.portlen = binaryReader.ReadByte();
		profile2.port = binaryReader.ReadBytes(profile2.portlen);
		profile2.end = binaryReader.ReadBytes(149);
		profile2.ip = Encoding.UTF8.GetBytes(IPforward);
		profile2.length = (byte)(profile2.length + (IPforward.Length + Portforward.Length - profile2.iplen - profile2.portlen));
		profile2.iplen = (byte)IPforward.Length;
		profile2.port = Encoding.UTF8.GetBytes(Portforward);
		profile2.portlen = (byte)Portforward.Length;
		stream.Close();
		using Stream stream2 = new FileStream(fileLocation, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
		using (BinaryWriter binaryWriter = new BinaryWriter(stream2, Encoding.Default))
		{
			binaryWriter.Write(profile2.header);
			binaryWriter.Write(profile2.length);
			binaryWriter.Write(profile2.body);
			binaryWriter.Write(profile2.iplen);
			binaryWriter.Write(profile2.ip);
			binaryWriter.Write(profile2.s1);
			binaryWriter.Write(profile2.portlen);
			binaryWriter.Write(profile2.port);
			binaryWriter.Write(profile2.end);
		}
		stream2.Close();
	}

	public static bool SSHForwardToPort(string host, string username, string password, string ipforward, string portforward)
	{
		try
		{
			SshClient sshClient = new SshClient(host, username, password);
			sshClient.KeepAliveInterval = new TimeSpan(0, 0, 30);
			sshClient.ConnectionInfo.Timeout = new TimeSpan(0, 0, 30);
			sshClient.Connect();
			ForwardedPortDynamic forwardedPortDynamic = new ForwardedPortDynamic(ipforward, Convert.ToUInt32(portforward));
			sshClient.AddForwardedPort(forwardedPortDynamic);
			forwardedPortDynamic.Exception += delegate(object sender1, ExceptionEventArgs e1)
			{
				Console.WriteLine(e1.Exception.ToString());
			};
			forwardedPortDynamic.Start();
		}
		catch (Exception ex)
		{
			if (ex.Message == "Only one usage of each socket address (protocol/network address/port) is normally permitted")
			{
				throw ex;
			}
			return false;
		}
		Thread.Sleep(10000000);
		return true;
	}

	public static bool SetSSH1(string host, string username, string password, string ipforward, string portforward, ref SshClient cursshclient)
	{
		SshClient sshClient = null;
		try
		{
			if (cursshclient != null)
			{
				foreach (ForwardedPort forwardedPort in cursshclient.ForwardedPorts)
				{
					forwardedPort.Stop();
				}
				cursshclient.Disconnect();
			}
			sshClient = new SshClient(host, username, password);
			sshClient.KeepAliveInterval = new TimeSpan(0, 0, 30);
			sshClient.ConnectionInfo.Timeout = new TimeSpan(0, 0, 30);
			sshClient.Connect();
			ForwardedPortDynamic forwardedPortDynamic = new ForwardedPortDynamic(ipforward, Convert.ToUInt32(portforward));
			sshClient.AddForwardedPort(forwardedPortDynamic);
			forwardedPortDynamic.Exception += delegate(object sender1, ExceptionEventArgs e1)
			{
				Console.WriteLine(e1.Exception.ToString());
			};
			forwardedPortDynamic.Start();
		}
		catch (Exception ex)
		{
			cursshclient = sshClient;
			if (ex.Message == "Only one usage of each socket address (protocol/network address/port) is normally permitted")
			{
				MessageBox.Show("Port " + portforward + " đã được sử dụng, hãy đổi sang port khác", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return true;
			}
			return false;
		}
		cursshclient = sshClient;
		return true;
	}

	public static bool SetSSH(string host, string username, string password, string ipforward, string portfoward, ref Process refproc)
	{
		SshChecker sshChecker = new SshChecker();
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase);
		if (File.Exists(directoryName + "\\Bitviseprofile"))
		{
			Directory.CreateDirectory(directoryName + "\\Bitviseprofile");
		}
		directoryName = new Uri(directoryName).LocalPath;
		string text = Path.Combine(directoryName + "\\Bitviseprofile", "_" + portfoward + ".bscp");
		createProfile(ipforward, portfoward, text);
		string arguments = " -profile=\"" + text + "\" -host=" + host + " -port=22 -user=" + username + " -password=" + password + " -openTerm=n -openSFTP=n -openRDP=n -loginOnStartup -menu=small";
		string fileName = AppDomain.CurrentDomain.BaseDirectory + "Bitvise SSH Client\\BvSsh.exe";
		Process process = (refproc = Process.Start(fileName, arguments));
		while ((DateTime.Now - process.StartTime).TotalSeconds < 1.0)
		{
			Thread.Sleep(100);
		}
		IntPtr intPtr = FindWindowInProcess(process, (string s) => s.StartsWith("Bitvise SSH Client"));
		DateTime now = DateTime.Now;
		while (intPtr == IntPtr.Zero)
		{
			intPtr = FindWindowInProcess(process, (string s) => s.StartsWith("Bitvise SSH Client"));
			Thread.Sleep(100);
			if ((DateTime.Now - now).TotalSeconds > 20.0)
			{
				return false;
			}
		}
		if (!threadAccept(intPtr))
		{
			try
			{
				process.Kill();
			}
			catch (Exception)
			{
			}
			return false;
		}
		refproc = process;
		return true;
	}

	public static bool threadAccept(IntPtr hwnd)
	{
		IntPtr hwnd2 = ControlGetHandle(hwnd, "Button", 1);
		DateTime now = DateTime.Now;
		do
		{
			IntPtr intPtr = ControlGetHandle("Host Key Verification", "#32770", "Button", 102);
			if (intPtr != IntPtr.Zero)
			{
				ControlClick(intPtr);
			}
			Thread.Sleep(100);
			if (ControlGetText(hwnd2) == "Logout")
			{
				return true;
			}
		}
		while ((DateTime.Now - now).Seconds <= 30);
		return false;
	}
}
