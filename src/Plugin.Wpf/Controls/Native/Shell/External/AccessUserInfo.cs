using System.Runtime.InteropServices;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.User;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct AccessUserInfo
{
	public AccessUser curLoginUser;

	public bool adminEnable;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string adminCode;

	public bool techEnable;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string techCode;

	public bool operatorEnable;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string operatorCode;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
	public string IDInfo;
}
