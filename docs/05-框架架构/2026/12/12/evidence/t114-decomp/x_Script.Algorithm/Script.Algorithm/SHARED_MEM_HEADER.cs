using System.Runtime.InteropServices;

namespace Script.Algorithm;

public struct SHARED_MEM_HEADER
{
	public ulong nSize;

	public byte nLightCopy;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public byte[] byReserve1;

	public ushort nHeaderLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public byte[] szSharedMemName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
	public byte[] byReserve2;
}
