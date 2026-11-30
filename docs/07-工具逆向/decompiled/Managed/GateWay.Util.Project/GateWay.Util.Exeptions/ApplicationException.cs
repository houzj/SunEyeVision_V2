using System;

namespace GateWay.Util.Exeptions;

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
