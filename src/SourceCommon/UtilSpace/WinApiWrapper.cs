using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.UtilSpace.CommDataType;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class WinApiWrapper
{
	public const int INVALID_HANDLE_VALUE = -1;

	private const uint OPEN_EXISTING = 3u;

	private const uint GENERIC_READ = 2147483648u;

	private const uint GENERIC_WRITE = 1073741824u;

	private const uint FILE_FLAG_OVERLAPPED = 1073741824u;

	private const uint CreateAccess = 3221225472u;

	private const string DLL_NAME = "kernel32.dll";

	public static bool FullFramework => Environment.OSVersion.Platform != PlatformID.WinCE;

	[DllImport("user32.dll")]
	public static extern bool ExitWindowsEx(ExitWindows uFlags, ShutdownReason dwReason);

	static WinApiWrapper()
	{
	}

	public static bool WriteFile(IntPtr hPort, byte[] buffer, IntPtr lpOverlapped)
	{
		int cbWritten = 0;
		int num = 0;
		byte[] array = buffer;
		while (true)
		{
			if (!WriteFile(hPort, array, array.Length, ref cbWritten, lpOverlapped))
			{
				return false;
			}
			num += cbWritten;
			if (num >= buffer.Length)
			{
				break;
			}
			array = new byte[buffer.Length - num];
			Buffer.BlockCopy(array, 0, buffer, num, array.Length);
		}
		return true;
	}

	public static bool WriteFile(IntPtr hPort, byte[] buffer)
	{
		return WriteFile(hPort, buffer, IntPtr.Zero);
	}

	public static IntPtr LocalFree(IntPtr hMem)
	{
		return WinLocalFree(hMem);
	}

	public static IntPtr LocalAlloc(int uFlags, int uBytes)
	{
		return WinLocalAlloc(uFlags, uBytes);
	}

	public static int WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds)
	{
		return WinWaitForSingleObject(hHandle, dwMilliseconds);
	}

	public static IntPtr CreateEvent(bool bManualReset, bool bInitialState, string lpName)
	{
		return WinCreateEvent(IntPtr.Zero, Convert.ToInt32(bManualReset), Convert.ToInt32(bInitialState), lpName);
	}

	public static bool SetEvent(IntPtr hEvent)
	{
		return Convert.ToBoolean(WinSetEvent(hEvent));
	}

	public static bool ResetEvent(IntPtr hEvent)
	{
		return Convert.ToBoolean(WinResetEvent(hEvent));
	}

	public static bool PulseEvent(IntPtr hEvent)
	{
		return Convert.ToBoolean(WinPulseEvent(hEvent));
	}

	public static IntPtr CreateFile(string FileName)
	{
		return WinCreateFileW(FileName, 3221225472u, 0u, IntPtr.Zero, 3u, 1073741824u, IntPtr.Zero);
	}

	public static bool WaitCommEvent(IntPtr hPort, ref CommEventFlags flags)
	{
		return Convert.ToBoolean(WinWaitCommEvent(hPort, ref flags, IntPtr.Zero));
	}

	public static bool ClearCommError(IntPtr hPort, ref CommErrorFlags flags, CommStat stat)
	{
		return Convert.ToBoolean(WinClearCommError(hPort, ref flags, stat));
	}

	public static bool GetCommModemStatus(IntPtr hPort, ref uint lpModemStat)
	{
		return Convert.ToBoolean(WinGetCommModemStatus(hPort, ref lpModemStat));
	}

	public static bool SetCommMask(IntPtr hPort, CommEventFlags dwEvtMask)
	{
		return Convert.ToBoolean(WinSetCommMask(hPort, dwEvtMask));
	}

	public static bool ReadFile(IntPtr hPort, byte[] buffer, int cbToRead, ref int cbRead, IntPtr lpOverlapped)
	{
		return Convert.ToBoolean(WinReadFile(hPort, buffer, cbToRead, ref cbRead, lpOverlapped));
	}

	public static bool WriteFile(IntPtr hPort, byte[] buffer, int cbToWrite, ref int cbWritten, IntPtr lpOverlapped)
	{
		return Convert.ToBoolean(WinWriteFile(hPort, buffer, cbToWrite, ref cbWritten, lpOverlapped));
	}

	public static bool DeviceIoControl(IntPtr hPort, int dwIoControlCode, byte[] lpInBuffer, int nInBufferSize, byte[] lpOutBuffer, int nOutBufferSize, ref int lpBytesReturned, IntPtr lpOverlapped)
	{
		return Convert.ToBoolean(WinDeviceIoControl(hPort, dwIoControlCode, lpInBuffer, nInBufferSize, lpOutBuffer, nOutBufferSize, ref lpBytesReturned, lpOverlapped));
	}

	public static bool CloseHandle(IntPtr hPort)
	{
		return Convert.ToBoolean(WinCloseHandle(hPort));
	}

	public static bool SetupComm(IntPtr hPort, int dwInQueue, int dwOutQueue)
	{
		return Convert.ToBoolean(WinSetupComm(hPort, dwInQueue, dwOutQueue));
	}

	public static bool SetCommState(IntPtr hPort, DCB dcb)
	{
		return Convert.ToBoolean(WinSetCommState(hPort, dcb));
	}

	public static bool GetCommState(IntPtr hPort, DCB dcb)
	{
		return Convert.ToBoolean(WinGetCommState(hPort, dcb));
	}

	public static bool SetCommTimeouts(IntPtr hPort, CommTimeouts timeouts)
	{
		return Convert.ToBoolean(WinSetCommTimeouts(hPort, timeouts));
	}

	public static bool EscapeCommFunction(IntPtr hPort, CommEscapes escape)
	{
		return Convert.ToBoolean(WinEscapeCommFunction(hPort, (uint)escape));
	}

	[DllImport("kernel32.dll", EntryPoint = "LocalAlloc", SetLastError = true)]
	private static extern IntPtr WinLocalAlloc(int uFlags, int uBytes);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree", SetLastError = true)]
	private static extern IntPtr WinLocalFree(IntPtr hMem);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", SetLastError = true)]
	private static extern int WinWaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

	[DllImport("kernel32.dll", EntryPoint = "SetEvent", SetLastError = true)]
	private static extern int WinSetEvent(IntPtr hEvent);

	[DllImport("kernel32.dll", EntryPoint = "ResetEvent", SetLastError = true)]
	private static extern int WinResetEvent(IntPtr hEvent);

	[DllImport("kernel32.dll", EntryPoint = "PulseEvent", SetLastError = true)]
	private static extern int WinPulseEvent(IntPtr hEvent);

	[DllImport("kernel32.dll", EntryPoint = "CreateEvent", SetLastError = true)]
	private static extern IntPtr WinCreateEvent(IntPtr lpEventAttributes, int bManualReset, int bInitialState, string lpName);

	[DllImport("kernel32.dll", EntryPoint = "EscapeCommFunction", SetLastError = true)]
	private static extern int WinEscapeCommFunction(IntPtr hFile, uint dwFunc);

	[DllImport("kernel32.dll", EntryPoint = "SetCommTimeouts", SetLastError = true)]
	private static extern int WinSetCommTimeouts(IntPtr hFile, CommTimeouts timeouts);

	[DllImport("kernel32.dll", EntryPoint = "GetCommState", SetLastError = true)]
	private static extern int WinGetCommState(IntPtr hFile, DCB dcb);

	[DllImport("kernel32.dll", EntryPoint = "SetCommState", SetLastError = true)]
	private static extern int WinSetCommState(IntPtr hFile, DCB dcb);

	[DllImport("kernel32.dll", EntryPoint = "SetupComm", SetLastError = true)]
	private static extern int WinSetupComm(IntPtr hFile, int dwInQueue, int dwOutQueue);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	private static extern int WinCloseHandle(IntPtr hObject);

	[DllImport("kernel32.dll", EntryPoint = "WriteFile", SetLastError = true)]
	private static extern int WinWriteFile(IntPtr hFile, byte[] lpBuffer, int nNumberOfBytesToRead, ref int lpNumberOfBytesRead, IntPtr lpOverlapped);

	[DllImport("kernel32.dll", EntryPoint = "ReadFile", SetLastError = true)]
	private static extern int WinReadFile(IntPtr hFile, byte[] lpBuffer, int nNumberOfBytesToRead, ref int lpNumberOfBytesRead, IntPtr lpOverlapped);

	[DllImport("kernel32.dll", EntryPoint = "SetCommMask", SetLastError = true)]
	private static extern int WinSetCommMask(IntPtr handle, CommEventFlags dwEvtMask);

	[DllImport("kernel32.dll", EntryPoint = "GetCommModemStatus", SetLastError = true)]
	private static extern int WinGetCommModemStatus(IntPtr hFile, ref uint lpModemStat);

	[DllImport("kernel32.dll", EntryPoint = "ClearCommError", SetLastError = true)]
	private static extern int WinClearCommError(IntPtr hFile, ref CommErrorFlags lpErrors, CommStat lpStat);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateFileW", SetLastError = true)]
	private static extern IntPtr WinCreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

	[DllImport("kernel32.dll", EntryPoint = "WaitCommEvent", SetLastError = true)]
	private static extern int WinWaitCommEvent(IntPtr hFile, ref CommEventFlags lpEvtMask, IntPtr lpOverlapped);

	[DllImport("kernel32.dll", EntryPoint = "DeviceIoControl", SetLastError = true)]
	private static extern int WinDeviceIoControl(IntPtr hFile, int dwIoControlCode, byte[] lpInBuffer, int nInBufferSize, byte[] lpOutBuffer, int nOutBufferSize, ref int lpBytesReturned, IntPtr lpOverlapped);

	[DllImport("gdi32.dll")]
	public static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);
}
