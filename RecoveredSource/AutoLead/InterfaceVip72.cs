namespace AutoLead;

internal interface InterfaceVip72
{
	void clearip();

	void clearIpWithPort(int port);

	string clickip(int port);

	bool getip(string country);

	void killVipProcess();

	bool vip72login(string username, string password, int mainPort);

	void waitiotherVIP72();
}
