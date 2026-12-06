using System.Globalization;
using System.Windows.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.PropertyGrid.Tools.ValidateRule;

public class CustomValidationRuleBase : ValidationRule
{
	public PropertyItem PropertyItemA { get; set; }

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		return new ValidationResult(isValid: true, null);
	}
}
