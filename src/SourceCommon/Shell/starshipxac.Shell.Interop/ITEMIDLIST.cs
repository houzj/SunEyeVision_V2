using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ITEMIDLIST
{
	[MarshalAs(UnmanagedType.Struct)]
	public SHITEMID mkid;
}
