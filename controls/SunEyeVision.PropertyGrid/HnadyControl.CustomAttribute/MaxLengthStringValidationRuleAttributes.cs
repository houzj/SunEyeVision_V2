using System;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class MaxLengthStringValidationRuleAttributes : CustomValidationRuleAttribute
{
	public double MinLengthA { get; set; }

	public double MaxLengthA { get; set; }

	public bool IsAllowedNull { get; set; }

	public bool IsAllowedEmpty { get; set; }

	public string RegularString { get; set; }

	public MaxLengthStringValidationRuleAttributes(double dMinValue, double dMaxValue, bool isAllowedNull = false, bool isAllowedEmpty = false, string regularString = "")
		: base(typeof(MaxLengthStringValidationRule))
	{
		MinLengthA = dMinValue;
		MaxLengthA = dMaxValue;
		IsAllowedNull = isAllowedNull;
		IsAllowedEmpty = isAllowedEmpty;
		RegularString = regularString;
	}

	public override CustomValidationRuleBase CreateValidationRuleInstance(PropertyItem propertyItem)
	{
		CustomValidationRuleBase customValidationRuleBase = Activator.CreateInstance(CustomValidationTypeA) as CustomValidationRuleBase;
		if (CustomValidationTypeA == typeof(MaxLengthStringValidationRule))
		{
			MaxLengthStringValidationRule maxLengthStringValidationRule = customValidationRuleBase as MaxLengthStringValidationRule;
			maxLengthStringValidationRule.MinLengthA = MinLengthA;
			maxLengthStringValidationRule.MaxLengthA = MaxLengthA;
			maxLengthStringValidationRule.IsAllowedNull = IsAllowedNull;
			maxLengthStringValidationRule.IsAllowedEmpty = IsAllowedEmpty;
			maxLengthStringValidationRule.RegularString = RegularString;
		}
		return customValidationRuleBase;
	}
}
