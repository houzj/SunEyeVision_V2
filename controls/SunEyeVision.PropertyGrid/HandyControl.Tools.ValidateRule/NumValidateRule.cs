using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace SunEyeVision.PropertyGrid.Tools.ValidateRule;

public class NumValidateRule : CustomValidationRuleBase
{
	private Type _dataSourceType;

	public string ValueType => _dataSourceType.Name;

	public NumValidateRule(Type type)
	{
		_dataSourceType = type;
	}

	private bool isMatchFloatType()
	{
		return ValueType == "Double" || ValueType == "Single";
	}

	private bool isMatchIntType()
	{
		return ValueType == "Int32" || ValueType == "Int16" || ValueType == "Int64" || ValueType == "UInt64" || ValueType == "UInt32" || ValueType == "UInt16" || ValueType == "Byte" || ValueType == "SByte" || ValueType == "Boolean";
	}

	private bool isMatchStringType()
	{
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

	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		bool flag = true;
		if (isMatchFloatType())
		{
			flag = isFloateNum(value.ToString());
		}
		else if (isMatchIntType())
		{
			flag = isIntNum(value.ToString());
		}
		else if (isMatchStringType())
		{
			flag = false;
		}
		if (flag)
		{
			return new ValidationResult(isValid: true, null);
		}
		return new ValidationResult(isValid: false, "设置的属性值类型不对：应为{ValueType}类型");
	}
}
