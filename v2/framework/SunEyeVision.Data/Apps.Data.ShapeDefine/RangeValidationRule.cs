using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.Data.ShapeDefine;

public class RangeValidationRule : ValidationRule
{
	public int MinValue { get; set; } = 0;

	public int MaxValue { get; set; } = int.MaxValue;

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		float result = 0f;
		if (float.TryParse(value.ToString(), out result) && result >= (float)MinValue && result <= (float)MaxValue)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, "Validation Failed");
	}
}
