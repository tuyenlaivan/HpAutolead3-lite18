using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace AutoLead;

public class SocketManager
{
	public delegate void DisconnectedCallback();

	public DisconnectedCallback _disConnected;

	private string myHost;

	private int myPort;

	private Socket client;

	public const int BUFFER_SIZE = 8192;

	public string stringResult;

	private object obj = new object();

	private StateObject state;

	public int sockeTimeout { get; set; }

	public SocketManager(string host, int port)
	{
		myHost = host;
		myPort = port;
		sockeTimeout = 60000;
		stringResult = "";
		state = new StateObject();
		state._resultCallback = ResultCallback;
	}

	public bool connectToDevice(string ip, int port)
	{
		myHost = ip;
		myPort = port;
		try
		{
			IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(myHost), myPort);
			if (client == null)
			{
				client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			}
			else
			{
				try
				{
					client.Disconnect(reuseSocket: false);
					client.Dispose();
					client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				}
				catch
				{
					client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				}
			}
			IAsyncResult asyncResult = client.BeginConnect(remoteEP, null, null);
			bool flag = asyncResult.AsyncWaitHandle.WaitOne(6000, exitContext: true);
			asyncResult.AsyncWaitHandle.Close();
			asyncResult.AsyncWaitHandle.Dispose();
			if (flag)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool disconnectToDevice()
	{
		try
		{
			sentCommandWithNoResult("exit");
			client.Disconnect(reuseSocket: false);
			client.Dispose();
			client = null;
			return true;
		}
		catch
		{
			client = null;
			return false;
		}
	}

	public bool sentCommandWithNoResult(string command)
	{
		lock (this)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(command + Environment.NewLine);
			try
			{
				stringResult = "";
				state.dataBuilder.Clear();
				client.Send(bytes);
				return true;
			}
			catch
			{
				reconnectDevice();
				return false;
			}
		}
	}

	public byte[] sentCommand(string command)
	{
		byte[] result;
		lock (this)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(command + Environment.NewLine);
			try
			{
				stringResult = "";
				state.dataBuilder.Clear();
				client.BeginSend(bytes, 0, bytes.Length, SocketFlags.None, null, null);
				Receive(client);
				if (string.IsNullOrWhiteSpace(stringResult))
				{
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					while (stopwatch.ElapsedMilliseconds < sockeTimeout)
					{
						if (!string.IsNullOrWhiteSpace(stringResult))
						{
							stopwatch.Stop();
							return Encoding.UTF8.GetBytes(stringResult);
						}
						Thread.Sleep(100);
					}
					stopwatch.Stop();
					if (!string.IsNullOrWhiteSpace(stringResult))
					{
						result = Encoding.UTF8.GetBytes(stringResult);
					}
					else
					{
						reconnectDevice();
						result = null;
					}
				}
				else
				{
					result = Encoding.UTF8.GetBytes(stringResult);
				}
			}
			catch
			{
				reconnectDevice();
				result = null;
			}
		}
		return result;
	}

	public string SendCMDWithResuts(string cmd)
	{
		byte[] bytes = sentCommand(cmd);
		try
		{
			return Encoding.UTF8.GetString(bytes).Replace(";", "").Trim();
		}
		catch
		{
			return "ERROR";
		}
	}

	private void ResultCallback(string result)
	{
		stringResult = result;
	}

	private void Receive(Socket client)
	{
		try
		{
			state.mySocket = client;
			client.BeginReceive(state.datas, 0, 8192, SocketFlags.None, readCallback, state);
		}
		catch (Exception)
		{
		}
	}

	private void readCallback(IAsyncResult dataResult)
	{
		try
		{
			StateObject stateObject = (StateObject)dataResult.AsyncState;
			Socket mySocket = stateObject.mySocket;
			int num = mySocket.EndReceive(dataResult);
			if (num > 0)
			{
				stateObject.dataBuilder.Append(Encoding.UTF8.GetString(stateObject.datas, 0, num));
				if (Encoding.UTF8.GetString(stateObject.datas, 0, num).Contains(";"))
				{
					stateObject._resultCallback?.Invoke(stateObject.dataBuilder.ToString());
				}
				else
				{
					mySocket.BeginReceive(stateObject.datas, 0, 8192, SocketFlags.None, readCallback, stateObject);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private byte[] sentCommand(string command, int timeout)
	{
		lock (this)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(command + Environment.NewLine);
			try
			{
				client.BeginSend(bytes, 0, bytes.Length, SocketFlags.None, null, null);
				byte[] array = new byte[8192];
				if (client.BeginReceive(array, 0, 8192, SocketFlags.None, null, null).AsyncWaitHandle.WaitOne(timeout, exitContext: true))
				{
					if (Encoding.UTF8.GetString(array) == null)
					{
						reconnectDevice();
					}
					return array;
				}
				reconnectDevice();
				return null;
			}
			catch
			{
				reconnectDevice();
				return null;
			}
		}
	}

	public bool reconnectDevice()
	{
		try
		{
			if (client != null)
			{
				_disConnected?.Invoke();
				return connectToDevice(myHost, myPort);
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public string getHost()
	{
		return myHost;
	}

	public int getPort()
	{
		return myPort;
	}

	public bool isConnected()
	{
		return client != null && client.Connected;
	}
}
