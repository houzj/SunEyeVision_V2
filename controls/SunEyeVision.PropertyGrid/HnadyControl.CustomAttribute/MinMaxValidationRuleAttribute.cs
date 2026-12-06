using System;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class MinMaxValidationRuleAttribute : CustomValidationRuleAttribute
{
	public double MinValueA { get; set; }

	public double MaxValueA { get; set; }

	public MinMaxValidationRuleAttribute(double dMinValue, double dMaxValue)
		: base(typeof(MinMaxValidationRule))
	{
		MinValueA = dMinValue;
		MaxValueA = dMaxValue;
	}

	public MinMaxValidationRuleAttribute(double dMinValue, double dMaxValue, Type customValidationType)
		: base(customValidationType)
	{
		MinValueA = dMinValue;
		MaxValueA = dMaxValue;
	}

	public override CustomValidationRuleBase CreateValidationRuleInstance(PropertyItem propertyItem)
	{
		CustomValidationRuleBase customValidationRuleBase = Activator.CreateInstance(CustomValidationTypeA) as CustomValidationRuleBase;
		if (CustomValidationTypeA == typeof(MinMaxValidationRule))
		{
			MinMaxValidationRule minMaxValidationRule = customValidationRuleBase as MinMaxValidationRule;
			minMaxValidationRule.MinValueA = MinValueA;
			minMaxValidationRule.MaxValueA = MaxValueA;
		}
		return customValidationRuleBase;
	}
}
