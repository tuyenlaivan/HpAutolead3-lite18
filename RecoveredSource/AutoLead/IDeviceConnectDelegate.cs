namespace AutoLead;

public interface IDeviceConnectDelegate
{
	void onConnectFailed(string msg);

	void onConnectSuccess();

	void onReceivedCommand(string command);

	void onSendCommand(string command);
}
