using System;

namespace SunEyeVision.GateWay.Util.Exeptions;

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
