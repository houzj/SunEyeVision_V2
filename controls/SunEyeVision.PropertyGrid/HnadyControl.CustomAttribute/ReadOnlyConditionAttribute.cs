using System;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class ReadOnlyConditionAttribute : Attribute
{
	public Type ReadOnlyCondition { get; set; }

	public ReadOnlyConditionAttribute(Type conditionType)
	{
		ReadOnlyCondition = conditionType;
	}
}
