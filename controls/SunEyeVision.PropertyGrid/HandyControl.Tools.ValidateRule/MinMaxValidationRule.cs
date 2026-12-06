using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.Tools.Helper;

namespace SunEyeVision.PropertyGrid.Tools.ValidateRule;

public class MinMaxValidationRule : CustomValidationRuleBase
{
	public int MyProperty { get; set; }

	public double MinValueA { get; set; }

	public double MaxValueA { get; set; }

	public string ValueType => ReflectionHelper.GetPropertyValue(PropertyItemA.DataSourceObj, PropertyItemA.PropertyName)?.GetType()?.Name;

	public MinMaxValidationRule()
	{
	}

	public MinMaxValidationRule(double dMin, double dMax)
	{
		MinValueA = dMin;
		MaxValueA = dMax;
	}

	private bool isMatchFloatType(string ValueType)
	{
		if (string.IsNullOrEmpty(ValueType))
		{
			return false;
		}
		return ValueType == "Double" || ValueType == "Single";
	}

	private bool isMatchIntType(string ValueType)
	{
		if (string.IsNullOrEmpty(ValueType))
		{
			return false;
		}
		int result;
		switch (ValueType)
		{
		default:
			result = ((ValueType == "Boolean") ? 1 : 0);
			break;
		case "Int32":
		case "Int16":
		case "Int64":
		case "UInt64":
		case "UInt32":
		case "UInt16":
		case "Byte":
		case "SByte":
			result = 1;
			break;
		}
		return (byte)result != 0;
	}

	private bool isMatchStringType(string ValueType)
	{
		if (string.IsNullOrEmpty(ValueType))
		{
			return false;
		}
		return ValueType == "String";
	}

	private bool isIntNum(string strValue)
	{
		string pattern = "^-?\\d+$";
		return Regex.IsMatch(strValue, pattern);
	}

	private bool isFloateNum(string strValue)
	{
		string pattern = "^-?\\d+(\\.\\d+)?$";
		return Regex.IsMatch(strValue, pattern);
	}

	private double convertValue(object value)
	{
		return Convert.ToDouble(value?.ToString());
	}

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		bool flag = true;
		if (string.IsNullOrEmpty(value?.ToString()) || value == null)
		{
			return new ValidationResult(isValid: false, AppLocalizationService.GetLang("Lang_PmValueEptErr"));
		}
		if ((isMatchFloatType(ValueType) || isMatchIntType(ValueType)) && (isFloateNum(value.ToString()) || isIntNum(value.ToString())))
		{
			double num = Convert.ToDouble(value.ToString());
			if (num < MinValueA || num > MaxValueA)
			{
				flag = false;
			}
		}
		if (flag)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, string.Format("{0}{1}[{2}-{3}]", AppLocalizationService.GetLang("属性"), AppLocalizationService.GetLang("Lang_OutOfRang"), MinValueA, MaxValueA));
	}
}
