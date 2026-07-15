using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace AutoLead;

internal class UpdateHelpter
{
	private string serverhost = "";

	private DownloadProgress downloadform = new DownloadProgress();

	public void checkAndDeployNewVersion()
	{
		if (AppDomain.CurrentDomain.FriendlyName != "_AutoLead.exe")
		{
			Process[] processesByName = Process.GetProcessesByName("_AutoLead");
			while (processesByName.Count() > 0)
			{
				Thread.Sleep(100);
				Process[] array = processesByName;
				foreach (Process process in array)
				{
					try
					{
						process.Kill();
					}
					catch
					{
					}
				}
				processesByName = Process.GetProcessesByName("_AutoLead");
			}
			try
			{
				if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "_AutoLead.exe"))
				{
					MessageBox.Show("Để bật chức năng check IP trước khi mở off và mở ứng dụng, vào tab Setting-> Tick vào ô \"Check IP trước khi mở Link Offer và trước khi mở Ứng dụng \"");
				}
				File.Delete(AppDomain.CurrentDomain.BaseDirectory + "_AutoLead.exe");
				return;
			}
			catch
			{
				return;
			}
		}
		Thread.Sleep(100);
		Process[] processesByName2 = Process.GetProcessesByName("AutoLead");
		while (processesByName2.Count() > 0)
		{
			Process[] array2 = processesByName2;
			foreach (Process process2 in array2)
			{
				try
				{
					process2.Kill();
				}
				catch
				{
				}
			}
			processesByName2 = Process.GetProcessesByName("AutoLead");
			Thread.Sleep(100);
		}
		File.Delete(AppDomain.CurrentDomain.BaseDirectory + "AutoLead.exe");
		File.Copy(AppDomain.CurrentDomain.BaseDirectory + "_AutoLead.exe", AppDomain.CurrentDomain.BaseDirectory + "AutoLead.exe", overwrite: true);
		Process.Start(new ProcessStartInfo
		{
			FileName = "AutoLead.exe",
			WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
		});
		Application.Exit();
		Environment.Exit(0);
	}

	public void checkAndDownloadNewVersion()
	{
		string productVersion = Application.ProductVersion;
		string text = "";
		try
		{
			text = new WebClient().DownloadString(serverhost + "version.txt");
		}
		catch
		{
			MessageBox.Show("Can't conenct to server, please try again", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Application.Exit();
			Environment.Exit(0);
		}
		if (!(productVersion != text.Replace("\r\n", "")))
		{
			return;
		}
		switch (MessageBox.Show("Đã có phiên bản mới, bạn có muốn update không?", Application.ProductName, MessageBoxButtons.YesNo))
		{
		case DialogResult.Yes:
		{
			using WebClient webClient = new WebClient();
			try
			{
				webClient.Credentials = CredentialCache.DefaultNetworkCredentials;
				webClient.DownloadProgressChanged += client_DownloadProgressChanged;
				webClient.DownloadFileCompleted += downloadcompleted;
				webClient.DownloadFileAsync(new Uri(serverhost + "AutoLead.txt"), AppDomain.CurrentDomain.BaseDirectory + "_AutoLead.exe");
			}
			catch
			{
			}
			downloadform.ShowDialog();
			break;
		}
		}
	}

	private void client_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
	{
		double num = double.Parse(e.BytesReceived.ToString());
		double num2 = double.Parse(e.TotalBytesToReceive.ToString());
		double d = num / num2 * 100.0;
		ProgressBar progressBar = downloadform.progressBar1;
		progressBar.Value = int.Parse(Math.Truncate(d).ToString());
		downloadform.progressBar1.Refresh();
	}

	private void downloadcompleted(object sender, AsyncCompletedEventArgs e)
	{
		if (e.Error != null)
		{
			MessageBox.Show("Can't download file, please try again", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			downloadform.Hide();
			return;
		}
		Process.Start(new ProcessStartInfo
		{
			FileName = "_AutoLead.exe",
			WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
		});
		Application.Exit();
		Environment.Exit(0);
	}
}
