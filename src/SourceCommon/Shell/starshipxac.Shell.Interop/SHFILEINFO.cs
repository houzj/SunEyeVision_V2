using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct SHFILEINFO
{
	internal IntPtr hIcon;

	internal int iIcon;

	internal uint dwAttributes;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
	internal string szDisplayName;

	[MarshalAs(UnmanagedType.LPWStr)]
	internal string szTypeName;
}
