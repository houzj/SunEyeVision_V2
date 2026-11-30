using System;

namespace SunEyeVision.SourceCommon.UtilSpace;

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
