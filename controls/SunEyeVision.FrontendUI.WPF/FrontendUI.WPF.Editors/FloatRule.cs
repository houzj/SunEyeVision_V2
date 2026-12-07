using System.Globalization;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class FloatRule : ValidationRule
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		if (float.TryParse(value.ToString(), out var _))
		{
			return new ValidationResult(isValid: true, "");
		}
		return new ValidationResult(isValid: false, "请输入单精度型数字");
	}
}
