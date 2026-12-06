using System;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class NumValidationRuleAttribute : CustomValidationRuleAttribute
{
	public NumValidationRuleAttribute()
		: base(typeof(NumValidateRule))
	{
	}

	public override CustomValidationRuleBase CreateValidationRuleInstance(PropertyItem propertyItem)
	{
		object propertyValue = ReflectionHelper.GetPropertyValue(propertyItem.DataSourceObj, propertyItem.PropertyName);
		if (propertyValue == null)
		{
			return null;
		}
		return new NumValidateRule(propertyValue.GetType());
	}
}
