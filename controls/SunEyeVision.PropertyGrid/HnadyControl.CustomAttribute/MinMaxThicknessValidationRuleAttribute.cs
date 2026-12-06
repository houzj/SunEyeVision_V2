using System;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false)]
public class MinMaxThicknessValidationRuleAttribute : CustomValidationRuleAttribute
{
	public double MinValueA { get; set; }

	public double MaxValueA { get; set; }

	public MinMaxThicknessValidationRuleAttribute(double dMinValue, double dMaxValue)
		: base(typeof(MinMaxThicknessValidationRule))
	{
		MinValueA = dMinValue;
		MaxValueA = dMaxValue;
	}

	public override CustomValidationRuleBase CreateValidationRuleInstance(PropertyItem propertyItem)
	{
		CustomValidationRuleBase customValidationRuleBase = Activator.CreateInstance(CustomValidationTypeA) as CustomValidationRuleBase;
		if (CustomValidationTypeA == typeof(MinMaxThicknessValidationRule))
		{
			MinMaxThicknessValidationRule minMaxThicknessValidationRule = customValidationRuleBase as MinMaxThicknessValidationRule;
			minMaxThicknessValidationRule.MinValueA = MinValueA;
			minMaxThicknessValidationRule.MaxValueA = MaxValueA;
		}
		return customValidationRuleBase;
	}
}
