using System;

namespace VM.Framework.Container.Exceptions;

internal class MakeGenericTypeFailedException : Exception
{
	public MakeGenericTypeFailedException(ArgumentException innerException)
		: base("MakeGenericType failed", innerException)
	{
	}
}
