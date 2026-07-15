using System.Collections.Generic;

namespace AutoLead;

public class ScriptEntity
{
	public string scriptAppID { get; set; }

	public string scriptAppName { get; set; }

	public Dictionary<string, string> scriptDictionary { get; set; }

	public int scriptIndex { get; set; }

	public string scriptKey { get; set; }

	public ScriptEntity(string appID, string appName)
	{
		scriptIndex = 0;
		scriptAppName = appName;
		scriptAppID = appID;
		scriptKey = "Random";
		scriptDictionary = new Dictionary<string, string>();
	}

	public ScriptEntity()
	{
		scriptIndex = 0;
		scriptAppName = "";
		scriptAppID = "";
		scriptKey = "Random";
		scriptDictionary = new Dictionary<string, string>();
	}
}
