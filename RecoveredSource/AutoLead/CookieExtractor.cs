using System;
using System.Collections.Generic;

namespace AutoLead;

public class CookieExtractor
{
	public static Dictionary<string, string> ExtractCookies(string input, List<string> filterKeys)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = input.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			foreach (string filterKey in filterKeys)
			{
				if (!text.Contains(filterKey + "=") && !text.Contains(filterKey + " ="))
				{
					continue;
				}
				int num = text.IndexOf(filterKey, StringComparison.OrdinalIgnoreCase);
				if (num < 0)
				{
					continue;
				}
				string text2 = text.Substring(num);
				string[] array3 = text2.Split(new char[3] { '=', ' ', ';' }, 2, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length >= 2)
				{
					string value = array3[1].Trim();
					if (!dictionary.ContainsKey(filterKey))
					{
						dictionary[filterKey] = value;
					}
				}
			}
			if (dictionary.Count == filterKeys.Count)
			{
				break;
			}
		}
		return dictionary;
	}
}
