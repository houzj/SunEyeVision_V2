using System.Runtime.InteropServices;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

public struct GlobalTriggerData
{
	public GLOBAL_COMMAND_TYPE eCommandType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1352)]
	public byte[] uTriggerParam;
}
