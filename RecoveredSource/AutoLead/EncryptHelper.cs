using System;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace AutoLead;

public static class EncryptHelper
{
	private const string JsPath = "run_encrypt.js";

	public static string GetDetailEncrypted(string email)
	{
		var value = new
		{
			@params = new
			{
				email = email,
				holder_first_name = "A",
				holder_last_name = "B",
				holder_name = "A B"
			},
			country_code = "JP"
		};
		string value2 = JsonSerializer.Serialize(value);
		try
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "node",
				Arguments = "run_encrypt.js",
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8
			};
			using Process process = Process.Start(startInfo);
			if (process == null)
			{
				Console.WriteLine("❌ Không thể khởi động process Node.js");
				return null;
			}
			process.StandardInput.Write(value2);
			process.StandardInput.Close();
			string text = process.StandardOutput.ReadToEnd();
			string text2 = process.StandardError.ReadToEnd();
			process.WaitForExit();
			if (process.ExitCode != 0)
			{
				Console.WriteLine("❌ Node.js lỗi: " + text2);
				return null;
			}
			return text.Trim();
		}
		catch (Exception ex)
		{
			Console.WriteLine("❌ Lỗi khi chạy Node.js process: " + ex.Message);
			return null;
		}
	}
}
