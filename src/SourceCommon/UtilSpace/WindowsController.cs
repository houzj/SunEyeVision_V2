using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class WindowsController
{
	private delegate Image CaptureScreenHandler(Control ctr);

	private const int TOKEN_ADJUST_PRIVILEGES = 32;

	private const int TOKEN_QUERY = 8;

	private const int SE_PRIVILEGE_ENABLED = 2;

	private const int FORMAT_MESSAGE_FROM_SYSTEM = 4096;

	private const int EWX_FORCE = 4;

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibraryA")]
	private static extern IntPtr LoadLibrary(string lpLibFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern int FreeLibrary(IntPtr hLibModule);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetPrivateProfileStringA")]
	private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

	[DllImport("powrprof.dll", CharSet = CharSet.Ansi)]
	private static extern int SetSuspendState(int Hibernate, int ForceCritical, int DisableWakeEvent);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi)]
	private static extern int OpenProcessToken(IntPtr ProcessHandle, int DesiredAccess, ref IntPtr TokenHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, EntryPoint = "LookupPrivilegeValueA")]
	private static extern int LookupPrivilegeValue(string lpSystemName, string lpName, ref LUID lpLuid);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi)]
	private static extern int AdjustTokenPrivileges(IntPtr TokenHandle, int DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, int BufferLength, ref TOKEN_PRIVILEGES PreviousState, ref int ReturnLength);

	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern int ExitWindowsEx(int uFlags, int dwReserved);

	[DllImport("user32.dll", CharSet = CharSet.Ansi, EntryPoint = "FormatMessageA")]
	private static extern int FormatMessage(int dwFlags, IntPtr lpSource, int dwMessageId, int dwLanguageId, StringBuilder lpBuffer, int nSize, int Arguments);

	public static string GetPrivateProfileString(string section, string key, string filePath)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		int privateProfileString = GetPrivateProfileString(section, key, "", stringBuilder, 255, filePath);
		return stringBuilder.ToString();
	}

	public static void ExitWindows(RestartOptions how, bool force)
	{
		switch (how)
		{
		case RestartOptions.Suspend:
			SuspendSystem(hibernate: false, force);
			break;
		case RestartOptions.Hibernate:
			SuspendSystem(hibernate: true, force);
			break;
		default:
			ExitWindows((int)how, force);
			break;
		}
	}

	protected static void ExitWindows(int how, bool force)
	{
		EnableToken("SeShutdownPrivilege");
		if (force)
		{
			how |= 4;
		}
		if (ExitWindowsEx(how, 0) == 0)
		{
			throw new PrivilegeException(FormatError(Marshal.GetLastWin32Error()));
		}
	}

	protected static void EnableToken(string privilege)
	{
		if (CheckEntryPoint("advapi32.dll", "AdjustTokenPrivileges"))
		{
			IntPtr TokenHandle = IntPtr.Zero;
			LUID lpLuid = default;
			TOKEN_PRIVILEGES PreviousState = default;
			if (OpenProcessToken(Process.GetCurrentProcess().Handle, 40, ref TokenHandle) == 0)
			{
				throw new PrivilegeException(FormatError(Marshal.GetLastWin32Error()));
			}
			if (LookupPrivilegeValue("", privilege, ref lpLuid) == 0)
			{
				throw new PrivilegeException(FormatError(Marshal.GetLastWin32Error()));
			}
			TOKEN_PRIVILEGES NewState = default;
			NewState.PrivilegeCount = 1;
			NewState.Privileges.Attributes = 2;
			NewState.Privileges.pLuid = lpLuid;
			int ReturnLength = 4;
			if (AdjustTokenPrivileges(TokenHandle, 0, ref NewState, 4 + 12 * NewState.PrivilegeCount, ref PreviousState, ref ReturnLength) == 0)
			{
				throw new PrivilegeException(FormatError(Marshal.GetLastWin32Error()));
			}
		}
	}

	protected static void SuspendSystem(bool hibernate, bool force)
	{
		if (!CheckEntryPoint("powrprof.dll", "SetSuspendState"))
		{
			throw new PlatformNotSupportedException("The   SetSuspendState   method   is   not   supported   on   this   system!");
		}
		SetSuspendState(hibernate ? 1 : 0, force ? 1 : 0, 0);
	}

	protected static bool CheckEntryPoint(string library, string method)
	{
		IntPtr intPtr = LoadLibrary(library);
		if (!intPtr.Equals(IntPtr.Zero))
		{
			if (!GetProcAddress(intPtr, method).Equals(IntPtr.Zero))
			{
				FreeLibrary(intPtr);
				return true;
			}
			FreeLibrary(intPtr);
		}
		FreeLibrary(intPtr);
		return false;
	}

	protected static string FormatError(int number)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		FormatMessage(4096, IntPtr.Zero, number, 0, stringBuilder, stringBuilder.Capacity, 0);
		return stringBuilder.ToString();
	}

	[DllImport("gdi32.dll")]
	private static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

	public static Image PrintScreen(Control ctr)
	{
		if (ctr.InvokeRequired)
		{
			return (Image)ctr.Invoke(new CaptureScreenHandler(CaptureScreenProc), ctr);
		}
		return CaptureScreenProc(ctr);
	}

	public static Image CaptureScreenProc(Control ctr)
	{
		Rectangle rectangle = default;
		rectangle = Screen.GetWorkingArea(ctr);
		Graphics graphics = ctr.CreateGraphics();
		Image image = new Bitmap(rectangle.Width, rectangle.Height, graphics);
		Graphics graphics2 = Graphics.FromImage(image);
		IntPtr hdc = graphics.GetHdc();
		IntPtr hdc2 = graphics2.GetHdc();
		BitBlt(hdc2, 0, 0, rectangle.Width, rectangle.Height, hdc, 0, 0, 13369376);
		graphics.ReleaseHdc(hdc);
		graphics2.ReleaseHdc(hdc2);
		graphics.Dispose();
		graphics2.Dispose();
		return image;
	}
}
