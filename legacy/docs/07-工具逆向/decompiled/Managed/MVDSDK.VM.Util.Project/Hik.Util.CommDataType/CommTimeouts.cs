using System.Runtime.InteropServices;

namespace Hik.Util.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class CommTimeouts
{
	public uint ReadIntervalTimeout;

	public uint ReadTotalTimeoutMultiplier;

	public uint ReadTotalTimeoutConstant;

	public uint WriteTotalTimeoutMultiplier;

	public uint WriteTotalTimeoutConstant;
}
