using System;

namespace VM.Framework.Container.Exceptions;

internal class InvalidRegistrationException : Exception
{
	public InvalidRegistrationException()
	{
	}

	public InvalidRegistrationException(string message, Exception exception)
		: base(message, exception)
	{
	}
}
