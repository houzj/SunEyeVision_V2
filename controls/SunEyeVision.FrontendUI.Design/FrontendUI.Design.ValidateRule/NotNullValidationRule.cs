using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.ValidateRule;

public class NotNullValidationRule : ValidationRule
{
	public NotNullValidationRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (string.IsNullOrEmpty(value as string) || string.IsNullOrWhiteSpace(value as string))
		{
			return new ValidationResult(isValid: false, "不能为空！");
		}
		return new ValidationResult(isValid: true, null);
	}
}
