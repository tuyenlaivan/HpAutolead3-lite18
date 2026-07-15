using System;
using System.Collections.Generic;

namespace AutoLead;

public class SessionParams
{
	public long DeviceId { get; set; }

	public long InstallId { get; set; }

	public int Aid { get; set; }

	public long Rticket { get; set; }

	public long Ts { get; set; }

	public string OpenUdid { get; set; }

	public string Cdid { get; set; }

	public string VersionCode { get; set; } = "330602";

	public string VersionName { get; set; } = "33.6.2";

	public string AppName { get; set; } = "lite";

	public string DeviceType { get; set; } = "Pixel 6";

	public string DeviceBrand { get; set; } = "google";

	public string Language { get; set; } = "ja";

	public string OsVersion { get; set; } = "14";

	public string Resolution { get; set; } = "1080*1920";

	public string Dpi { get; set; } = "420";

	public string MccMnc { get; set; } = "44072";

	public string TimezoneName { get; set; } = "Asia/Tokyo";

	public string Locale { get; set; } = "ja-JP";

	public string Region { get; set; } = "JP";

	public string BuildNumber { get; set; } = "33.6.2";

	public string HostAbi { get; set; } = "arm64-v8a";

	public static SessionParams Create(int aid, long deviceId, long installId, double? currentTime = null)
	{
		double num = currentTime ?? ((double)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		long rticket = (long)(num * 1000.0);
		return new SessionParams
		{
			DeviceId = deviceId,
			InstallId = installId,
			Aid = aid,
			Rticket = rticket,
			Ts = (long)num,
			OpenUdid = ParamsUtils.GenerateOpenUdid(),
			Cdid = ParamsUtils.GenerateCdid()
		};
	}

	public Dictionary<string, string> ToParamsDict(Dictionary<string, string> extra = null)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["iid"] = InstallId.ToString(),
			["device_id"] = DeviceId.ToString(),
			["ac"] = "wifi",
			["channel"] = "googleplay",
			["aid"] = Aid.ToString(),
			["app_name"] = AppName,
			["version_code"] = VersionCode,
			["version_name"] = VersionName,
			["device_platform"] = "android",
			["os"] = "android",
			["ab_version"] = VersionName,
			["ssmix"] = "a",
			["device_type"] = DeviceType,
			["device_brand"] = DeviceBrand,
			["language"] = Language,
			["os_api"] = "29",
			["os_version"] = OsVersion,
			["openudid"] = OpenUdid,
			["manifest_version_code"] = VersionCode,
			["resolution"] = Resolution,
			["dpi"] = Dpi,
			["update_version_code"] = VersionCode,
			["_rticket"] = Rticket.ToString(),
			["is_pad"] = "0",
			["app_type"] = "normal",
			["sys_region"] = Region,
			["mcc_mnc"] = MccMnc,
			["timezone_name"] = TimezoneName,
			["app_language"] = Language,
			["carrier_region"] = Region,
			["ac2"] = "wifi5g",
			["uoo"] = "0",
			["op_region"] = Region,
			["timezone_offset"] = "32400",
			["build_number"] = BuildNumber,
			["host_abi"] = HostAbi,
			["locale"] = Locale,
			["region"] = Region,
			["ts"] = Ts.ToString(),
			["cdid"] = Cdid
		};
		if (extra != null)
		{
			foreach (KeyValuePair<string, string> item in extra)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}
}
