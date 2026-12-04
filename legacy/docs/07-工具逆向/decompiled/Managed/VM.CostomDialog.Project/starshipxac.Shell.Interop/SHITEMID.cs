using System.Runtime.InteropServices;

namespace starshipxac.Shell.Interop;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct SHITEMID
{
	public ushort cb;

	public byte[] abID;
}
