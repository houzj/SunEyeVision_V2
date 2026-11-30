using System.Runtime.InteropServices;

namespace starshipxac.Shell.Interop;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct ITEMIDLIST
{
	[MarshalAs(UnmanagedType.Struct)]
	public SHITEMID mkid;
}
