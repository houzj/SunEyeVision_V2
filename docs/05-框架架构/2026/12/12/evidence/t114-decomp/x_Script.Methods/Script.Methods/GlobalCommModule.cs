namespace Script.Methods;

public class GlobalCommModule : ModuleBase
{
	public CommDevice GetDevice(int deviceID)
	{
		CommDevice commDevice = new CommDevice();
		commDevice.DeviceID = deviceID;
		commDevice.ModuleID = ModuleID;
		commDevice.ParentNode = null;
		commDevice.objAlgorithm = objAlgorithm;
		return commDevice;
	}
}
