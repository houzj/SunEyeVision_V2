using System;

namespace Hik.Util;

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
