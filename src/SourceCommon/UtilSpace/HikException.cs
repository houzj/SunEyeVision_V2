using System;

namespace SunEyeVision.SourceCommon.UtilSpace.Exeptions;

public class HikException : Exception
{
	public HikException()
	{
	}

	public HikException(string message)
		: base(message)
	{
	}

	public HikException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
