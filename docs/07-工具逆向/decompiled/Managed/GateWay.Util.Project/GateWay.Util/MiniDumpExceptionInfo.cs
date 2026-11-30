using System;

namespace GateWay.Util;

public struct MiniDumpExceptionInfo
{
	public int ThreadId;

	public IntPtr ExceptionPointers;

	public bool ClientPointers;
}
