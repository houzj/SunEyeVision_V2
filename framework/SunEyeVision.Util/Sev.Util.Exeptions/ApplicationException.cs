using System;

namespace SunEyeVision.Util.Exeptions;

public class ApplicationException : SevException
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
