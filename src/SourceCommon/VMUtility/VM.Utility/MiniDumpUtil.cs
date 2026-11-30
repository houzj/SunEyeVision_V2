using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VMUtility;

public class MiniDumpUtil
{
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct MiniDumpExceptionInformation
	{
		public uint ThreadId;

		public IntPtr ExceptioonPointers;

		[MarshalAs(UnmanagedType.Bool)]
		public bool ClientPointers;
	}

	[DllImport("dbghelp.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	private static extern bool MiniDumpWriteDump(IntPtr hProcess, uint processId, IntPtr hFile, uint dumpType, ref MiniDumpExceptionInformation expParam, IntPtr userStreamParam, IntPtr callbackParam);

	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern uint GetCurrentThreadId();

	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern uint GetCurrentProcessId();

	public static bool TryWriteMiniDump(MiniDumpType dmpType)
	{
		string fileName = $"{DateTime.Now:yyyyMMddHHmmss}.dmp";
		return TryWriteMiniDump(fileName, dmpType);
	}

	public static bool TryWriteMiniDump(string fileName, MiniDumpType dumpType)
	{
		using FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
		MiniDumpExceptionInformation expParam = default;
		expParam.ThreadId = GetCurrentThreadId();
		expParam.ClientPointers = false;
		expParam.ExceptioonPointers = Marshal.GetExceptionPointers();
		return MiniDumpWriteDump(GetCurrentProcess(), GetCurrentProcessId(), fileStream.SafeFileHandle.DangerousGetHandle(), (uint)dumpType, ref expParam, IntPtr.Zero, IntPtr.Zero);
	}
}
