using System.Collections.Generic;

namespace AutoLead;

public class LuminatiPort
{
	public int port { get; set; }

	public string customer { get; set; }

	public string password { get; set; }

	public string zone { get; set; }

	public List<string> proxy { get; set; }

	public string proxy_port { get; set; }

	public int proxy_count { get; set; }

	public bool allow_proxy_auth { get; set; }

	public override string ToString()
	{
		return zone + ":" + port;
	}
}
