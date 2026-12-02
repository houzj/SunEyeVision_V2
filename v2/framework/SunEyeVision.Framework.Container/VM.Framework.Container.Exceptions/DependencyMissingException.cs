using System;
using System.Globalization;

namespace SunEyeVision.Framework.Container.Exceptions;

public class DependencyMissingException : Exception
{
	public DependencyMissingException()
	{
	}

	public DependencyMissingException(string message)
		: base(message)
	{
	}

	public DependencyMissingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public DependencyMissingException(object buildKey)
		: base(string.Format(CultureInfo.CurrentCulture, "Could not resolve dependency for build key {0}.", new object[1] { buildKey }))
	{
	}
}
