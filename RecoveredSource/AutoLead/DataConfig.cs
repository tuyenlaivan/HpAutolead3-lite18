using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace AutoLead;

public class DataConfig
{
	public string team = "";

	public string sshServer = "";

	public string smartLinkServer = "";

	public static DataConfig Instance;

	private DataConfig()
	{
	}

	public static DataConfig getInstance()
	{
		if (Instance == null)
		{
			Instance = new DataConfig();
			Instance.loadConfig();
		}
		return Instance;
	}

	private void loadConfig()
	{
		ConfigData configData = null;
		try
		{
			configData = (ConfigData)JsonConvert.DeserializeObject(File.ReadAllText("Config.cfg"), typeof(ConfigData));
		}
		catch
		{
			MessageBox.Show("Config file not found or invalid!", "Load Config Error");
			return;
		}
		if (configData == null)
		{
			AutoClosingMessageBox.Show("Invalid config data", "Error", 5);
			return;
		}
		team = configData.team;
		sshServer = configData.sshServer;
		smartLinkServer = configData.smartLinkServer;
	}
}
