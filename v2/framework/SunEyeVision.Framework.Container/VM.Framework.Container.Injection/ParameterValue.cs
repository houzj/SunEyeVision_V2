using System;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class ParameterValue : IEquatable<Type>
{
	public abstract bool Equals(Type type);
}
