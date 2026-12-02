using System;

namespace SunEyeVision.GateWay.Util;

public struct MiniDumpExceptionInfo
{
	public int ThreadId;

	public IntPtr ExceptionPointers;

	public bool ClientPointers;
}
