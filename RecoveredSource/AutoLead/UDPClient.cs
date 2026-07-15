using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace AutoLead;

public class UDPClient
{
	public class State
	{
		public byte[] buffer = new byte[8192];
	}

	private Socket _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

	private const int bufSize = 8192;

	private State state = new State();

	private EndPoint epFrom = new IPEndPoint(IPAddress.Any, 0);

	private AsyncCallback recv = null;

	private UDPSocketConnectCallback callback;

	private UDPSocketDisconnectCallback disconnectCallback;

	private bool monitorStatus = false;

	public UDPClient(string address, int port)
	{
		_socket.Connect(IPAddress.Parse(address), port);
		beginRceiving();
	}

	public void send(string text, UDPSocketConnectCallback callback = null)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		if (callback != null)
		{
			this.callback = callback;
		}
		_socket.BeginSend(bytes, 0, bytes.Length, SocketFlags.None, delegate(IAsyncResult ar)
		{
			State state = (State)ar.AsyncState;
			int num = _socket.EndSend(ar);
			Console.WriteLine("SEND: {0}, {1}", num, text);
		}, state);
	}

	public void monitorConnection(UDPSocketDisconnectCallback callback)
	{
		disconnectCallback = callback;
		Thread thread = new Thread(checkIfResponding);
		thread.Start();
	}

	private void checkIfResponding()
	{
		monitorStatus = false;
		send("ping");
		Thread.Sleep(5000);
		if (monitorStatus)
		{
			checkIfResponding();
		}
		else
		{
			disconnectCallback();
		}
	}

	private void beginRceiving()
	{
		_socket.BeginReceiveFrom(state.buffer, 0, 8192, SocketFlags.None, ref epFrom, recv = delegate(IAsyncResult ar)
		{
			State state = (State)ar.AsyncState;
			int num = _socket.EndReceiveFrom(ar, ref epFrom);
			_socket.BeginReceiveFrom(state.buffer, 0, 8192, SocketFlags.None, ref epFrom, recv, state);
			Console.WriteLine("RECV: {0}: {1}, {2}", epFrom.ToString(), num, Encoding.ASCII.GetString(state.buffer, 0, num));
			callback(Encoding.ASCII.GetString(state.buffer, 0, num));
			monitorStatus = true;
		}, state);
	}
}
