using System;

namespace SunEyeVision.SourceCommon.UtilSpace.Exeptions;

public class ApplicationException : HikException
{
	public ApplicationException()
	{
	}

	public ApplicationException(string message)
		: base(message)
	{
	}

	public ApplicationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
