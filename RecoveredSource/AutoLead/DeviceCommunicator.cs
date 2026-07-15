using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;

namespace AutoLead;

public class DeviceCommunicator
{
	private IDeviceConnectDelegate mCallback;

	private Socket _clientSocket;

	public void connect(string deviceIp, IDeviceConnectDelegate connDelegate, int port)
	{
		mCallback = connDelegate;
		_clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		IPAddress address = IPAddress.Parse(deviceIp);
		_clientSocket.BeginConnect(new IPEndPoint(address, port), ConnectCallback, _clientSocket);
	}

	public void ConnectCallback(IAsyncResult AR)
	{
		try
		{
			Socket socket = (Socket)AR.AsyncState;
			socket.EndConnect(AR);
			Console.WriteLine("Socket connected to {0}", socket.RemoteEndPoint.ToString());
			Receive(socket);
			mCallback.onConnectSuccess();
		}
		catch (SocketException ex)
		{
			SocketException ex2 = ex;
			Console.WriteLine(ex2.ToString());
			mCallback.onConnectFailed(ex2.ToString());
		}
	}

	public void disconnect()
	{
		if (_clientSocket != null)
		{
			try
			{
				_clientSocket.Disconnect(reuseSocket: false);
				_clientSocket = null;
			}
			catch
			{
			}
		}
		onDisconnect("");
	}

	public bool isConnect()
	{
		return _clientSocket != null && _clientSocket.Connected;
	}

	public void onDisconnect(string reason)
	{
		if (mCallback != null)
		{
			mCallback.onConnectFailed(reason);
		}
	}

	private void Receive(Socket client)
	{
		try
		{
			StateObject stateObject = new StateObject
			{
				workSocket = client
			};
			client.BeginReceive(stateObject.buffer, 0, 256, SocketFlags.None, ReceiveCallback, stateObject);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			disconnect();
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void ReceiveCallback(IAsyncResult AR)
	{
		try
		{
			StateObject stateObject = (StateObject)AR.AsyncState;
			Socket workSocket = stateObject.workSocket;
			if (workSocket == _clientSocket)
			{
				int num = workSocket.EndReceive(AR);
				if (num <= 0)
				{
					return;
				}
				stateObject.sb.Append(Encoding.Unicode.GetString(stateObject.buffer, 0, num));
				workSocket.BeginReceive(stateObject.buffer, 0, 256, SocketFlags.None, ReceiveCallback, stateObject);
				string text = stateObject.sb.ToString();
				Console.WriteLine("ReceiveCallback: " + text);
				if (!text.Trim().EndsWith("{[|]}"))
				{
					return;
				}
				string[] array = text.Split(new string[1] { "{[|]}" }, StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != "")
					{
						mCallback.onReceivedCommand(array[i]);
					}
				}
				stateObject.sb.Clear();
			}
			else
			{
				workSocket.Disconnect(reuseSocket: false);
			}
		}
		catch (SocketException ex)
		{
			Console.WriteLine("SocketException: " + ex.ToString());
			disconnect();
		}
	}

	public void SendCallback(IAsyncResult AR)
	{
		try
		{
			Socket socket = (Socket)AR.AsyncState;
			if (socket == _clientSocket)
			{
				socket.EndSend(AR);
			}
			else
			{
				socket.Disconnect(reuseSocket: false);
			}
		}
		catch (SocketException ex)
		{
			Console.WriteLine(ex.ToString());
			disconnect();
		}
	}

	public void sendData(byte[] byteData)
	{
		try
		{
			mCallback.onSendCommand(Encoding.Unicode.GetString(byteData));
			try
			{
				_clientSocket.BeginSend(byteData, 0, byteData.Length, SocketFlags.None, SendCallback, _clientSocket);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				disconnect();
			}
		}
		catch
		{
		}
	}
}
