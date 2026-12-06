using System;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class EnumDisplayAttribute : Attribute
{
	public string Name { get; set; }

	public bool CanBeTranslated { get; set; }

	public EnumDisplayAttribute(string name, bool canBeTranslated = true)
	{
		Name = name;
		CanBeTranslated = canBeTranslated;
	}
}
