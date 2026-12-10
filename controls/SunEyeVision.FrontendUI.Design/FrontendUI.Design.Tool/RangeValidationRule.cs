using System.Globalization;
using System.Windows.Controls;
using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class RangeValidationRule : ValidationRule
{
	private PropInfo _prop;

	public RangeValidationRule(PropInfo prop)
	{
		_prop = prop;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (_prop == null)
		{
			return new ValidationResult(isValid: true, null);
		}
		if (_prop.ValueType == "String" || _prop.ValueType == "Boolean")
		{
			return new ValidationResult(isValid: true, null);
		}
		double result = 0.0;
		if (double.TryParse(value.ToString(), out result) && result >= _prop.MinValue && result <= _prop.MaxValue)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, "值超出范围");
	}
}
