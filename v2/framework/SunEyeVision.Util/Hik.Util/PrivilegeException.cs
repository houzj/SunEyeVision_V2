using System;

namespace SunEyeVision.Util;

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
