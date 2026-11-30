using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class BasicPortSettings
{
	public BaudRates BaudRate = BaudRates.CBR_57600;

	public byte ByteSize = 8;

	public Parity Parity = Parity.None;

	public StopBits StopBits = StopBits.one;
}
