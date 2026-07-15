using System;
using System.Runtime.InteropServices;

namespace AutoLead;

public class ListViewItem1
{
	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool CloseHandle(IntPtr hObject);

	public static void DoubleClickListView(IntPtr hwnd, uint processId, int item, int subitem)
	{
		NMHDR lpBuffer = default(NMHDR);
		POINT lpBuffer2 = default(POINT);
		IntPtr zero = IntPtr.Zero;
		IntPtr zero2 = IntPtr.Zero;
		lpBuffer.hwndFrom = (int)hwnd;
		lpBuffer.idFrom = 116;
		lpBuffer.code = 515;
		IntPtr zero3 = IntPtr.Zero;
		zero3 = OpenProcess(Win32ProcessAccessType.AllAccess, bInheritHandle: false, processId);
		zero = VirtualAllocEx(zero3, IntPtr.Zero, 2048u, Win32AllocationTypes.MEM_COMMIT, Win32MemoryProtection.PAGE_READWRITE);
		int lpNumberOfBytesWritten = 0;
		WriteProcessMemory(zero3, zero, ref lpBuffer, (uint)Marshal.SizeOf(typeof(NMHDR)), out lpNumberOfBytesWritten);
		lpBuffer2.x = 31;
		lpBuffer2.y = 31;
		zero2 = VirtualAllocEx(zero3, IntPtr.Zero, 2048u, Win32AllocationTypes.MEM_COMMIT, Win32MemoryProtection.PAGE_READWRITE);
		WriteProcessMemory(zero3, zero2, ref lpBuffer2, (uint)Marshal.SizeOf(typeof(POINT)), out lpNumberOfBytesWritten);
		NMITEMACTIVATE lpBuffer3 = new NMITEMACTIVATE
		{
			hdr = zero,
			iItem = item,
			iSubItem = subitem,
			uOldState = 2u,
			uNewState = 0u,
			ptAction = zero2
		};
		IntPtr zero4 = IntPtr.Zero;
		zero4 = VirtualAllocEx(zero3, IntPtr.Zero, 2048u, Win32AllocationTypes.MEM_COMMIT, Win32MemoryProtection.PAGE_READWRITE);
		WriteProcessMemory(zero3, zero4, ref lpBuffer3, (uint)Marshal.SizeOf(typeof(NMITEMACTIVATE)), out lpNumberOfBytesWritten);
		SendMessageTimeout(hwnd, 78, (IntPtr)116, zero4, 2, 5000, IntPtr.Zero);
	}

	[DllImport("user32.dll")]
	private static extern int GetDlgCtrlID(IntPtr hwndCtl);

	public unsafe static string GetListViewItem(IntPtr hwnd, uint processId, int item, int subItem = 0)
	{
		int lpNumberOfBytesWritten = 0;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		try
		{
			LV_ITEM lpBuffer = default(LV_ITEM);
			intPtr3 = Marshal.AllocHGlobal(2048);
			intPtr = OpenProcess(Win32ProcessAccessType.AllAccess, bInheritHandle: false, processId);
			if (intPtr == IntPtr.Zero)
			{
				throw new ApplicationException("Failed to access process!");
			}
			intPtr2 = VirtualAllocEx(intPtr, IntPtr.Zero, 2048u, Win32AllocationTypes.MEM_COMMIT, Win32MemoryProtection.PAGE_READWRITE);
			if (intPtr2 == IntPtr.Zero)
			{
				throw new SystemException("Failed to allocate memory in remote process");
			}
			lpBuffer.mask = 1;
			lpBuffer.iItem = item;
			lpBuffer.iSubItem = subItem;
			lpBuffer.pszText = (char*)(intPtr2.ToInt32() + Marshal.SizeOf(typeof(LV_ITEM)));
			lpBuffer.cchTextMax = 500;
			if (!WriteProcessMemory(intPtr, intPtr2, ref lpBuffer, (uint)Marshal.SizeOf(typeof(LV_ITEM)), out lpNumberOfBytesWritten))
			{
				throw new SystemException("Failed to write to process memory");
			}
			SendMessageTimeout(hwnd, 4171, IntPtr.Zero, intPtr2, 2, 5000, IntPtr.Zero);
			if (!ReadProcessMemory(intPtr, intPtr2, intPtr3, 2048, out lpNumberOfBytesWritten))
			{
				throw new SystemException("Failed to read from process memory");
			}
			return Marshal.PtrToStringUni((IntPtr)(intPtr3.ToInt32() + Marshal.SizeOf(typeof(LV_ITEM))));
		}
		finally
		{
			if (intPtr3 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr3);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				VirtualFreeEx(intPtr, intPtr2, 0, Win32AllocationTypes.MEM_RELEASE);
			}
			if (intPtr != IntPtr.Zero)
			{
				CloseHandle(intPtr);
			}
		}
	}

	[DllImport("kernel32.dll")]
	internal static extern IntPtr OpenProcess(Win32ProcessAccessType dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer, int dwSize, out int lpNumberOfBytesRead);

	public static void SelectListViewItem(IntPtr hwnd, uint processId, int item)
	{
		IntPtr zero = IntPtr.Zero;
		IntPtr zero2 = IntPtr.Zero;
		LV_ITEM lpBuffer = default(LV_ITEM);
		Marshal.AllocHGlobal(2048);
		zero = OpenProcess(Win32ProcessAccessType.AllAccess, bInheritHandle: false, processId);
		zero2 = VirtualAllocEx(zero, IntPtr.Zero, 2048u, Win32AllocationTypes.MEM_COMMIT, Win32MemoryProtection.PAGE_READWRITE);
		lpBuffer.state = 3;
		lpBuffer.stateMask = 3;
		int lpNumberOfBytesWritten = 0;
		WriteProcessMemory(zero, zero2, ref lpBuffer, (uint)Marshal.SizeOf(typeof(LV_ITEM)), out lpNumberOfBytesWritten);
		SendMessageTimeout(hwnd, 4139, (IntPtr)item, zero2, 2, 5000, IntPtr.Zero);
		VirtualFreeEx(zero, zero2, 0, Win32AllocationTypes.MEM_RELEASE);
		CloseHandle(zero);
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, string lParam, int fuFlags, int uTimeout, IntPtr lpdwResult);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam, int fuFlags, int uTimeout, IntPtr lpdwResult);

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, Win32AllocationTypes flWin32AllocationType, Win32MemoryProtection flProtect);

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	internal static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, int dwSize, Win32AllocationTypes dwFreeType);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, ref LV_ITEM lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, ref NMITEMACTIVATE lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, ref POINT lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, ref NMHDR lpBuffer, uint nSize, out int lpNumberOfBytesWritten);
}
