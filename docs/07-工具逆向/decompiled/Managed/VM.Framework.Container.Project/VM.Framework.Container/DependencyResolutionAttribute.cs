using System;

namespace VM.Framework.Container;

public abstract class DependencyResolutionAttribute : Attribute
{
	public string Name { get; }

	protected DependencyResolutionAttribute(string name)
	{
		Name = name;
	}
}
