using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;

namespace AutoLead;

internal class Utils
{
	public static string anaURL(string URL, string curip, string deviceip)
	{
		if (NetworkHelper.validateIP(curip))
		{
			if (curip != "")
			{
				string[] array = curip.Split(new string[1] { "." }, StringSplitOptions.None);
				string newValue = array[0] + "." + array[1];
				string newValue2 = array[0] + "." + array[1] + "." + array[2];
				URL = URL.Replace("{ip_2}", newValue);
				URL = URL.Replace("{ip_3}", newValue2);
			}
			URL = URL.Replace("{id}", deviceip.Split(new string[1] { "." }, StringSplitOptions.None)[3]);
			MatchCollection matchCollection = new Regex("{number_(.*?)}").Matches(URL);
			int num = 0;
			foreach (object item in matchCollection)
			{
				Match match = (Match)item;
				string value = match.Groups[1].Value;
				Random random = new Random();
				int count = Convert.ToInt32(value);
				Random random2 = new Random();
				string text = new string((from s in Enumerable.Repeat("123456789", count)
					select s[random2.Next(s.Length)]).ToArray());
				URL = URL.Remove(match.Index - num, match.Length);
				URL = URL.Insert(match.Index - num, text);
				num += match.Length - text.Length;
				Thread.Sleep(10);
			}
			matchCollection = new Regex("{randomnum\\((.*?)\\)}").Matches(URL);
			num = 0;
			foreach (object item2 in matchCollection)
			{
				Match match2 = (Match)item2;
				string value2 = match2.Groups[1].Value;
				string[] array2 = value2.Replace(" ", string.Empty).Split(new string[1] { "," }, StringSplitOptions.None);
				if (array2.Count() == 2)
				{
					Random random3 = new Random();
					int count2 = random3.Next(Convert.ToInt32(array2[0]), Convert.ToInt32(array2[1]) + 1);
					Random random4 = new Random();
					string text2 = new string((from s in Enumerable.Repeat("123456789", count2)
						select s[random4.Next(s.Length)]).ToArray());
					URL = URL.Remove(match2.Index - num, match2.Length);
					URL = URL.Insert(match2.Index - num, text2);
					num += match2.Length - text2.Length;
					Thread.Sleep(10);
				}
			}
			matchCollection = new Regex("{string_(.*?)}").Matches(URL);
			num = 0;
			foreach (object item3 in matchCollection)
			{
				Match match3 = (Match)item3;
				string value3 = match3.Groups[1].Value;
				Random random5 = new Random();
				int count3 = Convert.ToInt32(value3);
				Random random6 = new Random();
				string text3 = new string((from s in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz", count3)
					select s[random6.Next(s.Length)]).ToArray());
				URL = URL.Remove(match3.Index - num, match3.Length);
				URL = URL.Insert(match3.Index - num, text3);
				num += match3.Length - text3.Length;
				Thread.Sleep(10);
			}
			matchCollection = new Regex("{randomtext\\((.*?)\\)}").Matches(URL);
			num = 0;
			foreach (object item4 in matchCollection)
			{
				Match match4 = (Match)item4;
				string value4 = match4.Groups[1].Value;
				string[] array3 = value4.Replace(" ", string.Empty).Split(new string[1] { "," }, StringSplitOptions.None);
				if (array3.Count() == 2)
				{
					Random random7 = new Random();
					int count4 = random7.Next(Convert.ToInt32(array3[0]), Convert.ToInt32(array3[1]) + 1);
					Random random8 = new Random();
					string text4 = new string((from s in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz", count4)
						select s[random8.Next(s.Length)]).ToArray());
					URL = URL.Remove(match4.Index - num, match4.Length);
					URL = URL.Insert(match4.Index - num, text4);
					num += match4.Length - text4.Length;
					Thread.Sleep(10);
				}
			}
			return URL;
		}
		return URL;
	}

	public static double ConvertToUnixTimestamp(DateTime date)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
		return Math.Floor((date.ToUniversalTime() - dateTime).TotalSeconds);
	}

	public static appInfo getBundleIdentityByURL(string URL, string region = null)
	{
		appInfo appInfo2 = new appInfo();
		appInfo2.bundleId = "";
		try
		{
			URL = URL.Replace("itms-appss", "https");
			URL = URL.Replace("itms-apps", "https");
			Match match = new Regex("/id([0-9]+)").Match(URL);
			Match match2 = new Regex("\\b\\w{2,2}\\b").Match(URL);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				string value2 = match2.Groups[0].Value;
				value2 = ((string.IsNullOrEmpty(value2) || value2.Length != 2) ? region : value2.Replace("/", ""));
				string text = "https://itunes.apple.com/lookup?id=" + value + ((value2 != null) ? ("&country=" + value2) : "");
				Console.WriteLine(text);
				string input = new StreamReader(((HttpWebRequest)WebRequest.Create(text)).GetResponse().GetResponseStream()).ReadToEnd();
				Match match3 = new Regex("\"bundleId\":\"(.*?)\"").Match(input);
				Match match4 = new Regex("\"trackCensoredName\":\"(.*?)\"").Match(input);
				if (match3.Success && match4.Success)
				{
					appInfo2.bundleId = match3.Groups[1].Value;
					appInfo2.name = match4.Groups[1].Value;
				}
				else
				{
					appInfo2.bundleId = "";
					appInfo2.name = "";
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("getBundleIdentityByURL exception: " + ex.Message);
		}
		return appInfo2;
	}

	public static int[] getCenterPointOfRectangle(Rectangle rect, float scaled = 0.49f)
	{
		int num = (int)Math.Floor((float)(rect.X + rect.Width / 2) * scaled);
		int num2 = (int)Math.Floor((float)(rect.Y + rect.Height / 2) * scaled);
		return new int[2] { num, num2 };
	}

	public static string getCountryCodeFromCountryName(string ctName)
	{
		List<countrycodeiOS> listCountryCodeiOS = RunData.getInstance().listCountryCodeiOS;
		countrycodeiOS countrycodeiOS2 = listCountryCodeiOS.Find((countrycodeiOS x) => x.countryname.Equals(ctName));
		return (countrycodeiOS2 == null) ? "" : countrycodeiOS2.countrycode;
	}

	public static string getCountryNameFromCountryCode(string ctCode)
	{
		List<countrycodeiOS> listCountryCodeiOS = RunData.getInstance().listCountryCodeiOS;
		countrycodeiOS countrycodeiOS2 = listCountryCodeiOS.Find((countrycodeiOS x) => x.countrycode.Equals(ctCode));
		return (countrycodeiOS2 == null) ? "" : countrycodeiOS2.countryname;
	}

	public static int randomNumberBetween(int min, int max)
	{
		return new Random().Next(min, max);
	}

	public static List<List<T>> splitList<T>(List<T> mainList, int nSubList = 1)
	{
		nSubList = ((mainList.Count < nSubList) ? mainList.Count : nSubList);
		List<List<T>> list = new List<List<T>>();
		for (int i = 0; i < nSubList; i++)
		{
			list.Add(new List<T>());
		}
		int num = 0;
		foreach (T main in mainList)
		{
			list[num].Add(main);
			int num2 = num + 1;
			num = num2;
			num = num2 % nSubList;
		}
		return list;
	}
}
