using System.Net.Sockets;
using System.Text;

namespace AutoLead;

public class StateObject
{
	public delegate void ResultCallback(string result);

	public Socket workSocket = null;

	public const int BufferSize = 256;

	public byte[] buffer = new byte[256];

	public StringBuilder sb = new StringBuilder();

	public ResultCallback _resultCallback;

	public Socket mySocket;

	public const int BUFFER_SIZE = 8192;

	public byte[] datas = new byte[8192];

	public StringBuilder dataBuilder = new StringBuilder();
}
