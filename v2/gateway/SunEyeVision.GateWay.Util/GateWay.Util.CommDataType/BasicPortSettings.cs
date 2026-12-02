using System.Runtime.InteropServices;

namespace SunEyeVision.GateWay.Util.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class BasicPortSettings
{
	public BaudRates BaudRate = BaudRates.CBR_57600;

	public byte ByteSize = 8;

	public Parity Parity;

	public StopBits StopBits;
}
