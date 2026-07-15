namespace AutoLead;

public class languagecode
{
	public string langcode { get; set; }

	public string langname { get; set; }

	public override string ToString()
	{
		return langname.ToString();
	}
}
