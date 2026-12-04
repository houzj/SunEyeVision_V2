using System.Runtime.InteropServices;

namespace GateWay.Util;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct TOKEN_PRIVILEGES
{
	public int PrivilegeCount;

	public LUID_AND_ATTRIBUTES Privileges;
}
