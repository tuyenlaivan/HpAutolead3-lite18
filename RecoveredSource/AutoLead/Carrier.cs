namespace AutoLead;

public class Carrier
{
	public string CarrierName { get; set; }

	public string country { get; set; }

	public string ISOCountryCode { get; set; }

	public string mobileCarrierCode { get; set; }

	public string mobileCountryCode { get; set; }

	public override string ToString()
	{
		return CarrierName.ToString();
	}
}
