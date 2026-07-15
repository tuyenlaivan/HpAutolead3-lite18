using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AutoLead;

internal class generateDeviceID
{
	public static string deviceID()
	{
		string text = Guid.NewGuid().ToString();
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		double totalSeconds = (DateTime.Now - dateTime).TotalSeconds;
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes((uint)totalSeconds)).ToArray(), 0, 4);
		memoryStream.Write(randombyte(), 0, 1);
		memoryStream.Write(randombyte(), 0, 1);
		memoryStream.Write(randombyte(), 0, 1);
		memoryStream.Write(randombyte(), 0, 1);
		Stream stream = memoryStream;
		byte[] buffer = new byte[2] { 3, 0 };
		stream.Write(buffer, 0, 2);
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes(hashCode(text))).ToArray(), 0, 4);
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes(hashCode(hmacBase64Value(memoryStream.ToArray(), "d6fc3a4a06adbde89223bvefedc24fecde188aa")))).ToArray(), 0, 4);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public static uint hashCode(string text)
	{
		int num = 31;
		int num2 = 0;
		for (int i = 0; i < text.Length; i++)
		{
			num2 += text[text.Length - i - 1] * (ushort)(int)Math.Pow(num, i);
		}
		return (uint)num2;
	}

	public static string hmacBase64Value(byte[] data, string key)
	{
		HMACSHA1 hMACSHA = new HMACSHA1(Encoding.ASCII.GetBytes(key));
		return Convert.ToBase64String(hMACSHA.ComputeHash(new MemoryStream(data)));
	}

	public static byte[] randombyte()
	{
		return BitConverter.GetBytes(new Random().Next(0, 256));
	}
}
