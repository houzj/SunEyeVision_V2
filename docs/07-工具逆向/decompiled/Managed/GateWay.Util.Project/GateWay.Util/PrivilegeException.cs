using System;

namespace GateWay.Util;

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
