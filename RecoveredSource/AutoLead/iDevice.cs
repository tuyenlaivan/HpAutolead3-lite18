using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using AutoLead.Properties;
using NodaTime.TimeZones;

namespace AutoLead;

public class iDevice
{
	private List<deviceScreens> listscreens = new List<deviceScreens>();

	private List<countrycodeiOS> listcountrycodeiOS = new List<countrycodeiOS>();

	private List<Carrier> carrierList = new List<Carrier>();

	private static readonly Random getrandom;

	private static readonly object syncLock;

	public string advertisingID { get; set; }

	public string aliDeviceID { get; }

	public string buildversion { get; set; }

	public Carrier carrier { get; set; }

	public string country { get; set; }

	public string countryCode { get; set; }

	public string currency { get; set; }

	public int height { get; set; }

	public string language { get; set; }

	public double latude { get; set; }

	public string loginId { get; set; }

	public double longtude { get; set; }

	public string model { get; set; }

	public string modelType { get; set; }

	public string name { get; set; }

	public double scale { get; set; }

	public string timezone { get; set; }

	public string version { get; set; }

	public int width { get; set; }

	static iDevice()
	{
		getrandom = new Random();
		syncLock = new object();
	}

	public iDevice()
	{
		loadcountrycodeiOS();
		loadcarrier();
		loadscreen();
	}

	public iDevice(string szmodeltype, string versiontype, string IPAddress)
	{
		loadcountrycodeiOS();
		loadcarrier();
		loadscreen();
		string[] array = new string[2] { "iPhone", "iPad" };
		string[] array2 = new string[2] { "8", "9" };
		string text = szmodeltype;
		string text2 = versiontype;
		if (text == "")
		{
			text = array[GetRandomNumber(0, array.Count())];
		}
		if (text2 == "")
		{
			text2 = array2[GetRandomNumber(0, array2.Count())];
		}
		modelType = text;
		randomdevice(text, text2);
		setCountryByIP(IPAddress);
		advertisingID = Guid.NewGuid().ToString().ToUpper();
		aliDeviceID = generateAliDeviceID();
		loginId = "";
	}

	private string generateAliDeviceID()
	{
		string text = Guid.NewGuid().ToString();
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		double totalSeconds = (DateTime.Now - dateTime).TotalSeconds;
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes((uint)totalSeconds)).ToArray(), 0, 4);
		memoryStream.Write(generateDeviceID.randombyte(), 0, 1);
		memoryStream.Write(generateDeviceID.randombyte(), 0, 1);
		memoryStream.Write(generateDeviceID.randombyte(), 0, 1);
		memoryStream.Write(generateDeviceID.randombyte(), 0, 1);
		Stream stream = memoryStream;
		byte[] buffer = new byte[2] { 3, 0 };
		stream.Write(buffer, 0, 2);
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes(generateDeviceID.hashCode(text))).ToArray(), 0, 4);
		memoryStream.Write(Enumerable.Reverse(BitConverter.GetBytes(generateDeviceID.hashCode(generateDeviceID.hmacBase64Value(memoryStream.ToArray(), "d6fc3a4a06adbde89223bvefedc24fecde188aa")))).ToArray(), 0, 4);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string GetAliHeaderRequest()
	{
		string text = "Accept-Language: " + language + "-" + countryCode;
		text += "\r\nq: 1";
		text += "\r\nContent-Type: application/x-www-form-UrlPathEncoded";
		return text + "\r\nUser-Agent: " + GetAliUserAgent();
	}

	public string GetAliUserAgent()
	{
		return string.Format("iAliexpress/{0} ({1}; iOS {2}; Scale/{3}.00)", "5.0.2", modelType, version, scale);
	}

	public countrycodeiOS getCountryInfoByCountryCode(string countryCode)
	{
		return listcountrycodeiOS.First((countrycodeiOS x) => x.countrycode == countryCode);
	}

	private ipData getIPData(string IpAddress)
	{
		try
		{
			string s = new WebClient().DownloadString("http://pro.ip-api.com/json/" + IpAddress + "?key=iUMpTiybEvs8wJl");
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ipData));
			MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(s));
			return (ipData)dataContractJsonSerializer.ReadObject((Stream)stream);
		}
		catch
		{
			return null;
		}
	}

	public countrycodeiOS getRandomCountryInfo()
	{
		Random random = new Random();
		return listcountrycodeiOS[random.Next(0, listcountrycodeiOS.Count)];
	}

	public static int GetRandomNumber(int min, int max)
	{
		lock (syncLock)
		{
			return getrandom.Next(min, max);
		}
	}

	public string GetUserAgent()
	{
		string text = version.First() + ".0";
		string text2 = ((text == "9.0") ? "601.1" : "600.1.4");
		string text3 = ((text == "9.0") ? "601.1.46" : "600.1.4");
		object[] array = new object[7] { modelType, null, null, null, null, null, null };
		array[1] = ((modelType == "iPad") ? "" : " iPhone");
		array[2] = version.Replace(".", "_");
		array[3] = text3;
		array[4] = text;
		array[5] = buildversion;
		array[6] = text2;
		return string.Format("Mozilla/5.0 ({0}; CPU{1} OS {2} like Mac OS X) AppleWebKit/{3} (KHTML, like Gecko) Version/{4} Mobile/{5} Safari/{6}", array);
	}

	private void loadcarrier()
	{
		string[] array = Resources.carrierlist.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text in array)
		{
			string[] array2 = text.Split(new string[1] { "||" }, StringSplitOptions.None);
			Carrier item = new Carrier
			{
				CarrierName = array2[0],
				country = array2[1],
				ISOCountryCode = array2[2],
				mobileCarrierCode = array2[3],
				mobileCountryCode = array2[4]
			};
			carrierList.Add(item);
		}
	}

	private void loadcountrycodeiOS()
	{
		string text = Resources.countrycodeiOS;
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text2 in array)
		{
			try
			{
				string[] array2 = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
				RegionInfo regionInfo = new RegionInfo(array2[0]);
				countrycodeiOS countrycodeiOS2 = new countrycodeiOS
				{
					countrycode = array2[0],
					countryname = regionInfo.EnglishName
				};
				if (array2.Count() != 1)
				{
					countrycodeiOS2.languageCode = array2[1];
				}
				else
				{
					countrycodeiOS2.languageCode = "en";
				}
				countrycodeiOS2.currency = regionInfo.ISOCurrencySymbol;
				listcountrycodeiOS.Add(countrycodeiOS2);
			}
			catch
			{
			}
		}
	}

	private void loadscreen()
	{
		string[] array = Resources.deviceScreen.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text in array)
		{
			string[] array2 = text.Split(new string[1] { " " }, StringSplitOptions.None);
			deviceScreens item = new deviceScreens
			{
				model = array2[0],
				width = Convert.ToDouble(array2[1]),
				heigh = Convert.ToDouble(array2[2]),
				scale = Convert.ToDouble(array2[3])
			};
			listscreens.Add(item);
		}
	}

	private void randomdevice(string deviceType, string deviceVersion)
	{
		string text = "Model=iPhone6,1&Name=VIET’s iPhone&Version=9.3.3&Serial=F17M7A36FNJJ&Type=iPhone&FakeVersion=" + deviceVersion + "&FakeType=" + deviceType;
		string requestUriString = "http://cpa.appmobi247.com/random/namenew1?" + text;
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
		httpWebRequest.UserAgent = "autoleadios";
		try
		{
			Stream responseStream = httpWebRequest.GetResponse().GetResponseStream();
			string text2 = new StreamReader(responseStream).ReadToEnd();
			string[] array = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array.Count() >= 5)
			{
				name = array[0].Split(new string[1] { "=" }, StringSplitOptions.None)[1];
				version = array[1].Split(new string[1] { "=" }, StringSplitOptions.None)[1];
				buildversion = array[3].Split(new string[1] { "=" }, StringSplitOptions.None)[1];
				model = array[4].Split(new string[1] { "=" }, StringSplitOptions.None)[1];
				deviceScreens deviceScreens2 = listscreens.FirstOrDefault((deviceScreens x) => x.model == model);
				if (deviceScreens2 == null)
				{
					throw new Exception("Device not exist in database");
				}
				width = Convert.ToInt32(deviceScreens2.width);
				height = Convert.ToInt32(deviceScreens2.heigh);
				scale = Convert.ToDouble(deviceScreens2.scale);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void setCountryByIP(string IP)
	{
		ipData iPData = getIPData(IP);
		if (iPData != null)
		{
			timezone = iPData.timezone;
			countrycodeiOS countryInfoByCountryCode = getCountryInfoByCountryCode(iPData.countryCode);
			country = countryInfoByCountryCode.countryname;
			countryCode = countryInfoByCountryCode.countrycode;
			currency = countryInfoByCountryCode.currency;
			language = countryInfoByCountryCode.languageCode;
			double num = (double)GetRandomNumber(-10000, 10000) / 100000.0;
			double num2 = (double)GetRandomNumber(-10000, 10000) / 100000.0;
			latude = iPData.lat + num;
			longtude = iPData.lon + num2;
			List<Carrier> list = carrierList.Where((Carrier x) => x.country.Contains(country)).ToList();
			carrier = list[GetRandomNumber(0, list.Count)];
		}
	}

	public void setRandomCountry()
	{
		countrycodeiOS randomCountryInfo = getRandomCountryInfo();
		country = randomCountryInfo.countryname;
		countryCode = randomCountryInfo.countrycode;
		currency = randomCountryInfo.currency;
		language = randomCountryInfo.languageCode;
		List<string> list = (from x in TzdbDateTimeZoneSource.Default.ZoneLocations
			where x.CountryCode == countryCode
			select x.ZoneId).ToList();
		timezone = list[GetRandomNumber(0, list.Count)];
		List<Carrier> list2 = carrierList.Where((Carrier x) => x.country == country).ToList();
		carrier = list2[GetRandomNumber(0, list2.Count)];
	}
}
