using System;

namespace SunEyeVision.GateWay.Util;

public class PrivilegeException : Exception
{
	public PrivilegeException()
	{
	}

	public PrivilegeException(string message)
		: base(message)
	{
	}
}
