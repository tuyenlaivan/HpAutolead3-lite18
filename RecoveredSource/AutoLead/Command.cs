using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoLead;

public class Command
{
	public static string LOGOUT_ITUNE = "logoutItune\n";

	public static string UPDATE_STATUS = "updateStatus|{cont}\n";

	public static string GET_STATUS = "getStatus";

	public static string LAUNCH_APP = "launchApp|{pkg}\n";

	public static string GET_ITUNES = "checkItunesLogin";

	public static string KILL_SETTINGS = "killSettings";
}
public class command
{
	private delegate void SendControl(byte[] buffer);

	public string GlobalSettingFolder = AppDomain.CurrentDomain.BaseDirectory + "GlobalSetting\\";

	private SendControl sendControl;

	public void GetIDFA()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetIDFA=1{|}");
			sendControl(bytes);
		}
	}

	public void SetIDFA(string idfa)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SetIDFA=" + idfa + "{|}");
			sendControl(bytes);
		}
	}

	public command(DeviceCommunicator comm)
	{
		sendControl = comm.sendData;
	}

	public void ResetMouseSupport()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("ResetMouseSupport=1{|}");
			sendControl(bytes);
		}
	}

	public void addProtectData(string path)
	{
		string text = "AddProtectData";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(string.Concat(text + "=", path, "{|}"));
			sendControl(bytes);
		}
	}

	public void backup(string text)
	{
		string text2 = "Backup";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void backup(string text, string filename, string comment, string timemod, string runtime)
	{
		string text2 = "||";
		string text3 = "Backup";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text3 + "=" + text + text2 + filename + text2 + comment + text2 + timemod + text2 + runtime + "{|}");
			sendControl(bytes);
		}
	}

	public void backupfull(string text, string filename, string comment, string timemod, string runtime)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("Backup=" + text + "||" + filename + "||" + comment + "||" + timemod + "||" + runtime + "{|}");
			sendControl(bytes);
		}
	}

	public void changecarrier(string text)
	{
		string text2 = "FakeCarrier";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void changecarrier(string carriername, string countrycode, string carriercode, string ioscountrycode)
	{
		string text = "FakeCarrier";
		string text2 = "|";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + carriername + text2 + countrycode + text2 + carriercode + text2 + ioscountrycode + "{|}");
			sendControl(bytes);
			Console.WriteLine(text + "=" + carriername + text2 + countrycode + text2 + carriercode + text2 + ioscountrycode + "{|}");
		}
	}

	public void changeNewInfo(string text)
	{
		string text2 = "changeNewInfo";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void hpDeviceInfo(string text)
	{
		string text2 = "hpDeviceInfo";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void changeOldInfo(string text)
	{
		string text2 = "changeOldInfo";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void GetIPAddress()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetIPAddress=1{|}");
			sendControl(bytes);
		}
	}

	public void touch_luna(double x, double y)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("touch_luna=" + x + " " + y + "{|}");
			sendControl(bytes);
		}
	}

	public void LongTouch(double x, double y, double s)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("LongTouch=" + x + " " + y + " " + s + "{|}");
			sendControl(bytes);
		}
	}

	public void GetIPAddressLink(string host)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetIPAddressLink=" + host + "{|}");
			sendControl(bytes);
		}
	}

	public void changelanguage(string text)
	{
		string text2 = "FakeLanguage";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void changeLanIP(string ip)
	{
		string text = "FakeLanIP";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + ip + "{|}");
			sendControl(bytes);
		}
	}

	public void changename(string text)
	{
		string text2 = "FakeDeviceName";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void changeregion(string text)
	{
		string text2 = "FakeRegion";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void changescreen(bool enable, double width, double heigh, double scale)
	{
		string text = "FakeScreen=";
		if (sendControl != null)
		{
			Encoding unicode = Encoding.Unicode;
			string[] array = new string[9] { text, null, null, null, null, null, null, null, null };
			array[1] = Convert.ToByte(enable).ToString();
			array[2] = "|";
			array[3] = width.ToString();
			array[4] = "|";
			array[5] = heigh.ToString();
			array[6] = "|";
			array[7] = scale.ToString();
			array[8] = "{|}";
			byte[] bytes = unicode.GetBytes(string.Concat(array));
			sendControl(bytes);
		}
	}

	public void changetimezone(string text)
	{
		string text2 = "FakeTimezone";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void checkbackup(string filename)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("checkbackup=" + filename + "{|}");
			sendControl(bytes);
		}
	}

	public void checkbackup()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("checkbackup=1{|}");
			sendControl(bytes);
		}
	}

	public void checkip(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("checkip=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void checkrestore()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("checkrestore=1{|}");
			sendControl(bytes);
		}
	}

	public void checkwipe()
	{
		if (Form1.versionX != 8 && sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("checkwipe=1{|}");
			sendControl(bytes);
		}
	}

	public void clearipa()
	{
		string text = "CleanIPA";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void close(string AppID)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("close=" + AppID + "{|}");
			sendControl(bytes);
		}
	}

	public void deletebackup(string text)
	{
		string text2 = "DeleteBackupList";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void disablemouse()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("enablemouse=NO{|}");
			sendControl(bytes);
		}
	}

	public void disableProxy()
	{
		string text = "DisableProxy";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "={|}");
			sendControl(bytes);
		}
		text = "DisableProxySC";
		if (sendControl != null)
		{
			byte[] bytes2 = Encoding.Unicode.GetBytes(text + "={|}");
			sendControl(bytes2);
		}
	}

	public void enablemouse()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("enablemouse=YES{|}");
			sendControl(bytes);
		}
	}

	public void excuteScript(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("script=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void fakebrightness(double brightness)
	{
		string text = "changebrightness";
		if (Form1.versionX != 8 && sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + brightness + "{|}");
			sendControl(bytes);
		}
	}

	public void fakeLocation(bool enable)
	{
		string text = "FakeLocation";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + (enable ? "1" : "0") + "{|}");
			sendControl(bytes);
		}
	}

	public void fakeLocation(bool enable, double latitude, double longitude)
	{
		string text = "FakeLocation=";
		if (sendControl != null)
		{
			Encoding unicode = Encoding.Unicode;
			string[] array = new string[7] { text, null, null, null, null, null, null };
			array[1] = (enable ? "1" : "0");
			array[2] = "|";
			array[3] = latitude.ToString();
			array[4] = "|";
			array[5] = longitude.ToString();
			array[6] = "{|}";
			byte[] bytes = unicode.GetBytes(string.Concat(array));
			sendControl(bytes);
			Console.WriteLine(string.Concat(array));
		}
	}

	public void faketype(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("faketype=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void fakeversion(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("fakeversion=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void getactiveurl()
	{
		string text = "GetActiveUrl=1{|}";
		Console.WriteLine(text);
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text);
			sendControl(bytes);
		}
	}

	public void getAllProtectData()
	{
		string text = "GetAllProtectData";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "={|}");
			sendControl(bytes);
		}
	}

	public void getAppList()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getapp=install{|}");
			sendControl(bytes);
		}
	}

	public void getbackup()
	{
		string text = "GetBackupList";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void getDeviceInfo()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getinfo=1{|}");
			sendControl(bytes);
		}
	}

	public void AuthoriseDevice()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("AuthoriseDevice=1{|}");
			sendControl(bytes);
		}
	}

	public void getfront()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getapp=front{|}");
			sendControl(bytes);
		}
	}

	public void getProtectData(string appID)
	{
		string text = "GetProtectData";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + appID + "{|}");
			sendControl(bytes);
		}
	}

	public void getproxy()
	{
		string text = "GetProxyInfo";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void testCMD(string cmd)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(cmd + "{|}");
			sendControl(bytes);
		}
	}

	public void getSignature(string param, string sign, string id)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getSignature=" + param + "{:}" + sign + "{:}" + id + "{|}");
			sendControl(bytes);
		}
	}

	public void getSubFolder(string path)
	{
		string text = "GetSubFolder";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + path + "{|}");
			sendControl(bytes);
		}
	}

	public void getversion()
	{
		string text = "Getversion";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void installapp(string appId)
	{
		string text = "InstallApp";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + appId + "{|}");
			sendControl(bytes);
		}
	}

	public void mousedown(int x, int y)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("mousedown=" + x + " " + y + "{|}");
			sendControl(bytes);
		}
	}

	public void mouseup(int x, int y)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("mouseup=" + x + " " + y + "{|}");
			sendControl(bytes);
		}
	}

	public void movemouse(int x, int y)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("movemouse=" + x + " " + y + "{|}");
			sendControl(bytes);
		}
	}

	public void openApp(string AppID)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("open=" + AppID + "{|}");
			sendControl(bytes);
		}
	}

	public void openURL(string URL)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("OpenUrl=" + URL + "{|}");
			sendControl(bytes);
		}
	}

	public void pauseScript(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("pausescript=1{|}");
			sendControl(bytes);
		}
	}

	public void randominfo(string fakedata)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("randominfo=" + fakedata + "{|}");
			sendControl(bytes);
		}
	}

	public void randomtouchpause()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("rdtouchPause={|}");
			sendControl(bytes);
		}
	}

	public void randomtouchresume()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("rdtouchResume={|}");
			sendControl(bytes);
		}
	}

	public void randomtouchstop()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("rdtouchStop={|}");
			sendControl(bytes);
		}
	}

	public void removeProtectData(string path)
	{
		string text = "RemoveProtectData";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + path + "{|}");
			sendControl(bytes);
		}
	}

	public void resping()
	{
		string text = "Resping";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "={|}");
			sendControl(bytes);
		}
	}

	public void restore(string text)
	{
		string text2 = "Restore";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void savecomment(string filename, string comment)
	{
		string text = "SaveComment";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + filename + "=" + comment + "{|}");
			sendControl(bytes);
		}
	}

	public void sendcommand(string command)
	{
		Console.WriteLine(command + "{|}");
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(command + "{|}");
			sendControl(bytes);
		}
	}

	public void sendcommand2(string command)
	{
		Console.WriteLine(command);
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(string.Concat(command));
			sendControl(bytes);
		}
	}

	public void sendGetScreenShot()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getscreen=1{|}");
			sendControl(bytes);
		}
	}

	public void sendKeyCode(string keyId)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("ALICheckCode=" + keyId + "{|}");
			sendControl(bytes);
		}
	}

	public void sendKeyId(string keyId)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("ALICheckId=" + keyId + "{|}");
			sendControl(bytes);
		}
	}

	public void sendiTunesAccount(int isDownload, string email, string password, string appid, string appuid)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(isDownload + "|iTunesAccount=" + email + "|" + password + "|" + appid + "|" + appuid + "{|}");
			sendControl(bytes);
		}
	}

	public void sendtext(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("send=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void sendtext2(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("send2=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void SendFull(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SendFull=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeBatteryPercent(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeBatteryPercent=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void set3grate(int rate)
	{
		if (Form1.versionX != 8 && sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("setproperty=3grate||" + rate + "{|}");
			sendControl(bytes);
		}
	}

	public void setipv4(string ipv4, string router, string subnet)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("setIPv4=" + ipv4 + ":" + router + ":" + subnet + "{|}");
			sendControl(bytes);
		}
	}

	public void setProxy(string socks, int port)
	{
		string text = "SetProxy";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + socks + ":" + port + "{|}");
			sendControl(bytes);
		}
	}

	public void setProxy(string socks, int port, bool isSOCK5)
	{
		if (sendControl == null)
		{
			return;
		}
		string text = (isSOCK5 ? "1" : "0");
		string text2 = "";
		string path = GlobalSettingFolder + "bypassDomains.txt";
		if (File.Exists(path))
		{
			string[] array = File.ReadAllText(path).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			if (array.Length != 0)
			{
				text2 = ":" + string.Join("|", array);
			}
		}
		byte[] bytes = Encoding.Unicode.GetBytes("SetProxySC=" + socks + ":" + port + ":" + text + text2 + "{|}");
		sendControl(bytes);
	}

	public void setProxy2(string socks, int port)
	{
		string text = "setProxy2";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + socks + ":" + port + "{|}");
			sendControl(bytes);
		}
	}

	public void setProxyHttp()
	{
		string text = "setProxyHttp";
		if (Form1.versionX == 8 && sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void checkVersion()
	{
		string text = "checkVersion";
		if (Form1.versionX == 8 && sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=1{|}");
			sendControl(bytes);
		}
	}

	public void setReferer(string URL)
	{
		string text = "SetReferer";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + URL + "{|}");
			sendControl(bytes);
		}
	}

	public void setsocks(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("setsocks=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void settime(string text)
	{
		string text2 = "SetTime";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void swipe(double x1, double y1, double x2, double y2, double time)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("swipe=" + x1 + " " + y1 + " " + x2 + " " + y2 + " " + time + "{|}");
			sendControl(bytes);
		}
	}

	public void touch(double x, double y)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("touch=" + x + " " + y + "{|}");
			sendControl(bytes);
		}
	}

	public void touchRandom(double x, double y, double x1, double y1, double time, double speed)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("randomtouch=" + x + " " + y + " " + x1 + " " + y1 + " " + time + " " + speed + "{|}");
			sendControl(bytes);
		}
	}

	public void uninstallapp(string appId)
	{
		string text = "UninstallApp";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text + "=" + appId + "{|}");
			sendControl(bytes);
		}
	}

	public void wipe(string text)
	{
		string text2 = "WipeApp_Luna";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void wipefull(string text)
	{
		string text2 = "WipeFull";
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(text2 + "=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void VerifyAccount(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("VerifyAccount=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void Kids_Restore(string text)
	{
		if (sendControl != null)
		{
			Console.WriteLine("Kids_Restore", text);
			byte[] bytes = Encoding.Unicode.GetBytes("Kids_Restore=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void WipeFull_Kids(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("WipeFull_Kids=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void wipeApp_Luna(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("WipeApp_Luna=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void BackUpApp_Kids(string text, string filename, string comment, string timemod, string runtime)
	{
		if (sendControl != null)
		{
			Console.WriteLine("====>Call Kids_Backup o Command.cs");
			byte[] bytes = Encoding.Unicode.GetBytes("BackUpApp_Kids=" + text + "||" + filename + "||" + comment + "||" + timemod + "||" + runtime + "{|}");
			sendControl(bytes);
		}
	}

	public void UploadOldDevice(string network)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("UploadOldDevice=" + network + "{|}");
			sendControl(bytes);
		}
	}

	public void CheckDeleteIDFA(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("CheckDeleteIDFA=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void fake4G(bool isFake)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("Fake4G=" + (isFake ? "true" : "false") + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeOldDeviceInfo(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeOldDeviceInfo=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void TouchToText(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("TouchToText=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void loadMore(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("loadmore=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void getAllFakeInfo()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getAllFakeInfo=iThanh{|}");
			sendControl(bytes);
		}
	}

	public void getAllProxyFromDevice()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("getAllProxyFromDevice=iThanh{|}");
			sendControl(bytes);
		}
	}

	public void allwayCheckIP(int seconds, int isCheck)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("allwayCheckIP=" + seconds + "," + isCheck + "{|}");
		sendControl(bytes);
	}

	public void fakeIDFAiOS14(bool isFake)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("fakeIDFAiOS14=" + (isFake ? "1" : "0") + "{|}");
		sendControl(bytes);
	}

	public void RemoveAllRRSFiles()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("RemoveAllRRSFiles={|}");
			sendControl(bytes);
		}
	}

	public void GetActiveUrl()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetActiveUrl=1{|}");
			sendControl(bytes);
		}
	}

	public void SetReferer(string URL)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SetReferer=" + URL + "{|}");
			sendControl(bytes);
		}
	}

	public void GetProxyInfo()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetProxyInfo=1{|}");
			sendControl(bytes);
		}
	}

	public void DisableProxy()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("DisableProxySC={|}");
			sendControl(bytes);
		}
	}

	public void SetProxy(string socks, int port, bool isSOCK5)
	{
		if (sendControl != null)
		{
			string text = (isSOCK5 ? "1" : "0");
			string text2 = "";
			string path = GlobalSettingFolder + "bypassDomains.txt";
			string[] array = File.ReadAllText(path).Split(new string[1] { "\r\n" }, StringSplitOptions.None);
			if (array.Length != 0)
			{
				text2 = ":" + string.Join("|", array);
			}
			byte[] bytes = Encoding.Unicode.GetBytes("SetProxySC=" + socks + ":" + port + ":" + text + text2 + "{|}");
			sendControl(bytes);
		}
	}

	public void CleanIPA()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("CleanIPA=1{|}");
			sendControl(bytes);
		}
	}

	public void InstallApp(string appId)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("InstallApp=" + appId + "{|}");
			sendControl(bytes);
		}
	}

	public void UninstallApp(string appId)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("UninstallApp=" + appId + "{|}");
			sendControl(bytes);
		}
	}

	public void OpenURL(string URL)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("OpenUrl=" + URL + "{|}");
			sendControl(bytes);
		}
	}

	public void Resping()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("Resping={|}");
			sendControl(bytes);
		}
	}

	public void WipeApp(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("WipeApp=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void wipeApp_Luna(string bundleID, bool isRemove = false, bool isFake = false)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes($"WipeApp_Luna={bundleID}||{isRemove}||{isFake}" + "{|}");
			sendControl(bytes);
		}
	}

	public void luna_Wipe(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("luna_Wipe=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void WipeFull(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("WipeFull=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void Backup(string text, string filename, string comment, string timemod, string runtime)
	{
		if (sendControl != null)
		{
			Console.WriteLine("====>Call Backup o Command.cs");
			byte[] bytes = Encoding.Unicode.GetBytes("Backup=" + text + "||" + filename + "||" + comment + "||" + timemod + "||" + runtime + "{|}");
			sendControl(bytes);
		}
	}

	public void SaveComment(string filename, string comment)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SaveComment=" + filename + "=" + comment + "{|}");
			sendControl(bytes);
		}
	}

	public void GetBackupList()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetBackupList=0{|}");
			sendControl(bytes);
		}
	}

	public void DeleteBackupList(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("DeleteBackupList=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void Restore(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("Restore=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void GetAllProtectData()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetAllProtectData={|}");
			sendControl(bytes);
		}
	}

	public void GetProtectData(string appID)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetProtectData=" + appID + "{|}");
			sendControl(bytes);
		}
	}

	public void AddProtectData(string path)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("AddProtectData=" + path + "{|}");
			sendControl(bytes);
		}
	}

	public void RemoveProtectData(string path)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("RemoveProtectData=" + path + "{|}");
			sendControl(bytes);
		}
	}

	public void GetSubFolder(string path)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetSubFolder=" + path + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeDeviceInfo(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeDeviceInfo=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeTimezone(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeTimezone=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeCarrier(string carriername, string countrycode, string carriercode, string ioscountrycode)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeCarrier=" + carriername + "|" + countrycode + "|" + carriercode + "|" + ioscountrycode + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeScreen(bool enable, double width, double heigh, double scale)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeScreen=" + Convert.ToByte(enable) + "|" + width + "|" + heigh + "|" + scale + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeDeviceName(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeDeviceName=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeLocation(bool enable)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeLocation=" + (enable ? "1" : "0") + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeLocation(bool enable, double latitude, double longitude)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeLocation=" + (enable ? "1" : "0") + "|" + latitude + "|" + longitude + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeRegion(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeRegion=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeLanguage(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeLanguage=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void FakeLanIP(string ip)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeLanIP=" + ip + "{|}");
			sendControl(bytes);
		}
	}

	private string RemoveSpecialCharacters(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			return Regex.Replace(str, "[/ ,\\\r\n\t\b_]", string.Empty);
		}
		return string.Empty;
	}

	private string checkvalidIPv4(string IPv4)
	{
		if (IPAddress.TryParse(IPv4, out var _))
		{
			return IPv4;
		}
		return RemoveSpecialCharacters(IPv4);
	}

	public void ApplyAppleAccount(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("ApplyAppleAccount=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void GetAppleAccount()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetAppleAccount={|}");
			sendControl(bytes);
		}
	}

	public void GetScrollBarPosition()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetScrollBarPos={|}");
			sendControl(bytes);
		}
	}

	public void selectdomain(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("selectdomain=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void TouchbyDomain(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("touchbydomain=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void touchtohidetext(string text)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("touchtohidetext=" + text + "{|}");
			sendControl(bytes);
		}
	}

	public void searchKey(string text, string domainsearch)
	{
		if (sendControl != null)
		{
			string text2 = domainsearch.ToLower();
			if (text2 == "gg" || text2.Contains("google"))
			{
				byte[] bytes = Encoding.Unicode.GetBytes("searchkeygg=" + text + "{|}");
				sendControl(bytes);
			}
			if (text2 == "b" || text2.Contains("bing"))
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes("searchkeyb=" + text + "{|}");
				sendControl(bytes2);
			}
			if (text2 == "y" || text2.Contains("yahoo"))
			{
				byte[] bytes3 = Encoding.Unicode.GetBytes("searchkeyy=" + text + "{|}");
				sendControl(bytes3);
			}
			if (text2 == "d" || text2.Contains("duckduckgo"))
			{
				byte[] bytes4 = Encoding.Unicode.GetBytes("searchkeyd=" + text + "{|}");
				sendControl(bytes4);
			}
		}
	}

	public void bypassCaptcha()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("bypasscaptcha=iThanh{|}");
			sendControl(bytes);
		}
	}

	public void checkDuplicateIP(string isCheck)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("checkDuplicateIP=" + isCheck + "{|}");
		sendControl(bytes);
	}

	public void inputTextFromClipboard()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("inputTextfromCB={|}");
			sendControl(bytes);
		}
	}

	public void BackUpAppLite_Kids(string text, string filename, string comment, string timemod, string runtime)
	{
		if (sendControl != null)
		{
			Console.WriteLine("====>Call Backup LITE:" + filename);
			byte[] bytes = Encoding.Unicode.GetBytes("BackUpAppLite_Kids=" + text + "||" + filename + "||" + comment + "||" + timemod + "||" + runtime + "{|}");
			sendControl(bytes);
		}
	}

	public void saveLogs(bool action)
	{
		if (sendControl != null)
		{
			if (action)
			{
				byte[] bytes = Encoding.Unicode.GetBytes("saveLogs=1{|}");
				sendControl(bytes);
			}
			else
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes("saveLogs=0{|}");
				sendControl(bytes2);
			}
		}
	}

	public void GetandSaveNewSafariCookies()
	{
		byte[] bytes = Encoding.Unicode.GetBytes("GetandSaveNewSafariCookies={|}");
		sendControl(bytes);
	}

	public void GetandRestoreSafariCookies(string value)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("GetandRestoreSafariCookies=" + value + "{|}");
		sendControl(bytes);
	}

	public void getclipboard()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetClipboard={|}");
			sendControl(bytes);
		}
	}

	public void setCustomUserAgent(string useragent, string bundleID)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("setCustomUserAgent=" + useragent + "|" + bundleID + "{|}");
			sendControl(bytes);
		}
	}

	public void applyFakeCustomUserAgent(bool set)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("applyFakeCustomUserAgent=" + (set ? "1" : "0") + "{|}");
			sendControl(bytes);
		}
	}

	public void smarttouch(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("smarttouch=" + variable + "{|}");
		sendControl(bytes);
	}

	public void SmartSwipe(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("SmartSwipe=" + variable + "{|}");
		sendControl(bytes);
	}

	public void SmartSwipeShort(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("SmartSwipeShort=" + variable + "{|}");
		sendControl(bytes);
	}

	public void smartsafaritouch(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("smartsafaritouch=" + variable + "{|}");
		sendControl(bytes);
	}

	public void smartsafaritouchtext(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("smartsafaritouchtext=" + variable + "{|}");
		sendControl(bytes);
	}

	public void safarisearch(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("safarisearch=" + variable + "{|}");
		sendControl(bytes);
	}

	public void safarigoto(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("safarigoto=" + variable + "{|}");
		sendControl(bytes);
	}

	public void safaritools(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("safaritools=" + variable + "{|}");
		sendControl(bytes);
	}

	public void smarttouchbutton(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("smarttouchbutton=" + variable + "{|}");
		sendControl(bytes);
	}

	public void GetWebObject(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("GetWebObject=" + variable + "{|}");
		sendControl(bytes);
	}

	public void GetObjectSize(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("GetObjectSize=" + variable + "{|}");
		sendControl(bytes);
	}

	public void ScrollObjectIntoView(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("ScrollObjectToView=" + variable + "{|}");
		sendControl(bytes);
	}

	public void ClickbyJs(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("JSClick=" + variable + "{|}");
		sendControl(bytes);
	}

	public void RunJSCode(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("RunJS=" + variable + "{|}");
		sendControl(bytes);
	}

	public void FakeInfoRandom()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("FakeRandomInfo={|}");
			sendControl(bytes);
		}
	}

	public void GetObjectLocation(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("GetObjectLocation=" + variable + "{|}");
		sendControl(bytes);
	}

	public void SwipeFromPoint(string variable)
	{
		byte[] bytes = Encoding.Unicode.GetBytes("SwipeFromPoint=" + variable + "{|}");
		sendControl(bytes);
	}

	public void SwipeFast(double x1, double y1, double x2, double y2, double speed)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SwipeFast=" + x1 + " " + y1 + " " + x2 + " " + y2 + " " + speed + "{|}");
			sendControl(bytes);
		}
	}

	public void SwipeTest(double x1, double y1, double x2, double y2, double speed, double devide)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes($"SwipeFast={x1} {y1} {x2} {y2} {speed} {devide}" + "{|}");
			sendControl(bytes);
		}
	}

	public void LoginApple(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("AppleID=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void ConfigServerData(string info)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("ConfigServerData=" + info + "{|}");
			sendControl(bytes);
		}
	}

	public void isRRSValidOnServer(string bkupInfoString)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("isRRSValidOnServer=" + bkupInfoString + "{|}");
			sendControl(bytes);
		}
	}

	public void UploadAllRRSToServer(string fileName)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("UploadAllRRSToServer=" + fileName + "{|}");
			sendControl(bytes);
		}
	}

	public void GetVPNList()
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("GetVPNList={|}");
			sendControl(bytes);
		}
	}

	public void SwitchVPN(string vpnConfig)
	{
		if (sendControl != null)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("SwitchVPN=" + vpnConfig + "{|}");
			sendControl(bytes);
		}
	}
}
