using System;

namespace SunEyeVision.Framework.Container.Exceptions;

[Serializable]
public class IllegalInjectionMethodException : Exception
{
	public IllegalInjectionMethodException()
	{
	}

	public IllegalInjectionMethodException(string message)
		: base(message)
	{
	}

	public IllegalInjectionMethodException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
