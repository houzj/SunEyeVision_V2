using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.Tools.Helper;

namespace SunEyeVision.PropertyGrid.Tools.ValidateRule;

public class MinMaxThicknessValidationRule : CustomValidationRuleBase
{
	public double MinValueA { get; set; }

	public double MaxValueA { get; set; }

	public string ValueType => ReflectionHelper.GetPropertyValue(PropertyItemA.DataSourceObj, PropertyItemA.PropertyName)?.GetType()?.Name;

	public MinMaxThicknessValidationRule()
	{
	}

	public MinMaxThicknessValidationRule(double dMin, double dMax)
	{
		MinValueA = dMin;
		MaxValueA = dMax;
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		bool flag = true;
		if (value == null || string.IsNullOrEmpty(value.ToString()))
		{
			return new ValidationResult(isValid: false, AppLocalizationService.GetLang("Lang_PmValueEptErr"));
		}
		if (value is Thickness thickness && true && (thickness.Left < MinValueA || thickness.Left > MaxValueA || thickness.Top < MinValueA || thickness.Top > MaxValueA || thickness.Right < MinValueA || thickness.Right > MaxValueA || thickness.Bottom < MinValueA || thickness.Bottom > MaxValueA))
		{
			flag = false;
		}
		if (flag)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, string.Format("{0}{1}[{2}-{3}]", AppLocalizationService.GetLang("属性"), AppLocalizationService.GetLang("Lang_OutOfRang"), MinValueA, MaxValueA));
	}
}
