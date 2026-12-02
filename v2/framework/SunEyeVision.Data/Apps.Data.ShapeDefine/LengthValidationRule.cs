using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.Data.ShapeDefine;

public class LengthValidationRule : ValidationRule
{
	public int MinValue { get; set; } = 0;

	public int MaxValue { get; set; } = int.MaxValue;

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = value.ToString();
		if (!string.IsNullOrEmpty(text.Trim()) && text.Length >= MinValue && text.Length <= MaxValue)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, "Validation Failed");
	}
}
