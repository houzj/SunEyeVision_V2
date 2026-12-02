using System;

namespace SunEyeVision.Framework.Container;

public abstract class DependencyResolutionAttribute : Attribute
{
	public string Name { get; }

	protected DependencyResolutionAttribute(string name)
	{
		Name = name;
	}
}
