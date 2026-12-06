using System.Globalization;
using System.Windows.Controls;
using SunEyeVision.Localization;

namespace SunEyeVision.PropertyGrid.Controls;

public class FloatRule : ValidationRule
{
	public float MinValue { get; set; } = 6f;

	public float MaxValue { get; set; } = 200f;

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (!float.TryParse(value?.ToString(), out var result))
		{
			return new ValidationResult(isValid: false, "请输入有效的数字");
		}
		if (result < MinValue || result > MaxValue)
		{
			return new ValidationResult(isValid: false, string.Format("{0}{1}[{2}-{3}]", AppLocalizationService.GetLang("属性"), AppLocalizationService.GetLang("Lang_OutOfRang"), MinValue, MaxValue));
		}
		return new ValidationResult(isValid: true, null);
	}
}
