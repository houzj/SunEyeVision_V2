using System;

namespace SunEyeVision.Framework.Container.Exceptions;

internal class MakeGenericTypeFailedException : Exception
{
	public MakeGenericTypeFailedException(ArgumentException innerException)
		: base("MakeGenericType failed", innerException)
	{
	}
}
