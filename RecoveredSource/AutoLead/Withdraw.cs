using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Web;
using RestSharp;

namespace AutoLead;

public static class Withdraw
{
	public static string GenerateEmail(string domain = "gmail.com")
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		string arg = Guid.NewGuid().ToString("N").Substring(0, 8);
		return $"{num}_{arg}@{domain}";
	}

	public static string GenerateDeviceId(string prefix = "7497")
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		Random random = new Random();
		int num2 = random.Next(100000, 1000000);
		string text = $"{prefix}{num}{num2}";
		return text.Substring(0, 19);
	}

	public static string GetMyselfUserId(SessionHeaders sessionHeader, SessionParams sessionParams, string proxy)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		string text = null;
		DateTime utcNow = DateTime.UtcNow;
		Random random = new Random();
		int num = random.Next(72800, 172800);
		int num2 = (int)utcNow.AddSeconds(-num).Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		string text2 = "https://www.tiktok.com/api/user/following/request/list/?WebIdLastTime=" + num2 + "&aid=" + sessionHeader.Aid + "&app_language=en&app_name=tiktok_web&browser_language=en-US&browser_name=Mozilla&browser_online=true&browser_platform=Win32&browser_version=5.0%20%28Windows%20NT%2010.0%3B%20Win64%3B%20x64%29%20AppleWebKit%2F537.36%20%28KHTML%2C%20like%20Gecko%29%20Chrome%2F132.0.0.0%20Safari%2F537.36&channel=tiktok_web&cookie_enabled=true&count=20&data_collection_enabled=true&device_id=7505659312523298322&device_platform=web_pc&focus_state=false&from_page=setting&history_len=2&is_fullscreen=false&is_page_visible=true&max_time=0&os=windows&priority_region=JP&referer=&region=JP&screen_height=768&screen_width=1366&tz_name=Asia%2FTokyo&user_is_login=true&webcast_language=en";
		CookieContainer cookieContainer = new CookieContainer();
		HttpClientHandler val = new HttpClientHandler
		{
			Proxy = new WebProxy(proxy),
			UseProxy = true,
			CookieContainer = cookieContainer
		};
		string[] array = sessionHeader.Cookies.Split(';');
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string[] array3 = text3.Split(new char[1] { '=' }, 2);
			if (array3.Length == 2)
			{
				string name = array3[0].Trim();
				string value = array3[1].Trim();
				val.CookieContainer.Add(new Uri("https://www.tiktok.com"), new Cookie(name, value));
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["User-Agent"] = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/132.0.0.0 Safari/537.36",
			["referer"] = "https://www.tiktok.com/setting",
			["dnt"] = "1",
			["priority"] = "u=1, i",
			["sec-ch-ua"] = "\"Not A(Brand\";v=\"8\", \"Chromium\";v=\"132\", \"Google Chrome\";v=\"132\"",
			["sec-ch-ua-mobile"] = "?0",
			["sec-ch-ua-platform"] = "\"Windows\"",
			["sec-fetch-dest"] = "empty",
			["sec-fetch-mode"] = "cors",
			["sec-fetch-site"] = "same-origin",
			["accept-language"] = "ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7",
			["Cookie"] = sessionHeader.Cookies
		};
		HttpClient val2 = new HttpClient((HttpMessageHandler)(object)val);
		try
		{
			HttpRequestMessage val3 = new HttpRequestMessage(HttpMethod.Get, text2);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				((HttpHeaders)val3.Headers).TryAddWithoutValidation(item.Key, item.Value);
			}
			HttpResponseMessage result = val2.SendAsync(val3).Result;
			string result2 = result.Content.ReadAsStringAsync().Result;
			Console.WriteLine(result2);
			result.EnsureSuccessStatusCode();
			return JsonSerializer.Deserialize<JsonElement>(result2).GetProperty("myself_user_id").GetString();
		}
		catch
		{
			return null;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public static int GetWalletCashAmount(SessionHeaders sessionHeader, SessionParams sessionParams, string proxy, string credentials = null)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		string text = "https://api22-normal-c-alisg.tiktokv.com/tiktok/incentive/v1/wallet/balance";
		CookieContainer cookieContainer = new CookieContainer();
		WebProxy webProxy = new WebProxy();
		if (!string.IsNullOrEmpty(proxy))
		{
			webProxy = new WebProxy(proxy);
			if (!string.IsNullOrEmpty(credentials))
			{
				WebProxy webProxy2 = new WebProxy(proxy);
				webProxy2.Credentials = new NetworkCredential(credentials.Split(':')[0], credentials.Split(':')[1]);
				webProxy = webProxy2;
			}
		}
		HttpClientHandler val = new HttpClientHandler
		{
			CookieContainer = cookieContainer,
			UseCookies = true,
			UseProxy = !string.IsNullOrEmpty(proxy),
			Proxy = ((!string.IsNullOrEmpty(proxy)) ? webProxy : null)
		};
		string[] array = sessionHeader.Cookies.Split(';');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split(new char[1] { '=' }, 2);
			if (array3.Length == 2)
			{
				string name = array3[0].Trim();
				string value = array3[1].Trim();
				val.CookieContainer.Add(new Uri("https://api22-normal-c-alisg.tiktokv.com"), new Cookie(name, value));
			}
		}
		HttpClient val2 = new HttpClient((HttpMessageHandler)(object)val);
		try
		{
			Dictionary<string, string> source = sessionParams.ToParamsDict(new Dictionary<string, string> { { "enter_from", "bottom_tab" } });
			string text3 = string.Join("&", source.Select((KeyValuePair<string, string> p) => p.Key + "=" + WebUtility.UrlEncode(p.Value)));
			string text4 = text + "?" + text3;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["User-Agent"] = $"(Linux; Android {sessionParams.OsVersion}; {sessionParams.DeviceType} Build/UD1A.231105.004) Mobile PIA/2.4.1  trill_{sessionParams.VersionCode} JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/{sessionParams.VersionName} ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/{sessionParams.Aid} Spark/1.5.0.10-bugfixPIANativeWorker ";
			dictionary["x-tt-multi-sids"] = "7484061988571022343%3A1ee83afd56a70ea1c66342f00ffb4d61";
			dictionary["sdk-version"] = "2";
			dictionary["x-bd-kmsv"] = "0";
			dictionary["x-tt-dm-status"] = "login=1;ct=1;rt=1";
			dictionary["x-ss-req-ticket"] = sessionHeader.ReqTicket.ToString();
			dictionary["multi_login"] = "1";
			dictionary["passport-sdk-version"] = "19";
			dictionary["pns_event_id"] = "332";
			dictionary["x-vc-bdturing-sdk-version"] = "2.3.6.i18n";
			dictionary["x-tt-store-region"] = "jp";
			dictionary["x-tt-store-region-src"] = "uid";
			dictionary["rpc-persist-pyxis-policy-v-tnc"] = "1";
			dictionary["x-ss-dp"] = sessionHeader.Aid.ToString();
			dictionary["x-tt-trace-id"] = "00-44e073a31068013d8ce652061116ffff-44e073a31068013d-01";
			dictionary["Cookie"] = sessionHeader.Cookies;
			Dictionary<string, string> dictionary2 = dictionary;
			for (int num = 0; num < 5; num++)
			{
				try
				{
					HttpRequestMessage val3 = new HttpRequestMessage(HttpMethod.Get, text4);
					foreach (KeyValuePair<string, string> item in dictionary2)
					{
						((HttpHeaders)val3.Headers).TryAddWithoutValidation(item.Key, item.Value);
					}
					HttpResponseMessage result = val2.SendAsync(val3).GetAwaiter().GetResult();
					string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
					Console.WriteLine(result2);
					result.EnsureSuccessStatusCode();
					string s = JsonSerializer.Deserialize<JsonElement>(result2).GetProperty("data").GetProperty("display_format")
						.GetProperty("cash")
						.GetProperty("amount_value")
						.GetString();
					return int.Parse(s);
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Thử lần {num + 1} thất bại: {ex.Message}");
					if (num == 4)
					{
						Console.WriteLine("Đã hết số lần thử lại.");
						return -1;
					}
					Thread.Sleep(3000);
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return -1;
	}

	public static GiftCardInfo TakeGiftCard(SessionHeaders sessionHeader, SessionParams sessionParams, string proxy, string credentials = null)
	{
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected O, but got Unknown
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Expected O, but got Unknown
		string text = "https://api22-normal-c-alisg.tiktokv.com/tiktok/incentive/v1/wallet/take_gift_card";
		Dictionary<string, string> source = sessionParams.ToParamsDict(new Dictionary<string, string> { { "request_tag_from", "h5" } });
		string text2 = string.Join("&", source.Select((KeyValuePair<string, string> p) => p.Key + "=" + WebUtility.UrlEncode(p.Value)));
		string text3 = text + "?" + text2;
		var value = new
		{
			payment_method = "GIFTEESELECTPAY",
			enter_from = "bottom_tab"
		};
		string text4 = JsonSerializer.Serialize(value);
		DateTime utcNow = DateTime.UtcNow;
		Random random = new Random();
		int num = random.Next(72800, 172800);
		int num2 = (int)utcNow.AddSeconds(-num).Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["x-tt-token"] = sessionHeader.X_Tt_Token;
		dictionary["x-vc-bdturing-sdk-version"] = "2.3.6.i18n";
		dictionary["x-tt-pba-enable"] = "1";
		dictionary["is-mockip"] = "1";
		dictionary["pns-att-enable"] = "1";
		dictionary["x-tt-request-tag"] = "n=0";
		dictionary["passport-sdk-version"] = "19";
		dictionary["x-ss-cookie"] = sessionHeader.Cookies.Replace(";", "; ").Replace("  ", " ");
		dictionary["oec-vc-sdk-version"] = "3.0.7.i18n";
		dictionary["tt-request-time"] = num2.ToString();
		dictionary["User-Agent"] = "com.ss.android.ugc.tiktok.lite/330602 (Linux; U; Android " + sessionParams.OsVersion + "; ja_JP; " + sessionParams.DeviceType + "; Build/UD1A.231105.004; Cronet/TTNetVersion:4e40e6bb 2024-01-30 QuicVersion:ce58f68a 2024-01-12)";
		dictionary["Content-Type"] = "application/json";
		dictionary["x-tt-multi-sids"] = "8484061988571022343%3A1ee83afd56a70ea1c66342f00ffb4d61";
		dictionary["sdk-version"] = "2";
		dictionary["x-bd-kmsv"] = "0";
		dictionary["x-tt-dm-status"] = "login=1;ct=1;rt=1";
		dictionary["x-ss-req-ticket"] = sessionHeader.ReqTicket.ToString();
		dictionary["multi_login"] = "1";
		dictionary["passport-sdk-version"] = "19";
		dictionary["pns_event_id"] = "539";
		dictionary["x-vc-bdturing-sdk-version"] = "2.3.6.i18n";
		dictionary["x-ss-stub"] = "D3E18C575EC4C7D91F150691F65B518D";
		dictionary["x-tt-store-region"] = "jp";
		dictionary["x-tt-store-region-src"] = "uid";
		dictionary["rpc-persist-pyxis-policy-v-tnc"] = "1";
		dictionary["x-ss-dp"] = sessionParams.Aid.ToString();
		dictionary["x-tt-trace-id"] = "00-44ef14ee1068013d8ce65206110bffff-44ef14ee1068013d-01";
		dictionary["Cookie"] = sessionHeader.Cookies;
		Dictionary<string, string> dictionary2 = dictionary;
		CookieContainer cookieContainer = new CookieContainer();
		WebProxy webProxy = new WebProxy(proxy);
		webProxy.Credentials = new NetworkCredential(credentials.Split(':')[0], credentials.Split(':')[1]);
		WebProxy proxy2 = webProxy;
		HttpClientHandler val = new HttpClientHandler
		{
			Proxy = proxy2,
			UseProxy = true,
			CookieContainer = cookieContainer
		};
		string[] array = sessionHeader.Cookies.Split(';');
		string[] array2 = array;
		foreach (string text5 in array2)
		{
			string[] array3 = text5.Split(new char[1] { '=' }, 2);
			if (array3.Length == 2)
			{
				string name = array3[0].Trim();
				string value2 = array3[1].Trim();
				val.CookieContainer.Add(new Uri("https://api22-normal-c-alisg.tiktokv.com"), new Cookie(name, value2));
			}
		}
		HttpClient val2 = new HttpClient((HttpMessageHandler)(object)val);
		try
		{
			for (int num4 = 0; num4 < 5; num4++)
			{
				try
				{
					HttpRequestMessage val3 = new HttpRequestMessage(HttpMethod.Post, text3);
					val3.Content = (HttpContent)new StringContent(text4, Encoding.UTF8, "application/json");
					foreach (KeyValuePair<string, string> item in dictionary2)
					{
						((HttpHeaders)val3.Headers).TryAddWithoutValidation(item.Key, item.Value);
					}
					HttpResponseMessage result = val2.SendAsync(val3).Result;
					string result2 = result.Content.ReadAsStringAsync().Result;
					Console.WriteLine(result2);
					File.WriteAllText("TakeGiftCard.txt", result2);
					result.EnsureSuccessStatusCode();
					string text6 = JsonSerializer.Deserialize<JsonElement>(result2).GetProperty("data").GetProperty("cashier_url")
						.GetString();
					if (string.IsNullOrEmpty(text6))
					{
						return null;
					}
					return new GiftCardInfo
					{
						FpSceneTn = ExtractQueryValue(text6, "fp_scene_tn"),
						FpToken = ExtractQueryValue(text6, "fp_token"),
						OrderId = ExtractQueryValue(text6, "order_id"),
						RawUrl = text6
					};
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Thử lần {num4 + 1} thất bại: {ex.Message}");
					if (num4 == 4)
					{
						Console.WriteLine("Đã hết số lần thử lại.");
						return null;
					}
					Thread.Sleep(3000);
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return null;
	}

	public static string ExtractQueryValue(string url, string key)
	{
		try
		{
			Uri uri = new Uri(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			return nameValueCollection.Get(key);
		}
		catch
		{
			return null;
		}
	}

	public static string GetLinkedEmailId(string amount, string userId, string email, GiftCardInfo giftInfo, SessionParams sessionParams, string proxy, string credentials, string cache)
	{
		if (!string.IsNullOrEmpty(cache))
		{
			return cache;
		}
		string text = BindEmail(amount, userId, email, giftInfo, sessionParams, proxy, credentials);
		File.WriteAllText("Caches/" + userId + ".cache", text);
		return text;
	}

	private static string BindEmail(string amount, string userId, string email, GiftCardInfo giftInfo, SessionParams sessionParams, string proxy, string credentials = null)
	{
		string result = null;
		Dictionary<string, string> queryParams = new Dictionary<string, string>
		{
			{ "__status_bar", "true" },
			{ "aid", "473824" },
			{ "brand", "GIFTEESELECTPAY" },
			{ "country_code", "JP" },
			{ "currency", "pipo_withdraw_gc_points" },
			{
				"device_id",
				sessionParams.DeviceId.ToString()
			},
			{ "fp_scene_tn", giftInfo.FpSceneTn },
			{ "fp_token", giftInfo.FpToken },
			{ "hide_nav_bar", "1" },
			{ "is_optimized", "1" },
			{ "language", "ja" },
			{ "order_id", giftInfo.OrderId },
			{ "page_enter_from", "gift_card_redeem" },
			{ "status_bar_height", "24" },
			{ "use_forest", "1" },
			{ "use_spark", "1" }
		};
		string text = "Mozilla/5.0 (Linux; Android " + sessionParams.OsVersion + "; " + sessionParams.DeviceType + " Build/64.1.A.0.869; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/135.0.7049.38 Mobile Safari/537.36 trill_" + sessionParams.VersionCode + " JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/" + sessionParams.VersionName + " ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/473824 Spark/1.5.0.10-bugfix AppVersion/" + sessionParams.VersionName;
		string detailEncrypted = EncryptHelper.GetDetailEncrypted(email);
		var jsonBody = new
		{
			use_pms = true,
			payment_method_id = "pm_po_gc_gifteeselectpay_c_d",
			merchant_user_id = userId,
			product_code = "VIRTUALGOODS_PAYOUT",
			source = "GIFTCARD_CASHIER",
			risk_info = JsonSerializer.Serialize(new
			{
				user_agent = text,
				aid = "1180",
				device_type = "Pixel 6 Pro",
				device_id = sessionParams.DeviceId,
				channel = "googleplay",
				device_platform = "android",
				netType = "wifi",
				version_code = "330602",
				version_name = "33.6.2",
				app_name = "lite",
				cash_amount = amount,
				currency = "JPY",
				did = sessionParams.DeviceId
			}),
			biz_merchant_id = "11202304EJQwK1",
			payment_method = "GIFTEESELECTPAY",
			detail_encrypted = detailEncrypted,
			type = 2,
			country_code = "JP",
			bind_merchant_id = "",
			event_tracking_extra = new
			{
				merchant_id = "11202304EJQwK1",
				country_code = "JP",
				fp_scene_tn = giftInfo.FpSceneTn,
				device_id = "7496784228634363393",
				device_type = "Mobile",
				device_source = "Android",
				model = "Hosted-page"
			}
		};
		string cookies = "fp_session_id=" + giftInfo.FpToken + "; fp_u_token=" + giftInfo.FpToken + "; starling-language=ja";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("User-Agent", text);
		dictionary.Add("Accept", "application/json, text/plain, */*");
		dictionary.Add("Content-Type", "application/json");
		dictionary.Add("sec-ch-ua-platform", "\"Android\"");
		dictionary.Add("pipo-fp-token", giftInfo.FpToken);
		dictionary.Add("sec-ch-ua", "\"Android WebView\";v=\"135\", \"Not-A.Brand\";v=\"8\", \"Chromium\";v=\"135\"");
		dictionary.Add("sec-ch-ua-mobile", "?1");
		dictionary.Add("origin", "https://cashier-sg.pipopay.com");
		dictionary.Add("x-requested-with", "com.ss.android.ugc.tiktok.lite");
		dictionary.Add("sec-fetch-site", "same-origin");
		dictionary.Add("sec-fetch-mode", "cors");
		dictionary.Add("sec-fetch-dest", "empty");
		dictionary.Add("referer", $"https://cashier-sg.pipopay.com/pipo_fe/virtual_goods/gift-card?__status_bar=true&aid=473824&brand=GIFTEESELECTPAY&country_code=JP&currency=pipo_withdraw_gc_points&device_id={sessionParams.DeviceId}&FpSceneTn={giftInfo.FpSceneTn}&FpToken={giftInfo.FpToken}&hide_nav_bar=1&is_optimized=1&language=ja&order_id={giftInfo.OrderId}&page_enter_from=gift_card_redeem&status_bar_height=24&use_forest=1&use_spark=1");
		dictionary.Add("accept-language", "ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7");
		dictionary.Add("priority", "u=1, i");
		Dictionary<string, string> headers = dictionary;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				RequestsClient requestsClient = new RequestsClient("https://cashier-sg.pipopay.com", proxy, credentials);
				RestResponse restResponse = requestsClient.Post("/pipo_fe/virtual_goods/api/pipo-proxy/cashier/v1/pi/bind", queryParams, headers, cookies, jsonBody);
				string content = restResponse.Content;
				Console.WriteLine(content);
				using JsonDocument jsonDocument = JsonDocument.Parse(content);
				string text2 = jsonDocument.RootElement.GetProperty("data").GetProperty("instrument_id").GetString();
				result = text2;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Thử lần {i + 1} thất bại: {ex.Message}");
				Thread.Sleep(3000);
				if (i == 4)
				{
					Console.WriteLine("❌ Đã hết số lần thử lại.");
					return null;
				}
				continue;
			}
			break;
		}
		return result;
	}

	public static string CreateOrder(int amount, string uid, string instrumentId, GiftCardInfo giftInfo, SessionParams sessionParams, string proxy, string credentials = null)
	{
		Dictionary<string, string> queryParams = new Dictionary<string, string>
		{
			{ "__status_bar", "true" },
			{ "aid", "473824" },
			{ "brand", "GIFTEESELECTPAY" },
			{ "country_code", "JP" },
			{ "currency", "pipo_withdraw_gc_points" },
			{
				"device_id",
				sessionParams.DeviceId.ToString()
			},
			{ "fp_scene_tn", giftInfo.FpSceneTn },
			{ "fp_token", giftInfo.FpToken },
			{ "hide_nav_bar", "1" },
			{ "is_optimized", "1" },
			{ "language", "ja" },
			{ "order_id", giftInfo.OrderId },
			{ "page_enter_from", "gift_card_redeem" },
			{ "status_bar_height", "24" },
			{ "use_forest", "1" },
			{ "use_spark", "1" }
		};
		string text = "Mozilla/5.0 (Linux; Android " + sessionParams.OsVersion + "; " + sessionParams.DeviceType + " Build/64.1.A.0.869; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/135.0.7049.38 Mobile Safari/537.36 trill_" + sessionParams.VersionCode + " JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/" + sessionParams.VersionName + " ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/473824 Spark/1.5.0.10-bugfix AppVersion/" + sessionParams.VersionName;
		Console.WriteLine(instrumentId);
		var jsonBody = new
		{
			order_id = giftInfo.OrderId,
			instrument_id = instrumentId.ToString(),
			amount = amount.ToString(),
			merchant_user_id = uid.ToString(),
			country_code = "JP",
			merchant_id = "11202304EJQwK1",
			payment_method = "GIFTEESELECTPAY",
			payment_params = new
			{
				product_id = "AX4AAPuZqMHt2EadmRQd9P4t2ybQK",
				token_amount = (amount * 100).ToString(),
				allow_reachout = "True"
			},
			event_tracking_extra = new
			{
				merchant_id = "11202304EJQwK1",
				country_code = "JP",
				fp_scene_tn = giftInfo.FpSceneTn,
				device_id = sessionParams.DeviceId.ToString(),
				device_type = "Mobile",
				device_source = "Android",
				model = "Hosted-page"
			},
			risk_info = JsonSerializer.Serialize(new
			{
				user_agent = text,
				aid = "1180",
				device_type = "Pixel 6 Pro",
				device_id = sessionParams.DeviceId,
				channel = "googleplay",
				device_platform = "android",
				netType = "wifi",
				version_code = "330602",
				version_name = "33.6.2",
				app_name = "lite",
				cash_amount = amount,
				currency = "JPY",
				did = sessionParams.DeviceId
			})
		};
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("User-Agent", text);
		dictionary.Add("Accept", "application/json, text/plain, */*");
		dictionary.Add("Content-Type", "application/json");
		dictionary.Add("sec-ch-ua-platform", "\"Android\"");
		dictionary.Add("pipo-fp-token", giftInfo.FpToken);
		dictionary.Add("sec-ch-ua", "\"Android WebView\";v=\"135\", \"Not-A.Brand\";v=\"8\", \"Chromium\";v=\"135\"");
		dictionary.Add("sec-ch-ua-mobile", "?1");
		dictionary.Add("origin", "https://cashier-sg.pipopay.com");
		dictionary.Add("x-requested-with", "com.ss.android.ugc.tiktok.lite");
		dictionary.Add("sec-fetch-site", "same-origin");
		dictionary.Add("sec-fetch-mode", "cors");
		dictionary.Add("sec-fetch-dest", "empty");
		dictionary.Add("referer", $"https://cashier-sg.pipopay.com/pipo_fe/virtual_goods/gift-card?__status_bar=true&aid=473824&brand=GIFTEESELECTPAY&country_code=JP&currency=pipo_withdraw_gc_points&device_id={sessionParams.DeviceId}&FpSceneTn={giftInfo.FpSceneTn}&FpToken={giftInfo.FpToken}&hide_nav_bar=1&is_optimized=1&language=ja&order_id={giftInfo.OrderId}&page_enter_from=gift_card_redeem&status_bar_height=24&use_forest=1&use_spark=1");
		dictionary.Add("accept-language", "ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7");
		dictionary.Add("priority", "u=1, i");
		Dictionary<string, string> headers = dictionary;
		string cookies = "fp_session_id=" + giftInfo.FpToken + "; fp_u_token=" + giftInfo.FpToken + "; starling-language=ja";
		for (int i = 0; i < 5; i++)
		{
			try
			{
				RequestsClient requestsClient = new RequestsClient("https://cashier-sg.pipopay.com", proxy, credentials);
				RestResponse restResponse = requestsClient.Post("/pipo_fe/virtual_goods/api/pipo-proxy/virtual_goods/v1/order/create", queryParams, headers, cookies, jsonBody);
				string content = restResponse.Content;
				Console.WriteLine(content);
				using JsonDocument jsonDocument = JsonDocument.Parse(content);
				if (jsonDocument.RootElement.TryGetProperty("data", out var value) && value.TryGetProperty("detail_id", out var value2))
				{
					return value2.GetString();
				}
				Console.WriteLine("❌ detail_id not found.");
				return null;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"❌ Attempt {i + 1} failed: {ex.Message}");
				Thread.Sleep(3000);
				if (i == 4)
				{
					Console.WriteLine("Đã hết số lần thử lại.");
					return null;
				}
			}
		}
		return null;
	}

	public static string Confirm(int amount, string uid, string order_detail_id, GiftCardInfo gift_info, SessionParams session_params, string proxy, string credentials = null)
	{
		Dictionary<string, string> queryParams = new Dictionary<string, string>
		{
			{ "__status_bar", "true" },
			{ "aid", "473824" },
			{ "brand", "GIFTEESELECTPAY" },
			{ "country_code", "JP" },
			{ "currency", "pipo_withdraw_gc_points" },
			{
				"device_id",
				session_params.DeviceId.ToString()
			},
			{ "fp_scene_tn", gift_info.FpSceneTn },
			{ "fp_token", gift_info.FpToken },
			{ "hide_nav_bar", "1" },
			{ "is_optimized", "1" },
			{ "language", "ja" },
			{ "order_id", gift_info.OrderId },
			{ "page_enter_from", "gift_card_redeem" },
			{ "status_bar_height", "24" },
			{ "use_forest", "1" },
			{ "use_spark", "1" }
		};
		string text = "Mozilla/5.0 (Linux; Android " + session_params.OsVersion + "; " + session_params.DeviceType + " Build/64.1.A.0.869; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/135.0.7049.38 Mobile Safari/537.36 trill_" + session_params.VersionCode + " JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/" + session_params.VersionName + " ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/473824 Spark/1.5.0.10-bugfix AppVersion/" + session_params.VersionName;
		var jsonBody = new
		{
			order_id = gift_info.OrderId,
			order_detail_id = order_detail_id,
			merchant_user_id = uid.ToString(),
			merchant_id = "11202304EJQwK1",
			amount = amount.ToString(),
			currency = "JPY",
			desc = "",
			event_tracking_extra = new
			{
				merchant_id = "11202304EJQwK1",
				country_code = "JP",
				fp_scene_tn = gift_info.FpSceneTn,
				device_id = session_params.DeviceId.ToString(),
				device_type = "Mobile",
				device_source = "Android",
				model = "Hosted-page"
			},
			risk_info = JsonSerializer.Serialize(new
			{
				user_agent = text,
				aid = "1180",
				device_type = "Pixel 6 Pro",
				device_id = session_params.DeviceId,
				channel = "googleplay",
				device_platform = "android",
				netType = "wifi",
				version_code = "330602",
				version_name = "33.6.2",
				app_name = "lite",
				cash_amount = amount,
				currency = "JPY",
				did = session_params.DeviceId
			})
		};
		string cookies = "fp_session_id=" + gift_info.FpToken + "; fp_u_token=" + gift_info.FpToken + "; starling-language=ja";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["User-Agent"] = text;
		dictionary["Accept"] = "application/json, text/plain, */*";
		dictionary["sec-ch-ua-platform"] = "\"Android\"";
		dictionary["pipo-fp-token"] = gift_info.FpToken;
		dictionary["sec-ch-ua"] = "\"Android WebView\";v=\"135\", \"Not-A.Brand\";v=\"8\", \"Chromium\";v=\"135\"";
		dictionary["sec-ch-ua-mobile"] = "?1";
		dictionary["origin"] = "https://cashier-sg.pipopay.com";
		dictionary["x-requested-with"] = "com.ss.android.ugc.tiktok.lite";
		dictionary["sec-fetch-site"] = "same-origin";
		dictionary["sec-fetch-mode"] = "cors";
		dictionary["sec-fetch-dest"] = "empty";
		dictionary["referer"] = $"https://cashier-sg.pipopay.com/pipo_fe/virtual_goods/gift-card/confirm?__status_bar=true&aid=473824&brand=GIFTEESELECTPAY&country_code=JP&currency=pipo_withdraw_gc_points&device_id={session_params.DeviceId}&FpSceneTn={gift_info.FpSceneTn}&FpToken={gift_info.FpToken}&hide_nav_bar=1&is_optimized=1&language=ja&order_id={gift_info.OrderId}&page_enter_from=gift_card_redeem&status_bar_height=24&use_forest=1&use_spark=1";
		dictionary["accept-language"] = "ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7";
		dictionary["priority"] = "u=1, i";
		Dictionary<string, string> headers = dictionary;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				RequestsClient requestsClient = new RequestsClient("https://cashier-sg.pipopay.com", proxy, credentials);
				RestResponse restResponse = requestsClient.Post("/pipo_fe/virtual_goods/api/pipo-proxy/virtual_goods/v1/order/confirm", queryParams, headers, cookies, jsonBody);
				string content = restResponse.Content;
				Console.WriteLine(content);
				JsonDocument jsonDocument = JsonDocument.Parse(content);
				if (jsonDocument.RootElement.TryGetProperty("data", out var value) && value.TryGetProperty("status", out var value2))
				{
					return value2.GetString();
				}
				return null;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Thử lần {i + 1} thất bại: {ex.Message}");
				Thread.Sleep(3000);
				if (i == 4)
				{
					Console.WriteLine("Đã hết số lần thử lại.");
					return null;
				}
			}
		}
		return null;
	}

	public static (string status, string certificateUrl) QueryOrder(string uid, GiftCardInfo gift_card_info, SessionParams session_params, string proxy, string credentials = null)
	{
		Dictionary<string, string> queryParams = new Dictionary<string, string>
		{
			{ "__status_bar", "true" },
			{ "aid", "473824" },
			{ "brand", "GIFTEESELECTPAY" },
			{ "country_code", "JP" },
			{ "currency", "pipo_withdraw_gc_points" },
			{
				"device_id",
				session_params.DeviceId.ToString()
			},
			{ "fp_scene_tn", gift_card_info.FpSceneTn },
			{ "fp_token", gift_card_info.FpToken },
			{ "hide_nav_bar", "1" },
			{ "is_optimized", "1" },
			{ "language", "ja" },
			{ "order_id", gift_card_info.OrderId },
			{ "page_enter_from", "gift_card_redeem" },
			{ "status_bar_height", "24" },
			{ "use_forest", "1" },
			{ "use_spark", "1" }
		};
		var jsonBody = new
		{
			order_id = gift_card_info.OrderId,
			merchant_user_id = uid.ToString(),
			merchant_id = "11202304EJQwK1",
			need_detail = true
		};
		string value = "Mozilla/5.0 (Linux; Android " + session_params.OsVersion + "; " + session_params.DeviceType + " Build/64.1.A.0.869; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/135.0.7049.38 Mobile Safari/537.36 trill_" + session_params.VersionCode + " JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/" + session_params.VersionName + " ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/473824 Spark/1.5.0.10-bugfix AppVersion/" + session_params.VersionName;
		string cookies = "fp_session_id=" + gift_card_info.FpToken + "; fp_u_token=" + gift_card_info.FpToken + "; starling-language=ja";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["User-Agent"] = value;
		dictionary["Accept"] = "application/json, text/plain, */*";
		dictionary["sec-ch-ua-platform"] = "\"Android\"";
		dictionary["pipo-fp-token"] = gift_card_info.FpToken;
		dictionary["sec-ch-ua"] = "\"Android WebView\";v=\"135\", \"Not-A.Brand\";v=\"8\", \"Chromium\";v=\"135\"";
		dictionary["sec-ch-ua-mobile"] = "?1";
		dictionary["origin"] = "https://cashier-sg.pipopay.com";
		dictionary["x-requested-with"] = "com.ss.android.ugc.tiktok.lite";
		dictionary["sec-fetch-site"] = "same-origin";
		dictionary["sec-fetch-mode"] = "cors";
		dictionary["sec-fetch-dest"] = "empty";
		dictionary["referer"] = $"https://cashier-sg.pipopay.com/pipo_fe/virtual_goods/gift-card/result?__status_bar=true&aid=473824&brand=GIFTEESELECTPAY&country_code=JP&currency=pipo_withdraw_gc_points&device_id={session_params.DeviceId}&FpSceneTn={gift_card_info.FpSceneTn}&FpToken={gift_card_info.FpToken}&hide_nav_bar=1&is_optimized=1&language=ja&order_id={gift_card_info.OrderId}&page_enter_from=gift_card_redeem&status_bar_height=24&use_forest=1&use_spark=1";
		dictionary["accept-language"] = "ja-JP,ja;q=0.9,en-US;q=0.8,en;q=0.7";
		dictionary["priority"] = "u=1, i";
		Dictionary<string, string> headers = dictionary;
		for (int i = 0; i < 5; i++)
		{
			try
			{
				RequestsClient requestsClient = new RequestsClient("https://cashier-sg.pipopay.com", proxy, credentials);
				RestResponse restResponse = requestsClient.Post("/pipo_fe/virtual_goods/api/pipo-proxy/virtual_goods/v1/order/query", queryParams, headers, cookies, jsonBody);
				string content = restResponse.Content;
				Console.WriteLine(content);
				JsonDocument jsonDocument = JsonDocument.Parse(content);
				if (jsonDocument.RootElement.TryGetProperty("data", out var value2) && value2.TryGetProperty("status", out var value3))
				{
					string text = value3.GetString();
					if (text == "SUCCESS" && value2.TryGetProperty("channel_extra", out var value4))
					{
						string text2 = value4.GetString();
						if (!string.IsNullOrEmpty(text2))
						{
							try
							{
								JsonDocument jsonDocument2 = JsonDocument.Parse(text2);
								if (jsonDocument2.RootElement.TryGetProperty("certificate_urls", out var value5) && value5.ValueKind == JsonValueKind.Array && value5.GetArrayLength() > 0)
								{
									string item = value5[0].GetString();
									return (status: text, certificateUrl: item);
								}
							}
							catch
							{
							}
						}
					}
					return (status: text, certificateUrl: null);
				}
				return (status: null, certificateUrl: null);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Thử lần {i + 1} thất bại: {ex.Message}");
				Thread.Sleep(3000);
				if (i == 4)
				{
					Console.WriteLine("Đã hết số lần thử lại.");
					return (status: null, certificateUrl: null);
				}
			}
		}
		return (status: null, certificateUrl: null);
	}

	public static (string linkGift, int balance) AutoWithdraw(long deviceId, string userId, string email, string cookies, string proxy, string credentials, string cache, string cashierUrl)
	{
		SessionParams sessionParams = SessionParams.Create(473824, deviceId, 7494340616777221904L);
		SessionHeaders sessionHeader = SessionHeaders.Create(473824, cookies);
		Console.WriteLine("GetWalletCashAmount");
		int walletCashAmount = GetWalletCashAmount(sessionHeader, sessionParams, proxy, credentials);
		Console.WriteLine(walletCashAmount);
		if (walletCashAmount < 50)
		{
			return (linkGift: "", balance: walletCashAmount);
		}
		GiftCardInfo giftCardInfo = new GiftCardInfo
		{
			FpSceneTn = ExtractQueryValue(cashierUrl, "fp_scene_tn"),
			FpToken = ExtractQueryValue(cashierUrl, "fp_token"),
			OrderId = ExtractQueryValue(cashierUrl, "order_id"),
			RawUrl = cashierUrl
		};
		Console.WriteLine("GetLinkedEmailId");
		string linkedEmailId = GetLinkedEmailId(walletCashAmount.ToString(), userId, email, giftCardInfo, sessionParams, proxy, credentials, cache);
		Console.WriteLine("CreateOrder");
		string order_detail_id = CreateOrder(walletCashAmount, userId, linkedEmailId, giftCardInfo, sessionParams, proxy, credentials);
		Console.WriteLine("Confirm");
		Confirm(walletCashAmount, userId, order_detail_id, giftCardInfo, sessionParams, proxy, credentials);
		Console.WriteLine("QueryOrder");
		(string status, string certificateUrl) tuple = QueryOrder(userId, giftCardInfo, sessionParams, proxy, credentials);
		string text = tuple.status;
		string item = tuple.certificateUrl;
		int num = 0;
		int num2 = 5;
		while (text != "SUCCESS")
		{
			if (text == "PROCESSING")
			{
				num2 = 10;
			}
			if (text == "FAILED")
			{
				return (linkGift: "", balance: walletCashAmount);
			}
			num++;
			if (num >= num2)
			{
				Console.WriteLine(userId + " withdraw fail");
				throw new Exception("Retry count exceeded");
			}
			Thread.Sleep(5000);
			(text, item) = QueryOrder(userId, giftCardInfo, sessionParams, proxy, credentials);
		}
		return (linkGift: item, balance: walletCashAmount);
	}

	public static (string linkGift, int balance) ProcessWithdraw(string room, string cookie, string userId, string cache, string cashierUrl)
	{
		try
		{
			long deviceId = long.Parse(GenerateDeviceId());
			string email = GenerateEmail();
			string proxy = "";
			string credentials = "";
			SessionParams sessionParams = SessionParams.Create(473824, deviceId, 7494340616777221904L);
			try
			{
				var (text, item) = AutoWithdraw(deviceId, userId, email, cookie, proxy, credentials, cache, cashierUrl);
				if (!string.IsNullOrEmpty(text))
				{
					using (WebClient webClient = new WebClient())
					{
						string text2 = webClient.DownloadString("https://music9.online/upnotes.php?user=" + item + "&team=" + room.ToLower() + "&data=" + text.Trim());
						if (text2.IndexOf("OK") >= 0)
						{
							return (linkGift: "Sent to server successfully!", balance: item);
						}
						return (linkGift: text, balance: item);
					}
				}
				return (linkGift: "", balance: item);
			}
			catch
			{
			}
		}
		catch
		{
		}
		return (linkGift: "", balance: 0);
	}
}
