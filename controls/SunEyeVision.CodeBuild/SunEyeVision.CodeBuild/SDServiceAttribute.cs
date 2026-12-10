using System;

namespace SunEyeVision.CodeBuild;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
public class SDServiceAttribute : Attribute
{
	public string StaticPropertyPath { get; set; }

	public Type FallbackImplementation { get; set; }

	public SDServiceAttribute()
	{
	}

	public SDServiceAttribute(string staticPropertyPath)
	{
		StaticPropertyPath = staticPropertyPath;
	}
}
