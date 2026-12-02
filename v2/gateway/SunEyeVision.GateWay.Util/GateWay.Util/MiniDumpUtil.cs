using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace SunEyeVision.GateWay.Util;

public class MiniDumpUtil
{
	[DllImport("kernel32.dll")]
	private static extern int GetCurrentThreadId();

	[DllImport("DbgHelp.dll")]
	private static extern bool MiniDumpWriteDump(IntPtr hProcess, int processId, IntPtr fileHandle, MiniDumpType dumpType, ref MiniDumpExceptionInfo excepInfo, IntPtr userInfo, IntPtr extInfo);

	[DllImport("DbgHelp.dll")]
	private static extern bool MiniDumpWriteDump(IntPtr hProcess, int processId, IntPtr fileHandle, MiniDumpType dumpType, IntPtr excepParam, IntPtr userInfo, IntPtr extInfo);

	public static bool TryWriteMiniDump(MiniDumpType dmpType)
	{
		return TryWriteMiniDump($"{DateTime.Now:yyyyMMddHHmmss}.dmp", dmpType);
	}

	public static bool TryWriteMiniDump(string dmpFileName, MiniDumpType dmpType)
	{
		using FileStream fileStream = new FileStream(dmpFileName, FileMode.OpenOrCreate);
		Process currentProcess = Process.GetCurrentProcess();
		MiniDumpExceptionInfo excepInfo = new MiniDumpExceptionInfo
		{
			ThreadId = GetCurrentThreadId(),
			ExceptionPointers = Marshal.GetExceptionPointers(),
			ClientPointers = true
		};
		return fileStream.SafeFileHandle != null && ((excepInfo.ExceptionPointers == IntPtr.Zero) ? MiniDumpWriteDump(currentProcess.Handle, currentProcess.Id, fileStream.SafeFileHandle.DangerousGetHandle(), dmpType, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) : MiniDumpWriteDump(currentProcess.Handle, currentProcess.Id, fileStream.SafeFileHandle.DangerousGetHandle(), dmpType, ref excepInfo, IntPtr.Zero, IntPtr.Zero));
	}
}
