namespace AutoLead;

internal class Script
{
	public string script { get; set; }

	public string scriptname { get; set; }

	public int slot { get; set; }

	public Script()
	{
		scriptname = "";
		script = "";
		slot = 0;
	}
}
