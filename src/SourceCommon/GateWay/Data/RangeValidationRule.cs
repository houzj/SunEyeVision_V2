using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class RangeValidationRule : ValidationRule
{
	public int MinValue { get; set; }

	public int MaxValue { get; set; }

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
