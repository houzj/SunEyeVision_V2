using System;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

public struct OVERLAPPED
{
	public UIntPtr Internal;

	public UIntPtr InternalHigh;

	public uint Offset;

	public uint OffsetHigh;

	public IntPtr hEvent;
}
