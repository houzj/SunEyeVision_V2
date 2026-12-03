using System.Runtime.InteropServices;

namespace SunEyeVision.GateWay.Util;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct TOKEN_PRIVILEGES
{
	public int PrivilegeCount;

	public LUID_AND_ATTRIBUTES Privileges;
}
