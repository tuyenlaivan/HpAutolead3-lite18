using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RemoteViewing.Vnc;
using RemoteViewing.Windows.Forms;

namespace AutoLead;

public class MyVncControl : UserControl
{
	private int _x;

	private int _y;

	private int _buttons;

	private const int WM_CLIPBOARDUPDATE = 797;

	private IContainer components;

	private Bitmap _bitmap;

	private VncClient _client;

	private string _expectedClipboard = "";

	private HashSet<int> _keysyms = new HashSet<int>();

	public double ScaleX { get; set; } = 1.0;

	public double ScaleY { get; set; } = 1.0;

	public VncClient Client
	{
		get
		{
			return _client;
		}
		set
		{
			if (_client != value)
			{
				if (_client != null)
				{
					_client.Bell -= HandleBell;
					_client.Connected -= HandleConnected;
					_client.ConnectionFailed -= HandleConnectionFailed;
					_client.Closed -= HandleClosed;
					_client.FramebufferChanged -= HandleFramebufferChanged;
					_client.RemoteClipboardChanged -= HandleRemoteClipboardChanged;
				}
				_client = value;
				if (_client != null)
				{
					_client.Bell += HandleBell;
					_client.Connected += HandleConnected;
					_client.ConnectionFailed += HandleConnectionFailed;
					_client.Closed += HandleClosed;
					_client.FramebufferChanged += HandleFramebufferChanged;
					_client.RemoteClipboardChanged += HandleRemoteClipboardChanged;
				}
				ClearInputState();
				UpdateFramebuffer(force: true);
			}
		}
	}

	[DefaultValue(true)]
	public bool AllowInput { get; set; }

	[DefaultValue(false)]
	public bool AllowRemoteCursor { get; set; }

	public bool AllowClipboardSharingFromServer { get; set; }

	public bool AllowClipboardSharingToServer { get; set; }

	[DefaultValue(VncControlSizeMode.AutoSize)]
	public VncControlSizeMode SizeMode { get; set; }

	public event EventHandler Connected;

	public event EventHandler ConnectionFailed;

	public event EventHandler Closed;

	private static int GetMouseMask(MouseButtons button)
	{
		return button switch
		{
			MouseButtons.Left => 1, 
			MouseButtons.Middle => 2, 
			MouseButtons.Right => 4, 
			_ => 0, 
		};
	}

	private void SendMouseUpdate()
	{
		if (Client != null && AllowInput)
		{
			int num = (int)((double)_x * ScaleX);
			int num2 = (int)((double)_y * ScaleY);
			Client.SendPointerEvent(num, num2, _buttons);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		this.DoubleBuffered = true;
		base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		base.Name = "VncControl";
		base.Size = new System.Drawing.Size(200, 185);
		base.Paint += new System.Windows.Forms.PaintEventHandler(VncControl_Paint);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(VncControl_KeyDown);
		base.KeyUp += new System.Windows.Forms.KeyEventHandler(VncControl_KeyUp);
		base.MouseDown += new System.Windows.Forms.MouseEventHandler(VncControl_MouseDown);
		base.MouseEnter += new System.EventHandler(VncControl_MouseEnter);
		base.MouseLeave += new System.EventHandler(VncControl_MouseLeave);
		base.MouseMove += new System.Windows.Forms.MouseEventHandler(VncControl_MouseMove);
		base.MouseUp += new System.Windows.Forms.MouseEventHandler(VncControl_MouseUp);
		base.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(VncControl_PreviewKeyDown);
		base.Resize += new System.EventHandler(VncControl_Resize);
		base.ResumeLayout(false);
	}

	public MyVncControl()
	{
		AllowInput = true;
		AllowRemoteCursor = false;
		Client = new VncClient();
		SizeMode = VncControlSizeMode.AutoSize;
		InitializeComponent();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.DesignMode)
		{
			try
			{
				AddClipboardFormatListener(base.Handle);
			}
			catch
			{
			}
		}
	}

	protected override void OnHandleDestroyed(EventArgs e)
	{
		if (!base.DesignMode)
		{
			try
			{
				RemoveClipboardFormatListener(base.Handle);
			}
			catch
			{
			}
		}
		base.OnHandleDestroyed(e);
	}

	protected override void WndProc(ref Message m)
	{
		if (!base.DesignMode && AllowClipboardSharingToServer && m.Msg == 797)
		{
			string text = "";
			try
			{
				if (Clipboard.ContainsText())
				{
					text = Clipboard.GetText();
				}
			}
			catch (ExternalException)
			{
			}
			if (text.Length != 0 && _client != null && text != _expectedClipboard)
			{
				_expectedClipboard = text;
				_client.SendLocalClipboardChange(text);
			}
		}
		base.WndProc(ref m);
	}

	private void ClearInputState()
	{
		_buttons = 0;
		foreach (int keysym in _keysyms)
		{
			SendKeyUpdate(keysym, pressed: false);
		}
		_keysyms.Clear();
	}

	private void UpdateFramebuffer(bool force, VncFramebuffer framebuffer)
	{
		if (framebuffer == null)
		{
			return;
		}
		int num = framebuffer.Width;
		int num2 = framebuffer.Height;
		if (_bitmap == null || _bitmap.Width != num || _bitmap.Height != num2 || force)
		{
			_bitmap = new Bitmap(num, num2, PixelFormat.Format32bppRgb);
			VncBitmap.CopyFromFramebuffer(framebuffer, new VncRectangle(0, 0, num, num2), _bitmap, 0, 0);
			if (SizeMode == VncControlSizeMode.AutoSize)
			{
				base.ClientSize = new Size(num, num2);
			}
			Invalidate();
		}
	}

	private void UpdateFramebuffer(bool force)
	{
		if (_client != null)
		{
			VncFramebuffer framebuffer = _client.Framebuffer;
			UpdateFramebuffer(force, framebuffer);
		}
	}

	private void HandleBell(object sender, EventArgs e)
	{
		SystemSounds.Beep.Play();
	}

	private void HandleConnected(object sender, EventArgs e)
	{
		BeginInvoke((Action)delegate
		{
			_expectedClipboard = "";
			ClearInputState();
			this.Connected?.Invoke(this, EventArgs.Empty);
		});
	}

	private void HandleConnectionFailed(object sender, EventArgs e)
	{
		BeginInvoke((Action)delegate
		{
			ClearInputState();
			this.ConnectionFailed?.Invoke(this, EventArgs.Empty);
		});
	}

	private void HandleClosed(object sender, EventArgs e)
	{
		BeginInvoke((Action)delegate
		{
			ClearInputState();
			this.Closed?.Invoke(this, EventArgs.Empty);
		});
	}

	private void HandleFramebufferChanged(object sender, FramebufferChangedEventArgs e)
	{
		BeginInvoke((Action)delegate
		{
			if (!base.DesignMode && _client != null)
			{
				VncFramebuffer framebuffer = _client.Framebuffer;
				if (framebuffer != null)
				{
					lock (framebuffer.SyncRoot)
					{
						UpdateFramebuffer(force: false, framebuffer);
						if (_bitmap != null)
						{
							for (int i = 0; i < e.RectangleCount; i++)
							{
								VncRectangle rectangle = e.GetRectangle(i);
								VncBitmap.CopyFromFramebuffer(framebuffer, rectangle, _bitmap, rectangle.X, rectangle.Y);
							}
						}
					}
					if (TryComputeDestinationBounds(out var destination))
					{
						double num = (double)destination.Width / (double)_bitmap.Width;
						double num2 = (double)destination.Height / (double)_bitmap.Height;
						for (int j = 0; j < e.RectangleCount; j++)
						{
							VncRectangle rectangle2 = e.GetRectangle(j);
							double num3 = (double)destination.X + (double)rectangle2.X * num;
							double a = num3 + (double)rectangle2.Width * num;
							double num4 = (double)destination.Y + (double)rectangle2.Y * num2;
							double a2 = num4 + (double)rectangle2.Height * num2;
							int num5 = (int)Math.Floor(num3);
							int num6 = (int)Math.Ceiling(a) - num5;
							int num7 = (int)Math.Floor(num4);
							int num8 = (int)Math.Ceiling(a2) - num7;
							Invalidate(new Rectangle(num5, num7, num6, num8));
						}
					}
				}
			}
		});
	}

	private void HandleRemoteClipboardChanged(object sender, RemoteClipboardChangedEventArgs e)
	{
		if (AllowClipboardSharingFromServer && e.Contents.Length != 0 && _expectedClipboard != e.Contents)
		{
			try
			{
				Clipboard.SetText(e.Contents);
				_expectedClipboard = e.Contents;
			}
			catch (ExternalException)
			{
			}
		}
	}

	private void SendKeyUpdate(int keysym, bool pressed)
	{
		if (_client != null && AllowInput)
		{
			_client.SendKeyEvent(keysym, pressed);
		}
	}

	private void VncControl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		if (!base.DesignMode && AllowInput)
		{
			e.IsInputKey = true;
		}
	}

	protected override void OnLostFocus(EventArgs e)
	{
		base.OnLostFocus(e);
		if (!base.DesignMode)
		{
			ClearInputState();
		}
	}

	private void VncControl_KeyDown(object sender, KeyEventArgs e)
	{
		if (!base.DesignMode)
		{
			int num = VncKeysym.FromKeyCode(e.KeyCode);
			if (num >= 0)
			{
				SendKeyUpdate(num, pressed: true);
				_keysyms.Add(num);
			}
		}
	}

	private void VncControl_KeyUp(object sender, KeyEventArgs e)
	{
		if (!base.DesignMode)
		{
			int num = VncKeysym.FromKeyCode(e.KeyCode);
			if (num >= 0)
			{
				SendKeyUpdate(num, pressed: false);
				_keysyms.Remove(num);
			}
		}
	}

	private void VncControl_MouseEnter(object sender, EventArgs e)
	{
		if (!base.DesignMode && AllowRemoteCursor)
		{
			Cursor.Show();
		}
	}

	private void VncControl_MouseLeave(object sender, EventArgs e)
	{
		if (!base.DesignMode && AllowRemoteCursor)
		{
			Cursor.Show();
		}
	}

	private void VncControl_MouseDown(object sender, MouseEventArgs e)
	{
		if (!base.DesignMode)
		{
			_x = e.X;
			_y = e.Y;
			_buttons |= GetMouseMask(e.Button);
			SendMouseUpdate();
		}
	}

	private void VncControl_MouseUp(object sender, MouseEventArgs e)
	{
		if (!base.DesignMode)
		{
			_x = e.X;
			_y = e.Y;
			_buttons &= ~GetMouseMask(e.Button);
			SendMouseUpdate();
		}
	}

	private void VncControl_MouseMove(object sender, MouseEventArgs e)
	{
		if (!base.DesignMode)
		{
			_x = e.X;
			_y = e.Y;
			SendMouseUpdate();
		}
	}

	private void SendMouseScroll(bool down)
	{
		int num = (down ? 16 : 8);
		_buttons |= num;
		SendMouseUpdate();
		_buttons &= ~num;
		SendMouseUpdate();
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (!base.DesignMode)
		{
			_x = e.X;
			_y = e.Y;
			if (e.Delta < 0)
			{
				SendMouseScroll(down: false);
			}
			else if (e.Delta > 0)
			{
				SendMouseScroll(down: true);
			}
		}
	}

	private bool TryComputeDestinationBounds(out Rectangle destination)
	{
		destination = default(Rectangle);
		if (_bitmap == null)
		{
			return false;
		}
		int num = _bitmap.Width;
		int num2 = _bitmap.Height;
		int num3 = base.ClientSize.Width;
		int num4 = base.ClientSize.Height;
		if (num < 1 || num2 < 1 || num3 < 1 || num4 < 1)
		{
			return false;
		}
		switch (SizeMode)
		{
		case VncControlSizeMode.Center:
			destination = new Rectangle((num3 - num) / 2, (num4 - num2) / 2, num, num2);
			break;
		case VncControlSizeMode.Stretch:
			destination = new Rectangle(0, 0, num3, num4);
			break;
		case VncControlSizeMode.Zoom:
		{
			double num5 = (double)num / (double)num2;
			double num6 = (double)num3 / (double)num4;
			int num7;
			int num8;
			if (num5 > num6)
			{
				num7 = num3;
				num8 = (int)Math.Max(1.0, (double)num3 / num5);
			}
			else
			{
				num7 = (int)Math.Max(1.0, (double)num4 * num5);
				num8 = num4;
			}
			destination = new Rectangle((num3 - num7) / 2, (num4 - num8) / 2, num7, num8);
			break;
		}
		default:
			destination = new Rectangle(0, 0, num, num2);
			break;
		}
		return true;
	}

	private void VncControl_Paint(object sender, PaintEventArgs e)
	{
		if (!base.DesignMode && TryComputeDestinationBounds(out var destination))
		{
			Rectangle srcRect = new Rectangle(0, 0, _bitmap.Width, _bitmap.Height);
			e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			e.Graphics.DrawImage(_bitmap, destination, srcRect, GraphicsUnit.Pixel);
		}
	}

	[DllImport("user32", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool AddClipboardFormatListener(IntPtr handle);

	[DllImport("user32", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool RemoveClipboardFormatListener(IntPtr handle);

	private void VncControl_Resize(object sender, EventArgs e)
	{
		if (!base.DesignMode)
		{
			Invalidate();
		}
	}
}
