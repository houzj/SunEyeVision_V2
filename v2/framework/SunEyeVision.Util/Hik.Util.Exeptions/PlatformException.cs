using System;

namespace SunEyeVision.Util.Exeptions;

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
