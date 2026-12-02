using System;

namespace SunEyeVision.Framework.Container.Exceptions;

internal class CircularDependencyException : Exception
{
	public CircularDependencyException(Type type, string name)
		: base($"Circular reference: Type: {type}, Name: {name}")
	{
	}
}
