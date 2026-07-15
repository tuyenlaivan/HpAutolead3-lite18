using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Routrek.SSHC;

namespace AutoLead;

public class SshChecker
{
	private SSHConnection _conn;

	private Socket _socket;

	private Reader _reader;

	private SSHConnectionParameter _f;

	public static int _sshTimeOut;

	private string Host;

	private string User;

	private string Pass;

	public static bool checkDone;

	public static bool isFresh;

	private bool SSHConnectTimeout = false;

	static SshChecker()
	{
		checkDone = false;
		isFresh = false;
	}

	public bool CheckFresh(string SSH, int timeout)
	{
		try
		{
			string[] array = SSH.Split('|');
			Host = array[0].Trim();
			User = array[1].Trim();
			Pass = array[2].Trim();
			_f = new SSHConnectionParameter
			{
				UserName = User,
				Password = Pass,
				Protocol = SSHProtocol.SSH2,
				AuthenticationType = AuthenticationType.Password,
				WindowSize = 4096
			};
			_reader = new Reader();
			_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
			{
				SendTimeout = timeout,
				ReceiveTimeout = timeout
			};
			_socket.Connect(new IPEndPoint(IPAddress.Parse(Host), 22));
			_sshTimeOut = timeout;
			new Thread(SetSSHConnectionTimeout).Start();
			_conn = SSHConnection.Connect(_f, _reader, _socket);
			if (SSHConnectTimeout)
			{
				throw new Exception("SSH Connect Timeout");
			}
			_reader._conn = _conn;
			SSHChannel pf = _conn.ForwardPort(_reader, "ip-api.com", 80, "localhost", 80);
			_reader._pf = pf;
			int num = timeout;
			while (!_reader._ready && num > 0)
			{
				num--;
				Thread.Sleep(1000);
			}
			if (!_reader._ready && num <= 0)
			{
				throw new Exception("Reader._ready timeout");
			}
			_reader.Host = Host;
			_reader.User = User;
			_reader.Pass = Pass;
			_reader.SetHTTPRequestTimeout();
			checkDone = false;
			_reader._pf.Transmit(Encoding.ASCII.GetBytes("GET /json HTTP/1.1\r\nHost:\r\n\r\n"));
			DateTime now = DateTime.Now;
			while (!checkDone)
			{
				Thread.Sleep(100);
				if ((DateTime.Now - now).TotalSeconds <= (double)timeout)
				{
					continue;
				}
				throw new Exception("Request timeout");
			}
			if (!isFresh)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private void SetSSHConnectionTimeout()
	{
		int num = _sshTimeOut;
		while (num > 0)
		{
			num--;
			Thread.Sleep(1000);
			if (_conn != null)
			{
				break;
			}
		}
		if (num <= 0 && _conn == null)
		{
			SSHConnectTimeout = true;
			try
			{
				_socket.Disconnect(reuseSocket: false);
			}
			catch
			{
			}
			try
			{
				_socket.Close();
			}
			catch
			{
			}
			try
			{
				_f = new SSHConnectionParameter();
			}
			catch
			{
			}
			try
			{
				_reader = new Reader();
			}
			catch
			{
			}
		}
	}
}
