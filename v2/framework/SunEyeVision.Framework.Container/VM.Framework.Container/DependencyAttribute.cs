using System;
using System.Diagnostics;

namespace SunEyeVision.Framework.Container;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DependencyAttribute : DependencyResolutionAttribute
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal static DependencyAttribute Instance = new DependencyAttribute();

	public DependencyAttribute()
		: base(null)
	{
	}

	public DependencyAttribute(string name)
		: base(name)
	{
	}
}
