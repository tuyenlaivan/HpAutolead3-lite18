using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AutoLead.Properties;

namespace AutoLead;

internal class RunData
{
	private static RunData Instance;

	public List<Carrier> carrierList = new List<Carrier>();

	public List<string> listTimeZone = new List<string>();

	public List<countrycode> listCountryCode = new List<countrycode>();

	public List<countrycodeiOS> listCountryCodeiOS = new List<countrycodeiOS>();

	public List<languagecode> listLanguageCode = new List<languagecode>();

	public List<deviceScreens> listscreens = new List<deviceScreens>();

	public List<string> listfirstname = new List<string>();

	public List<string> listlastname = new List<string>();

	public List<string> listemaildomain = new List<string>();

	public List<string> listcommand = new List<string>();

	public List<RegionInfo> regioninfolist = new List<RegionInfo>();

	static RunData()
	{
		Instance = null;
	}

	private RunData()
	{
	}

	public static RunData getInstance()
	{
		if (Instance == null)
		{
			Instance = new RunData();
		}
		return Instance;
	}

	public void loadAllData()
	{
		loadcarrier();
		loadtimezone();
		loadcountrycode();
		loadcountrycodeiOS();
		loadlangcode();
		loadDeviceScreen();
		loadOtherData();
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

	private void loadcountrycode()
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + "countrycode.dat";
		string text = File.ReadAllText(path);
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text2 in array)
		{
			string[] array2 = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array2.Count() >= 2)
			{
				countrycode item = new countrycode
				{
					country = array2[0],
					code = Convert.ToByte(array2[1])
				};
				listCountryCode.Add(item);
			}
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
				listCountryCodeiOS.Add(countrycodeiOS2);
				regioninfolist.Add(regionInfo);
			}
			catch
			{
			}
		}
	}

	private void loadDeviceScreen()
	{
		string[] array = Resources.deviceScreen.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new string[1] { " " }, StringSplitOptions.None);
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

	private void loadlangcode()
	{
		string text = Resources.languagecode;
		string[] array = text.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
		foreach (string text2 in array)
		{
			string[] array2 = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
			languagecode item = new languagecode
			{
				langcode = array2[1],
				langname = array2[0]
			};
			listLanguageCode.Add(item);
		}
	}

	private void loadOtherData()
	{
		listfirstname = new List<string>();
		listlastname = new List<string>();
		listemaildomain = new List<string>();
		listcommand = Resources.scriptcommand.Split(new string[1] { "\r\n" }, StringSplitOptions.None).ToList();
		listfirstname = Resources.firstname.Split(new string[1] { "\r\n" }, StringSplitOptions.None).ToList();
		listlastname = Resources.lastname.Split(new string[1] { "\r\n" }, StringSplitOptions.None).ToList();
		listemaildomain = Resources.emaildomain.Split(new string[1] { "\r\n" }, StringSplitOptions.None).ToList();
	}

	private void loadtimezone()
	{
		string timezone = Resources.timezone;
		listTimeZone = timezone.Split(new string[1] { "\",\"" }, StringSplitOptions.None).ToList();
	}
}
