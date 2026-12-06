using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using SunEyeVision.Localization;

namespace SunEyeVision.PropertyGrid.Tools.ValidateRule;

public class MaxLengthStringValidationRule : CustomValidationRuleBase
{
	public double MinLengthA { get; set; }

	public double MaxLengthA { get; set; }

	public bool IsAllowedNull { get; set; }

	public bool IsAllowedEmpty { get; set; }

	public string RegularString { get; set; }

	public MaxLengthStringValidationRule()
	{
	}

	public MaxLengthStringValidationRule(double dMin, double dMax, bool isAllowedNull = false, bool isAllowedEmpty = false)
	{
		MinLengthA = dMin;
		MaxLengthA = dMax;
		IsAllowedNull = isAllowedNull;
		IsAllowedEmpty = isAllowedEmpty;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		bool flag = true;
		if (!IsAllowedNull && value == null)
		{
			return new ValidationResult(isValid: false, AppLocalizationService.GetLang("Lang_PmValueEptErr"));
		}
		if (!IsAllowedEmpty && string.IsNullOrEmpty(value.ToString()))
		{
			return new ValidationResult(isValid: false, AppLocalizationService.GetLang("Lang_PmValueEptErr"));
		}
		string text = value.ToString();
		if (!string.IsNullOrWhiteSpace(RegularString) && !Regex.IsMatch(text, RegularString))
		{
			return new ValidationResult(isValid: false, AppLocalizationService.GetLang("Lang_IlgChar"));
		}
		if ((double)text.Length > MaxLengthA)
		{
			flag = false;
		}
		if (flag)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, string.Format("{0}{1}[{2}-{3}]", AppLocalizationService.GetLang("属性"), AppLocalizationService.GetLang("Lang_OutOfRang"), MinLengthA, MaxLengthA));
	}
}
