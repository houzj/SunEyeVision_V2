using System;

namespace GateWay.Util.Exeptions;

public class PlatformException : HikException
{
	public PlatformException()
	{
	}

	public PlatformException(string message)
		: base(message)
	{
	}

	public PlatformException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
