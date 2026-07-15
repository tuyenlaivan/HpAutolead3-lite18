using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace AutoLead;

public class Vip72 : InterfaceVip72
{
	public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

	public static Process Vip72Process;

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
		if (process == null)
		{
			return intPtr;
		}
		foreach (object thread in process.Threads)
		{
			ProcessThread processThread = (ProcessThread)thread;
			intPtr = FindWindowInThread(processThread.Id, compareTitle);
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

	public bool vip72login(string username, string password, int mainPort)
	{
		Thread.Sleep(1000);
		Process[] processByName = GetProcessByName("vip72socks");
		Process[] array = processByName;
		foreach (Process process in array)
		{
			IntPtr parentHandle = FindWindowInProcess(process, (string s) => s.StartsWith("VIP72 Socks Client"));
			IntPtr hwnd = ControlGetHandle(parentHandle, "Static", 7955);
			if (ControlGetText(hwnd).EndsWith(":" + mainPort))
			{
				Vip72Process = process;
				break;
			}
		}
		if (Vip72Process != null && !Vip72Process.HasExited && Vip72Process.Responding)
		{
			IntPtr parentHandle2 = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
			IntPtr hwnd2 = ControlGetHandle(parentHandle2, "Static", 7955);
			if (!ControlGetText(hwnd2).EndsWith(":" + mainPort))
			{
				if (!Vip72Process.HasExited)
				{
					Vip72Process.Kill();
				}
				Vip72Process = null;
			}
		}
		else if (Vip72Process != null && !Vip72Process.Responding)
		{
			if (!Vip72Process.HasExited)
			{
				Vip72Process.Kill();
			}
			Vip72Process = null;
		}
		if (Vip72Process == null || Vip72Process.HasExited)
		{
			Vip72Process = Process.Start(new ProcessStartInfo
			{
				FileName = "vip72socks.exe",
				WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory + "vip72",
				Arguments = "-mp:" + mainPort
			});
			IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, Vip72Process.Id);
			byte[] lpBuffer = new byte[1] { 235 };
			int lpNumberOfBytesWritten = 0;
			int lpBaseAddress = 4234074;
			WriteProcessMemory((int)intPtr, lpBaseAddress, lpBuffer, 1, ref lpNumberOfBytesWritten);
		}
		Thread.Sleep(500);
		IntPtr parentHandle3 = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
		IntPtr intPtr2 = ControlGetHandle(parentHandle3, "Button", 119);
		IntPtr hwnd3 = ControlGetHandle(parentHandle3, "Static", 7955);
		bool result;
		if (intPtr2 != IntPtr.Zero)
		{
			ControlSetText(hwnd3, "Port mac dinh:" + mainPort);
			if (!ControlGetState(intPtr2, 134217728))
			{
				IntPtr hwnd4 = ControlGetHandle(parentHandle3, "Edit", 303);
				ControlSetText(hwnd4, username);
				IntPtr hwnd5 = ControlGetHandle(parentHandle3, "Edit", 301);
				ControlSetText(hwnd5, password);
				ControlClick(intPtr2);
				IntPtr hwnd6 = ControlGetHandle(parentHandle3, "Edit", 131);
				DateTime now = DateTime.Now;
				while (ControlGetText(hwnd6) != "System ready")
				{
					if (ControlGetText(hwnd6) == "ERROR!Login and Password is incorrect")
					{
						return false;
					}
					if (!ControlGetState(intPtr2, 134217728))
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
			result = vip72login(username, password, mainPort);
		}
		return result;
	}

	public void waitiotherVIP72()
	{
	}

	public void clearIpWithPort(int port)
	{
		Process[] processByName = GetProcessByName("vip72socks");
		if (processByName.Count() <= 0)
		{
			return;
		}
		Process[] array = processByName;
		foreach (Process process in array)
		{
			IntPtr parentHandle = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
			IntPtr hwnd = ControlGetHandle(parentHandle, "Static", 7955);
			if (ControlGetText(hwnd).EndsWith(":" + port))
			{
				process.Kill();
			}
		}
	}

	public void clearip()
	{
		if (!Vip72Process.HasExited)
		{
			IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, Vip72Process.Id);
			byte[] array = new byte[2] { 144, 144 };
			IntPtr parentHandle = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
			IntPtr hWnd = ControlGetHandle(parentHandle, "SysListView32", 117);
			for (int num = 0; num < 30; num++)
			{
				int lpdwResult = 0;
				SendMessageTimeout(hWnd, 256, (IntPtr)46, IntPtr.Zero, 2, 5000, out lpdwResult);
			}
		}
	}

	public string clickip(int port)
	{
		string result;
		if (Vip72Process.HasExited)
		{
			result = "not running";
		}
		else
		{
			IntPtr parentHandle = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
			int num = 4328465;
			int lpBaseAddress = 4324304;
			IntPtr intPtr = ControlGetHandle(parentHandle, "Button", 7817);
			if (ControlGetCheck(intPtr))
			{
				ControlClick(intPtr);
			}
			IntPtr intPtr2 = OpenProcess(2035711, bInheritHandle: false, Vip72Process.Id);
			int lpNumberOfBytesRead = 0;
			IntPtr zero = IntPtr.Zero;
			zero = Marshal.AllocHGlobal(4);
			ReadProcessMemory(intPtr2, (IntPtr)num, zero, 4, out lpNumberOfBytesRead);
			Random random = new Random();
			uint id = (uint)Vip72Process.Id;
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
			num2 = 0;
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
					int[] lpBuffer = new int[1] { num4 };
					int lpNumberOfBytesWritten = 0;
					WriteProcessMemory((int)intPtr2, lpBaseAddress, lpBuffer, 4, ref lpNumberOfBytesWritten);
					ListViewItem1.SelectListViewItem(hwnd, id, num4);
					ControlDoubleClick(hwnd);
					Thread.Sleep(500);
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
								if (!Vip72Process.HasExited)
								{
									Vip72Process.Kill();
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
						if (listViewItem3.Contains("main stream"))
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
		int num = 4482683;
		if (Vip72Process != null && !Vip72Process.HasExited)
		{
			IntPtr parentHandle = FindWindowInProcess(Vip72Process, (string s) => s.StartsWith("VIP72 Socks Client"));
			IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, Vip72Process.Id);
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
				if (Vip72Process.HasExited)
				{
					return false;
				}
				if (Vip72Process.Responding && !((DateTime.Now - now).TotalSeconds > 30.0))
				{
					continue;
				}
				try
				{
					if (!Vip72Process.HasExited)
					{
						Vip72Process.Kill();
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
