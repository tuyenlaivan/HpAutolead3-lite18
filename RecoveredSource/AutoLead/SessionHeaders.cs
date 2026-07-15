using System;
using System.Collections.Generic;

namespace AutoLead;

public class SessionHeaders
{
	public long ReqTicket { get; set; }

	public long Khronos { get; set; }

	public int Aid { get; set; }

	public string Cookies { get; set; }

	public string X_Tt_Token { get; set; } = "031ee83afd56a70ea1c66342f00ffb4d6102335e9583d53f2d17e1fb589f27545ba0af18fef5a09ed9530ca5f6ed2e5cdd57f8ccbe5b76818bfc54fbfa790b1a60925d4b05807b2fceebcb058390fd2fb8632292fe26fdb6f44f3d76f12a4c28f62ef--0a4e0a20476c80a4d105e60aa65f85f9092301c793fbafea3cf4d69da1d56abc8096d1b71220e7a117a8bec66b3a34f9ac6a718a46ba50afc32e8422ccc21ed78ca8ffa5ebd61801220674696b746f6b-3.0.0";

	public string X_Tt_Stub { get; set; } = "C3E18C575EC4C7D91F150691F65B518D";

	public string TraceId { get; set; } = "00-44ef14ee1068013d8ce65206110bffff-44ef14ee1068013d-01";

	public string MultiSids { get; set; } = "7484061988571022343%3A1ee83afd56a70ea1c66342f00ffb4d61";

	public string StoreRegion { get; set; } = "jp";

	public string SdkVersion { get; set; } = "2";

	public string PassportSdkVersion { get; set; } = "19";

	public static SessionHeaders Create(int aid, string cookies = null, double? currentTime = null)
	{
		double num = currentTime ?? ((double)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		long reqTicket = (long)(num * 1000.0);
		return new SessionHeaders
		{
			Aid = aid,
			Cookies = cookies,
			ReqTicket = reqTicket,
			Khronos = (long)num
		};
	}

	public Dictionary<string, string> HeadersDict(SessionParams ssParams, Dictionary<string, string> extra = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("User-Agent", $"(Linux; Android {ssParams.OsVersion}; {ssParams.DeviceType} Build/UD1A.231105.004) Mobile PIA/2.4.1  trill_{ssParams.VersionCode} JsSdk/1.0 NetType/WIFI Channel/googleplay AppName/trill app_version/{ssParams.VersionName} ByteLocale/ja-JP ByteFullLocale/ja-JP Region/JP AppId/{ssParams.Aid} Spark/1.5.0.10-bugfixPIANativeWorker");
		dictionary.Add("Content-Type", "application/json");
		dictionary.Add("x-tt-multi-sids", MultiSids);
		dictionary.Add("sdk-version", SdkVersion);
		dictionary.Add("x-bd-kmsv", "0");
		dictionary.Add("x-tt-dm-status", "login=1;ct=1;rt=1");
		dictionary.Add("x-tt-token", X_Tt_Token);
		dictionary.Add("x-ss-req-ticket", ReqTicket.ToString());
		dictionary.Add("multi_login", "1");
		dictionary.Add("passport-sdk-version", PassportSdkVersion);
		dictionary.Add("x-tt-store-region", StoreRegion);
		dictionary.Add("x-tt-store-region-src", "uid");
		dictionary.Add("rpc-persist-pyxis-policy-v-tnc", "1");
		dictionary.Add("x-ss-dp", Aid.ToString());
		dictionary.Add("x-tt-trace-id", TraceId);
		dictionary.Add("x-ss-stub", X_Tt_Stub);
		Dictionary<string, string> dictionary2 = dictionary;
		if (!string.IsNullOrEmpty(Cookies))
		{
			dictionary2["Cookie"] = Cookies;
		}
		if (extra != null)
		{
			foreach (KeyValuePair<string, string> item in extra)
			{
				dictionary2[item.Key] = item.Value;
			}
		}
		return dictionary2;
	}
}
