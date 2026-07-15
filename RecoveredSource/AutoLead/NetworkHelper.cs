using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.Serialization.Json;
using System.Text;

namespace AutoLead;

internal class NetworkHelper
{
	public static string currentFakeIP;

	public static string currentCountry;

	public static string currentZipcode;

	public static float lat;

	public static float lon;

	static NetworkHelper()
	{
		currentZipcode = "";
		lat = 0f;
		lon = 0f;
		currentFakeIP = "";
	}

	public static ipData getIPData(string IpAddress)
	{
		try
		{
			string s = new WebClient().DownloadString("http://ip-api.com/json/" + IpAddress);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ipData));
			MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(s));
			return (ipData)dataContractJsonSerializer.ReadObject((Stream)stream);
		}
		catch
		{
			return null;
		}
	}

	public static string getLocalIpAddress()
	{
		string result = string.Empty;
		IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
		foreach (IPAddress iPAddress in hostAddresses)
		{
			if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
			{
				result = iPAddress.ToString();
				break;
			}
		}
		return result;
	}

	public static bool isHostUp(string ip, int port)
	{
		Ping ping = new Ping();
		try
		{
			PingReply pingReply = ping.Send(ip, port);
			return pingReply != null && pingReply.Status == IPStatus.Success;
		}
		catch
		{
			return false;
		}
	}

	public static string randomLocalIpAddress()
	{
		int num = Utils.randomNumberBetween(0, 100);
		if (num < 50)
		{
			int num2 = Utils.randomNumberBetween(0, 100);
			if (num2 < 50)
			{
				return "192.168.0." + Utils.randomNumberBetween(0, 255);
			}
			if (num2 < 60)
			{
				return "192.168.1." + Utils.randomNumberBetween(0, 255);
			}
			if (num2 >= 80)
			{
				string text = Utils.randomNumberBetween(0, 255).ToString();
				return "192.168." + text + "." + Utils.randomNumberBetween(0, 255);
			}
			return "192.168.2." + Utils.randomNumberBetween(0, 255);
		}
		if (num >= 80)
		{
			return Utils.randomNumberBetween(0, 255) + "." + Utils.randomNumberBetween(0, 255) + "." + Utils.randomNumberBetween(0, 255) + "." + Utils.randomNumberBetween(0, 255);
		}
		int num3 = Utils.randomNumberBetween(0, 100);
		if (num3 < 60)
		{
			return "10.0.0." + Utils.randomNumberBetween(0, 255);
		}
		if (num3 >= 80)
		{
			string text2 = Utils.randomNumberBetween(0, 255).ToString();
			return "10.0." + text2 + "." + Utils.randomNumberBetween(0, 255);
		}
		return "10.0.1." + Utils.randomNumberBetween(0, 255);
	}

	public static bool validateIP(string ipaddress)
	{
		if (!string.IsNullOrWhiteSpace(ipaddress))
		{
			string[] array = ipaddress.Split('.');
			return array.Length == 4 && array.All((string r) => byte.TryParse(r, out var _));
		}
		return false;
	}
}
