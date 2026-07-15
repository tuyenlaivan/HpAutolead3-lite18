#define DEBUG
using System;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Routrek.SSHC;

namespace AutoLead;

public class Reader : ISSHConnectionEventReceiver, ISSHChannelEventReceiver
{
	public SSHConnection _conn;

	public SSHChannel _pf;

	public bool _ready;

	public int LineIndex;

	public string Host;

	public string User;

	public string Pass;

	private DateTime StartRequest;

	private DateTime EndRequest;

	public PortForwardingCheckResult CheckPortForwardingRequest(string host, int port, string originator_host, int originator_port)
	{
		return new PortForwardingCheckResult
		{
			allowed = true,
			channel = this
		};
	}

	public void EstablishPortforwarding(ISSHChannelEventReceiver rec, SSHChannel channel)
	{
		_pf = channel;
	}

	public void OnAuthenticationPrompt(string[] msg)
	{
		Debug.WriteLine("Auth Prompt " + msg[0]);
	}

	public void OnChannelClosed()
	{
		Debug.WriteLine("Channel closed");
		_conn.Disconnect("");
	}

	public void OnChannelEOF()
	{
		_pf.Close();
		Debug.WriteLine("Channel EOF");
	}

	public void OnChannelError(Exception error, string msg)
	{
		Debug.WriteLine("Channel ERROR: " + msg);
	}

	public void OnChannelReady()
	{
		_ready = true;
	}

	public void OnConnectionClosed()
	{
		Debug.WriteLine("Connection closed");
	}

	public void OnData(byte[] data, int offset, int length)
	{
		EndRequest = DateTime.Now;
		TimeSpan timeSpan = EndRequest - StartRequest;
		string text = Encoding.ASCII.GetString(data, offset, length);
		bool flag = text.Length > 0;
		try
		{
			_conn.CancelForwardedPort("localhost", 80);
		}
		catch
		{
		}
		try
		{
			_pf.Close();
		}
		catch
		{
		}
		try
		{
			_conn.Disconnect("");
		}
		catch
		{
		}
		try
		{
			_conn.Close();
		}
		catch
		{
		}
		Match match = Regex.Match(text, "\"country\"\\:\\s?\"(?<country>[^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);
		if (match.Success)
		{
			string value = match.Groups["country"].Value;
		}
		match = Regex.Match(text, "\"region\"\\:\\s?\"(?<region>[^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);
		if (match.Success)
		{
			string value2 = match.Groups["region"].Value;
		}
		match = Regex.Match(text, "\"city\"\\:\\s?\"(?<city>[^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Multiline);
		if (match.Success)
		{
			string value3 = match.Groups["city"].Value;
		}
		if (!flag)
		{
			throw new Exception("HTTP Response is empty");
		}
		SshChecker.checkDone = true;
		if (flag)
		{
			SshChecker.isFresh = true;
		}
	}

	public void OnDebugMessage(bool always_display, byte[] data)
	{
		Debug.WriteLine("DEBUG: " + Encoding.ASCII.GetString(data));
	}

	public void OnError(Exception error, string msg)
	{
		Debug.WriteLine("ERROR: " + msg);
	}

	public void OnExtendedData(int type, byte[] data)
	{
		Debug.WriteLine("EXTENDED DATA");
	}

	public void OnIgnoreMessage(byte[] data)
	{
		Debug.WriteLine("Ignore: " + Encoding.ASCII.GetString(data));
	}

	public void OnMiscPacket(byte type, byte[] data, int offset, int length)
	{
	}

	public void OnUnknownMessage(byte type, byte[] data)
	{
		Debug.WriteLine("Unknown Message " + type);
	}

	public void SetHTTPRequestTimeout()
	{
		StartRequest = DateTime.Now;
		int num = SshChecker._sshTimeOut;
		if (num > 0)
		{
			num--;
			Thread.Sleep(1000);
		}
		if (num <= 0 && false)
		{
			try
			{
				_conn.CancelForwardedPort("localhost", 80);
			}
			catch
			{
			}
			try
			{
				_pf.Close();
			}
			catch
			{
			}
			try
			{
				_conn.Disconnect("");
			}
			catch
			{
			}
			try
			{
				_conn.Close();
			}
			catch
			{
			}
			throw new Exception("SSH Connect Timeout");
		}
	}
}
