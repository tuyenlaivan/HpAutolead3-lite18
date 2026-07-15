using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace AutoLead;

public class Vip72Chung : InterfaceVip72
{
	public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

	[Serializable]
	[CompilerGenerated]
	private sealed class vip722
	{
		public static readonly vip722 vv1 = new vip722();

		public static Func<string, bool> v1;

		public static Func<string, bool> v2;

		public static Func<string, bool> v3;

		public static Func<string, bool> v4;

		public static Func<string, bool> v5;

		public static Func<string, bool> v6;

		public static Func<string, bool> v8;

		internal bool waitiotherVIP72(string x)
		{
			return x.StartsWith("");
		}

		internal bool vip72login(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool clearip(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool clearIpWithPort(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool getCountrycode(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool clickip(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool getip(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}

		internal bool getip2(string s)
		{
			return s.StartsWith("VIP72 Socks Client");
		}
	}

	public const int WM_LBUTTONDOWN = 513;

	public const int WM_LBUTTONUP = 514;

	[DllImport("user32.dll")]
	private static extern IntPtr FindWindow(string sClass, string sWindow);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int msg, int Param, StringBuilder text);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int SendMessageTimeout(IntPtr hWnd, int Msg, int wParam, StringBuilder lParam, int fuFlags, int uTimeout, out int lpdwResult);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hWnd, int msg, int Param, string text);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int SendMessageTimeout(IntPtr hWnd, int Msg, int wParam, string lParam, int fuFlags, int uTimeout, out int lpdwResult);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int SendMessage(IntPtr hWnd, int msg, IntPtr Param, IntPtr text);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam, int fuFlags, int uTimeout, out int lpdwResult);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetDlgItem(int hwnd, int childID);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetWindowText(IntPtr hwnd, IntPtr windowString, int maxcount);

	[DllImport("user32", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumThreadWindows(int threadId, EnumWindowsProc callback, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetWindowLong(IntPtr hwnd, int nIndex);

	[DllImport("kernel32.dll")]
	public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(int hProcess, int lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(int hProcess, int lpBaseAddress, int[] lpBuffer, int dwSize, ref int lpNumberOfBytesWritten);

	[DllImport("user32", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer, int dwSize, out int lpNumberOfBytesRead);

	public static string ControlGetText(IntPtr hwnd)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		int lpdwResult = 0;
		int num = SendMessageTimeout(hwnd, 13, stringBuilder.Capacity, stringBuilder, 2, 5000, out lpdwResult);
		return stringBuilder.ToString();
	}

	public static int ControlSetText(IntPtr hwnd, string text)
	{
		return SendMessage(hwnd, 12, text.Length, text);
	}

	public static void ControlClick(IntPtr hwnd)
	{
		int lpdwResult = 0;
		int num = SendMessageTimeout(hwnd, 513, IntPtr.Zero, IntPtr.Zero, 2, 5000, out lpdwResult);
		SendMessageTimeout(hwnd, 514, IntPtr.Zero, IntPtr.Zero, 2, 5000, out lpdwResult);
	}

	public static void ControlDoubleClick(IntPtr hwnd)
	{
		int lpdwResult = 0;
		int num = SendMessageTimeout(hwnd, 515, IntPtr.Zero, IntPtr.Zero, 2, 5000, out lpdwResult);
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

	public static IntPtr ControlGetHandle(IntPtr parentHandle, string _controlClass, int ID, bool instance)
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
				num = (int)GetWindowLong(zero, -16);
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

	private static bool ControlGetCheck(IntPtr controlhand)
	{
		int lpdwResult;
		int num = SendMessageTimeout(controlhand, 240, IntPtr.Zero, IntPtr.Zero, 2, 5000, out lpdwResult);
		return lpdwResult == 1;
	}

	private static bool ControlGetState(IntPtr controlhandle, int state)
	{
		int num = (int)GetWindowLong(controlhandle, -16);
		return (num & state) != 0;
	}

	public static IntPtr FindWindowInProcess(Process process, Func<string, bool> compareTitle)
	{
		IntPtr intPtr = IntPtr.Zero;
		foreach (ProcessThread thread in process.Threads)
		{
			intPtr = FindWindowInThread(thread.Id, compareTitle);
			if (intPtr != IntPtr.Zero)
			{
				break;
			}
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

	public void waitiotherVIP72()
	{
		Process[] processesByName = Process.GetProcessesByName("ChangeIPMultiport");
		while (true)
		{
			bool flag = true;
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				if (Process.GetCurrentProcess().Id == process.Id)
				{
					continue;
				}
				Process process2 = process;
				Func<string, bool> compareTitle;
				if ((compareTitle = vip722.v1) == null)
				{
					compareTitle = (vip722.v1 = (string x) => x.StartsWith(""));
				}
				IntPtr parentHandle = FindWindowInProcess(process2, compareTitle);
				IntPtr hwnd = ControlGetHandle(parentHandle, "WindowsForms10.STATIC.app.0.141b42a_r12_ad1", 1442840576, instance: true);
				if (ControlGetText(hwnd) == "Getting Vip72 IP...")
				{
					flag = false;
				}
			}
			if (flag)
			{
				break;
			}
			Thread.Sleep(500);
		}
	}

	public bool vip72login(string username, string password, int mainPort)
	{
		Thread.Sleep(1000);
		Process[] processByName = GetProcessByName("vip72socks");
		if (processByName.Count() > 0 && !processByName[0].Responding)
		{
			try
			{
				if (!processByName[0].HasExited)
				{
					processByName[0].Kill();
				}
			}
			catch (Exception)
			{
			}
			return vip72login(username, password, mainPort);
		}
		IntPtr parentHandle = IntPtr.Zero;
		if (processByName.Count() > 0)
		{
			Process process = processByName[0];
			Func<string, bool> compareTitle;
			if ((compareTitle = vip722.v2) == null)
			{
				compareTitle = (vip722.v2 = (string s) => s.StartsWith("VIP72 Socks Client"));
			}
			parentHandle = FindWindowInProcess(process, compareTitle);
		}
		IntPtr intPtr = ControlGetHandle(parentHandle, "Button", 119);
		bool result;
		if (intPtr != IntPtr.Zero)
		{
			if (!ControlGetState(intPtr, 134217728))
			{
				IntPtr hwnd = ControlGetHandle(parentHandle, "Edit", 303);
				ControlSetText(hwnd, username);
				IntPtr hwnd2 = ControlGetHandle(parentHandle, "Edit", 301);
				ControlSetText(hwnd2, password);
				ControlClick(intPtr);
				IntPtr hwnd3 = ControlGetHandle(parentHandle, "Edit", 131);
				DateTime now = DateTime.Now;
				while (ControlGetText(hwnd3) != "System ready")
				{
					if (processByName.Count() > 0)
					{
						processByName = GetProcessByName("vip72socks");
						if (!processByName[0].Responding)
						{
							try
							{
								if (!processByName[0].HasExited)
								{
									processByName[0].Kill();
								}
							}
							catch (Exception)
							{
							}
							return vip72login(username, password, mainPort);
						}
					}
					if (processByName.Count() == 0)
					{
						return false;
					}
					if (ControlGetText(hwnd3) == "ERROR!Login and Password is incorrect")
					{
						return false;
					}
					if (!ControlGetState(intPtr, 134217728))
					{
						return false;
					}
					Thread.Sleep(100);
					if ((DateTime.Now - now).Seconds > 20)
					{
						return false;
					}
				}
				Thread.Sleep(3000);
			}
			result = true;
		}
		else
		{
			processByName = GetProcessByName("vip72socks");
			if (processByName.Count() != 0)
			{
				try
				{
					if (!processByName[0].HasExited)
					{
						processByName[0].Kill();
					}
				}
				catch (Exception)
				{
				}
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = "vip72socks.exe",
				WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory + "vip72"
			});
			Thread.Sleep(500);
			bool flag = vip72login(username, password, mainPort);
			result = flag;
		}
		return result;
	}

	public void clearip()
	{
		Process[] processByName = GetProcessByName("vip72socks");
		if (processByName.Count() <= 0)
		{
			return;
		}
		Process process = processByName[0];
		Func<string, bool> compareTitle;
		if ((compareTitle = vip722.v3) == null)
		{
			compareTitle = (vip722.v3 = (string s) => s.StartsWith("VIP72 Socks Client"));
		}
		IntPtr parentHandle = FindWindowInProcess(process, compareTitle);
		IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, processByName[0].Id);
		byte[] array = new byte[2] { 144, 144 };
		IntPtr hWnd = ControlGetHandle(parentHandle, "SysListView32", 117);
		for (int num = 0; num < 30; num++)
		{
			int lpdwResult = 0;
			SendMessageTimeout(hWnd, 256, (IntPtr)46, IntPtr.Zero, 2, 5000, out lpdwResult);
		}
	}

	public void clearIpWithPort(int port)
	{
		Process[] processByName = GetProcessByName("vip72socks");
		if (processByName.Count() == 0)
		{
			return;
		}
		uint id = (uint)processByName[0].Id;
		Process process = processByName[0];
		Func<string, bool> compareTitle;
		if ((compareTitle = vip722.v4) == null)
		{
			compareTitle = (vip722.v4 = (string s) => s.StartsWith("VIP72 Socks Client"));
		}
		IntPtr parentHandle = FindWindowInProcess(process, compareTitle);
		IntPtr intPtr = ControlGetHandle(parentHandle, "SysListView32", 117);
		for (int num = 0; ListViewItem1.GetListViewItem(intPtr, id, num, 4) != ""; num++)
		{
			string listViewItem = ListViewItem1.GetListViewItem(intPtr, id, num, 4);
			if (listViewItem.Contains(port.ToString()) || listViewItem.Contains("main stream"))
			{
				ListViewItem1.SelectListViewItem(intPtr, id, num);
				int lpdwResult = 0;
				SendMessageTimeout(intPtr, 256, (IntPtr)46, IntPtr.Zero, 2, 5000, out lpdwResult);
				num--;
			}
		}
	}

	public static void getCountrycode()
	{
		int num = 0;
		Process[] processesByName = Process.GetProcessesByName("vip72socks");
		Process process = processesByName[0];
		Func<string, bool> compareTitle;
		if ((compareTitle = vip722.v5) == null)
		{
			compareTitle = (vip722.v5 = (string s) => s.StartsWith("VIP72 Socks Client"));
		}
		IntPtr parentHandle = FindWindowInProcess(process, compareTitle);
		uint id = (uint)processesByName[0].Id;
		IntPtr hwnd = ControlGetHandle(parentHandle, "Static", 7811);
		IntPtr hwnd2 = ControlGetHandle(parentHandle, "Static", 7813);
		IntPtr intPtr = ControlGetHandle(parentHandle, "SysListView32", 7809);
		IntPtr intPtr2 = ControlGetHandle(parentHandle, "SysListView32", 7813);
		int num2 = 4482683;
		IntPtr hProcess = OpenProcess(2035711, bInheritHandle: false, processesByName[0].Id);
		int lpNumberOfBytesRead = 0;
		IntPtr zero = IntPtr.Zero;
		zero = Marshal.AllocHGlobal(4);
		IntPtr zero2 = IntPtr.Zero;
		zero2 = Marshal.AllocHGlobal(4);
		string text = "";
		while (true)
		{
			ControlClick(hwnd);
			string listViewItem = ListViewItem1.GetListViewItem(intPtr, id, num);
			if (listViewItem == "")
			{
				break;
			}
			ListViewItem1.SelectListViewItem(intPtr, id, num);
			ControlDoubleClick(intPtr);
			Thread.Sleep(100);
			ReadProcessMemory(hProcess, (IntPtr)num2, zero, 1, out lpNumberOfBytesRead);
			text = text + listViewItem + "|" + Marshal.ReadByte(zero) + "\r\n";
			int num3 = 0;
			while (true)
			{
				ControlClick(hwnd2);
				while (ControlGetText(hwnd2).Contains("loading data from"))
				{
					Thread.Sleep(100);
				}
				bool flag = ControlGetState(intPtr, 268435456);
				string listViewItem2 = ListViewItem1.GetListViewItem(intPtr, id, num3);
				ListViewItem1.SelectListViewItem(intPtr, id, num3);
				if (listViewItem2 == "" || !flag)
				{
					break;
				}
				ControlDoubleClick(intPtr);
				Thread.Sleep(100);
				ReadProcessMemory(hProcess, (IntPtr)num2 + 1, zero2, 4, out lpNumberOfBytesRead);
				int num4 = Marshal.ReadInt32(zero2);
				File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "citycode\\" + listViewItem + ".dat", listViewItem2 + "|" + num4 + "\r\n");
				ListViewItem1.SelectListViewItem(intPtr, id, num3);
				num3++;
			}
			num++;
		}
		File.WriteAllText(AppDomain.CurrentDomain.BaseDirectory + "countrycode1.dat", text);
	}

	public string clickip(int port)
	{
		int num = 4328465;
		int lpBaseAddress = 4324611;
		int lpBaseAddress2 = 4324304;
		int lpBaseAddress3 = 4253085;
		Process[] processByName = GetProcessByName("vip72socks");
		string result;
		if (processByName.Count() == 0)
		{
			result = "not running";
		}
		else
		{
			Process process = processByName[0];
			Func<string, bool> compareTitle;
			if ((compareTitle = vip722.v6) == null)
			{
				compareTitle = (vip722.v6 = (string s) => s.StartsWith("VIP72 Socks Client"));
			}
			IntPtr parentHandle = FindWindowInProcess(process, compareTitle);
			IntPtr intPtr = ControlGetHandle(parentHandle, "Button", 7817);
			if (ControlGetCheck(intPtr))
			{
				ControlClick(intPtr);
			}
			IntPtr intPtr2 = OpenProcess(2035711, bInheritHandle: false, processByName[0].Id);
			int lpNumberOfBytesRead = 0;
			IntPtr zero = IntPtr.Zero;
			zero = Marshal.AllocHGlobal(4);
			ReadProcessMemory(intPtr2, (IntPtr)num, zero, 4, out lpNumberOfBytesRead);
			Random random = new Random();
			uint id = (uint)processByName[0].Id;
			IntPtr intPtr3 = ControlGetHandle(parentHandle, "SysListView32", 117);
			int num2 = 0;
			while (ListViewItem1.GetListViewItem(intPtr3, id, num2, 4) != "")
			{
				string listViewItem = ListViewItem1.GetListViewItem(intPtr3, id, num2, 4);
				if (listViewItem.Contains(port.ToString()) || listViewItem.Contains("main stream"))
				{
					ListViewItem1.SelectListViewItem(intPtr3, id, num2);
					int lpdwResult = 0;
					SendMessageTimeout(intPtr3, 256, (IntPtr)46, IntPtr.Zero, 2, 5000, out lpdwResult);
				}
				else
				{
					num2++;
				}
			}
			IntPtr hwnd;
			for (hwnd = ControlGetHandle(parentHandle, "SysListView32", 116); ListViewItem1.GetListViewItem(hwnd, id, num2) != ""; num2++)
			{
			}
			int num3 = num2;
			if (num3 == 0)
			{
				result = "no IP";
			}
			else
			{
				num2 = 0;
				int num4 = -1;
				for (; ListViewItem1.GetListViewItem(hwnd, id, num2) != ""; num2++)
				{
					string listViewItem2 = ListViewItem1.GetListViewItem(hwnd, id, num2);
					if (listViewItem2.Contains(".**"))
					{
						num4 = random.Next(0, num3);
						while (!ListViewItem1.GetListViewItem(hwnd, id, num4).Contains(".**"))
						{
							num4 = random.Next(0, num3);
						}
						break;
					}
				}
				if (num4 == -1)
				{
					result = "no IP";
				}
				else
				{
					int[] array = new int[1] { 472809 };
					int[] lpBuffer = new int[1] { port };
					int[] lpBuffer2 = new int[1] { num4 };
					int lpNumberOfBytesWritten = 0;
					WriteProcessMemory((int)intPtr2, lpBaseAddress, lpBuffer, 4, ref lpNumberOfBytesWritten);
					WriteProcessMemory((int)intPtr2, lpBaseAddress3, array, 4, ref lpNumberOfBytesWritten);
					WriteProcessMemory((int)intPtr2, lpBaseAddress2, lpBuffer2, 4, ref lpNumberOfBytesWritten);
					ListViewItem1.SelectListViewItem(hwnd, id, num4);
					ControlDoubleClick(hwnd);
					Thread.Sleep(500);
					array[0] = 21529871;
					WriteProcessMemory((int)intPtr2, lpBaseAddress3, array, 4, ref lpNumberOfBytesWritten);
					IntPtr controlhand = ControlGetHandle(parentHandle, "Button", 7303);
					IntPtr hwnd2 = ControlGetHandle(parentHandle, "Edit", 131);
					DateTime now = DateTime.Now;
					while (!ControlGetCheck(controlhand))
					{
						if (ControlGetText(hwnd2).Contains("ffline"))
						{
							return "dead";
						}
						if (ControlGetText(hwnd2).Contains("limit"))
						{
							try
							{
								if (!processByName[0].HasExited)
								{
									processByName[0].Kill();
								}
							}
							catch (Exception)
							{
							}
							return "limited";
						}
						if (ControlGetText(hwnd2).Contains("can't"))
						{
							return "dead";
						}
						if (ControlGetText(hwnd2).Contains("disconnect"))
						{
							return "dead";
						}
						if (ControlGetText(hwnd2).Contains("aximum"))
						{
							return "maximum";
						}
						if ((DateTime.Now - now).TotalSeconds > 15.0)
						{
							return "timeout";
						}
					}
					Thread.Sleep(500);
					intPtr3 = ControlGetHandle(parentHandle, "SysListView32", 117);
					for (num2 = 0; ListViewItem1.GetListViewItem(intPtr3, id, num2, 4) != ""; num2++)
					{
						string listViewItem3 = ListViewItem1.GetListViewItem(intPtr3, id, num2, 4);
						if (listViewItem3.Contains(port.ToString()))
						{
							return ListViewItem1.GetListViewItem(intPtr3, id, num2);
						}
					}
					result = "limited";
				}
			}
		}
		return result;
	}

	public Process[] GetProcessByName(string processName)
	{
		Process[] processes = Process.GetProcesses();
		List<Process> list = new List<Process>();
		Process[] array = processes;
		foreach (Process process in array)
		{
			if (process.ProcessName.StartsWith(processName))
			{
				list.Add(process);
			}
		}
		return list.ToArray();
	}

	public bool getip(string country)
	{
		byte[] array = new byte[1];
		int[] array2 = new int[1];
		byte b = (array[0] = RunData.getInstance().listCountryCode.FirstOrDefault((countrycode x) => x.country == country).code);
		array2[0] = 0;
		int num = 4482683;
		Process[] processByName = GetProcessByName("vip72socks");
		Process process = new Process();
		if (processByName.Count() > 0)
		{
			process = processByName[0];
			Process process2 = process;
			Func<string, bool> compareTitle;
			if ((compareTitle = vip722.v8) == null)
			{
				compareTitle = (vip722.v8 = (string s) => s.StartsWith("VIP72 Socks Client"));
			}
			IntPtr parentHandle = FindWindowInProcess(process2, compareTitle);
			IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, process.Id);
			int lpNumberOfBytesWritten = 0;
			WriteProcessMemory((int)intPtr, num, array, 1, ref lpNumberOfBytesWritten);
			array2[0] = 0;
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "citycode\\" + b + ".dat"))
			{
				string[] array3 = File.ReadAllLines(AppDomain.CurrentDomain.BaseDirectory + "citycode\\" + b + ".dat");
				Random random = new Random();
				int num2 = Convert.ToInt32(array3[random.Next(0, array3.Count())].Split(new string[1] { "|" }, StringSplitOptions.None)[1]);
				array2[0] = num2;
			}
			WriteProcessMemory((int)intPtr, num + 1, array2, 4, ref lpNumberOfBytesWritten);
			IntPtr intPtr2 = ControlGetHandle(parentHandle, "Button", 127);
			ControlClick(intPtr2);
			ControlGetHandle(parentHandle, "Edit", 131);
			DateTime now = DateTime.Now;
			while (ControlGetState(intPtr2, 134217728))
			{
				Thread.Sleep(100);
				Process[] processByName2 = GetProcessByName("vip72socks");
				if (processByName2.Count() == 0)
				{
					return false;
				}
				if (processByName2[0].Responding && !((DateTime.Now - now).TotalSeconds > 30.0))
				{
					continue;
				}
				try
				{
					if (!processByName2[0].HasExited)
					{
						processByName2[0].Kill();
					}
				}
				catch (Exception)
				{
				}
				return false;
			}
		}
		return true;
	}

	void InterfaceVip72.killVipProcess()
	{
		Process[] processByName = GetProcessByName("vip72socks");
		if (processByName.Count() > 0)
		{
			Process[] array = processByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Kill();
			}
		}
	}
}
