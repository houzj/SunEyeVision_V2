using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.ValidateRule;

public class CustomRegularValidationRule : ValidationRule
{
	public string RegularString { get; set; }

	public CustomRegularValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = value as string;
		if (!string.IsNullOrWhiteSpace(text) && !Regex.IsMatch(text, RegularString))
		{
			return new ValidationResult(isValid: false, "error");
		}
		return ValidationResult.ValidResult;
	}
}
