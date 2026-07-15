using System.Collections.Generic;

namespace AutoLead;

public class ResponseMicro
{
	public string error { get; set; }

	public string code { get; set; }

	public List<string> data { get; set; }

	public List<string> advanced_geo { get; set; }
}
