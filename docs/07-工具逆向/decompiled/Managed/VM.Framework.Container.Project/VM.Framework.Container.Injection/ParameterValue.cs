using System;

namespace VM.Framework.Container.Injection;

public abstract class ParameterValue : IEquatable<Type>
{
	public abstract bool Equals(Type type);
}
