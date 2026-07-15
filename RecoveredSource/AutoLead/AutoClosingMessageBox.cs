using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace AutoLead;

public class AutoClosingMessageBox
{
	private System.Threading.Timer _timeoutTimer;

	private string _caption;

	private DialogResult _result;

	private DialogResult _timerResult;

	private const int WM_CLOSE = 16;

	private AutoClosingMessageBox(string text, string caption, int timeout, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, DialogResult timerResult = DialogResult.None)
	{
		_caption = caption;
		_timeoutTimer = new System.Threading.Timer(OnTimerElapsed, null, timeout, -1);
		_timerResult = timerResult;
		using (_timeoutTimer)
		{
			_result = MessageBox.Show(text, caption, buttons, icon);
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	private void OnTimerElapsed(object state)
	{
		IntPtr intPtr = FindWindow("#32770", _caption);
		if (intPtr != IntPtr.Zero)
		{
			SendMessage(intPtr, 16u, IntPtr.Zero, IntPtr.Zero);
		}
		_timeoutTimer.Dispose();
		_result = _timerResult;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	public static DialogResult Show(string text, string caption, int timeout, MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None, DialogResult timerResult = DialogResult.None)
	{
		return new AutoClosingMessageBox(text, caption, timeout, buttons, icon, timerResult)._result;
	}
}
