using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.ValidateRule;

public class LengthLimitValidationRule : ValidationRule
{
	public double Minimum { get; set; }

	public double Maximum { get; set; }

	public LengthLimitValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (value == null)
		{
			return ValidationResult.ValidResult;
		}
		double num = value.ToString().Length;
		if (num > Maximum || num < Minimum)
		{
			return new ValidationResult(isValid: false, $"值长度限制在 {Minimum} 到 {Maximum}");
		}
		return ValidationResult.ValidResult;
	}
}
