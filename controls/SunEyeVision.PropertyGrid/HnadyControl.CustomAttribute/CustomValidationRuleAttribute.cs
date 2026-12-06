using System;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false)]
public class CustomValidationRuleAttribute : Attribute
{
	public string PropertyName { get; set; }

	public Type CustomValidationTypeA { get; set; }

	public CustomValidationRuleAttribute(Type customValidationType)
	{
		CustomValidationTypeA = customValidationType;
	}

	public virtual CustomValidationRuleBase CreateValidationRuleInstance(PropertyItem propertyItem)
	{
		CustomValidationRuleBase customValidationRuleBase = Activator.CreateInstance(CustomValidationTypeA) as CustomValidationRuleBase;
		customValidationRuleBase.PropertyItemA = propertyItem;
		return customValidationRuleBase;
	}
}
