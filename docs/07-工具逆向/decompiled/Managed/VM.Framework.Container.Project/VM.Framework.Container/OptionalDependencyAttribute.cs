using System;
using System.Diagnostics;

namespace VM.Framework.Container;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class OptionalDependencyAttribute : DependencyResolutionAttribute
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal static OptionalDependencyAttribute Instance = new OptionalDependencyAttribute();

	public OptionalDependencyAttribute()
		: base(null)
	{
	}

	public OptionalDependencyAttribute(string name)
		: base(name)
	{
	}
}
