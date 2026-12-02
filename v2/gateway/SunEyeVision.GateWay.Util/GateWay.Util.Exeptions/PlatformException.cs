using System;

namespace SunEyeVision.GateWay.Util.Exeptions;

public class PlatformException : SevException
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
