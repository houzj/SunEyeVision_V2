using System;

namespace SunEyeVision.GateWay.Util.CommDataType;

public struct OVERLAPPED
{
	public UIntPtr Internal;

	public UIntPtr InternalHigh;

	public uint Offset;

	public uint OffsetHigh;

	public IntPtr hEvent;
}
