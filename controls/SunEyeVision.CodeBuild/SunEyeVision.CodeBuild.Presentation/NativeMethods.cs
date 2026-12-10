using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace SunEyeVision.CodeBuild.Presentation;

internal static class NativeMethods
{
	private struct FILETIME(long fileTime)
	{
		internal uint ftTimeLow = (uint)fileTime;

		internal uint ftTimeHigh = (uint)(fileTime >> 32);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private unsafe static extern bool SetFileTime(SafeFileHandle hFile, FILETIME* creationTime, FILETIME* lastAccessTime, FILETIME* lastWriteTime);

	public unsafe static void SetFileCreationTime(SafeFileHandle hFile, DateTime creationTime)
	{
		FILETIME fILETIME = new FILETIME(creationTime.ToFileTimeUtc());
		if (!SetFileTime(hFile, &fILETIME, null, null))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
	}
}
