using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

public static class ErrorCodes
{
	public const int ERROR_SUCCESS = 0;

	public const int ERROR_OUTOFMEMORY = 14;

	public const int ERROR_HANDLE_EOF = 38;

	public const int ERROR_INVALID_PARAMETER = 87;

	public const int ERROR_BUSY = 170;

	public const int ERROR_CANCELLED = 1223;

	public const int MaxErrorCode = 65535;

	private const uint FORMAT_MESSAGE_ALLOCATE_BUFFER = 256u;

	private const uint FORMAT_MESSAGE_IGNORE_INSERTS = 512u;

	private const uint FORMAT_MESSAGE_FROM_SYSTEM = 4096u;

	private const uint FORMAT_MESSAGE_ARGUMENT_ARRAY = 8192u;

	private const uint FORMAT_MESSAGE_FROM_HMODULE = 2048u;

	private const uint FORMAT_MESSAGE_FROM_STRING = 1024u;

	public static int LastError => Marshal.GetLastWin32Error();

	public static string FormatLastErrorMessage()
	{
		return FormatErrorMessage(LastError);
	}

	public static string FormatErrorMessage(int errorCode)
	{
		IntPtr lpBuffer = IntPtr.Zero;
		if (FormatMessage(4864u, IntPtr.Zero, (uint)errorCode, 0u, ref lpBuffer, 0u, IntPtr.Zero) == 0)
		{
			return string.Empty;
		}
		try
		{
			return Marshal.PtrToStringAnsi(lpBuffer);
		}
		finally
		{
			LocalFree(lpBuffer);
		}
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	internal static extern uint FormatMessage(uint dwFlags, IntPtr lpSource, uint dwMessageId, uint dwLanguageId, ref IntPtr lpBuffer, uint nSize, IntPtr pArguments);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern IntPtr LocalFree(IntPtr hMem);
}
