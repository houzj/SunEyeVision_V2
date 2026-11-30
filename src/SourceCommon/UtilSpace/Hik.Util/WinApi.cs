using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace;

internal static class WinApi
{
	[DllImport("user32 ")]
	public static extern int PeekMessage(out MSG lpMsg, int hwnd, int wMsgFilterMin, int wMsgFilterMax, int wRemoveMsg);

	[DllImport("user32 ")]
	public static extern int DispatchMessage(ref MSG lpMsg);

	[DllImport("user32 ")]
	public static extern int TranslateMessage(ref MSG lpMsg);

	[DllImport("user32")]
	public static extern int GetMessage(out MSG lpMsg, int hwnd, int wMsgFilterMin, int wMsgFilterMax);

	[DllImport("winmm", EntryPoint = "timeBeginPeriod", SetLastError = true)]
	public static extern uint TimeBeginPeriod(uint uPeriod);

	[DllImport("winmm", EntryPoint = "timeEndPeriod", SetLastError = true)]
	public static extern uint TimeEndPeriod(uint uPeriod);
}
