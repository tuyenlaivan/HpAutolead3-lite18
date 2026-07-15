namespace AutoLead;

public class DataCSV
{
	public string name { get; set; }

	public string value { get; set; }

	public override string ToString()
	{
		return name.ToString();
	}
}
