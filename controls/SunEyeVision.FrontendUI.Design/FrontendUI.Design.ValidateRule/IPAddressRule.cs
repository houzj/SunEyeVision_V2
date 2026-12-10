using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace SunEyeVision.FrontendUI.Design.ValidateRule;

public class IPAddressRule : ValidationRule
{
	public IPAddressRule()
	{
		ValidatesOnTargetUpdated = true;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		string text = value as string;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string pattern = "^(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])\\.(\\d{1,2}|1\\d\\d|2[0-4]\\d|25[0-5])$";
			if (!Regex.IsMatch(text, pattern))
			{
				return new ValidationResult(isValid: false, "IP地址格式不正确");
			}
		}
		return ValidationResult.ValidResult;
	}
}
