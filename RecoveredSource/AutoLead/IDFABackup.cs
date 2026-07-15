namespace AutoLead;

public class IDFABackup
{
	public string DeviceType { get; set; }

	public string DeviceName { get; set; }

	public string DeviceModel { get; set; }

	public DeviceScreen DeviceScreen { get; set; }

	public string BuildVersion { get; set; }

	public string BuildVersion2 { get; set; }

	public string OSVersion { get; set; }

	public string IDFA { get; set; }

	public string VendorID { get; set; }

	public string CountryName { get; set; }

	public string Webkit { get; set; }

	public string Safari { get; set; }

	public bool Used { get; set; }

	public IDFABackup()
	{
		DeviceType = "";
		DeviceName = "";
		DeviceModel = "";
		OSVersion = "";
		BuildVersion = "";
		IDFA = "";
		VendorID = "";
		CountryName = "";
		Webkit = "";
		Safari = "";
		Used = false;
	}
}
