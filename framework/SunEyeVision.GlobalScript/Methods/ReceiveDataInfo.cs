namespace SunEyeVision.GlobalScript.Methods;

public class ReceiveDataInfo
{
	public CommunicateType CommunicateType { get; set; }

	public int DeviceID { get; set; }

	public int DeviceAddressID { get; set; }

	public byte[] DeviceData { get; set; }
}
