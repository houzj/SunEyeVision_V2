using System;

namespace SunEyeVision.Util.Exeptions;

public class SevException : Exception
{
	public SevException()
	{
	}

	public SevException(string message)
		: base(message)
	{
	}

	public SevException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
