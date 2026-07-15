using System;
using System.Security.Cryptography;

namespace AutoLead;

public static class ParamsUtils
{
	public static string GenerateOpenUdid()
	{
		byte[] array = new byte[10];
		using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
		{
			randomNumberGenerator.GetBytes(array);
		}
		string text = BitConverter.ToString(array).Replace("-", "").Substring(0, 13);
		return text.ToUpper();
	}

	public static string GenerateCdid()
	{
		return Guid.NewGuid().ToString();
	}
}
