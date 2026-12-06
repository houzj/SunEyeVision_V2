using System;
using System.Reflection;
using System.Text.RegularExpressions;

namespace SunEyeVision.DesignerModifyDataSource;

public class PropInfo(object ownerObj, PropertyInfo prop, string strDisplayName, string strDataPath, string strValueDisplayName) : InfoBase<PropertyInfo>(ownerObj, prop, strDisplayName, strDataPath, strValueDisplayName)
{
	private double _minValue = double.NaN;

	private double _maxValue = double.NaN;

	public string ValueType
	{
		get
		{
			if (TA.PropertyType.Name == "Object")
			{
				return TA.GetValue(OwnerObjA).GetType().Name;
			}
			return TA.PropertyType.Name;
		}
	}

	public double MinValue
	{
		get
		{
			if (double.IsNaN(_minValue))
			{
				double result = 0.0;
				switch (ValueType)
				{
				case "Int32":
					result = -2147483648.0;
					break;
				case "Int16":
					result = -32768.0;
					break;
				case "Int64":
					result = -9.223372036854776E+18;
					break;
				case "UInt64":
					result = 0.0;
					break;
				case "UInt32":
					result = 0.0;
					break;
				case "UInt16":
					result = 0.0;
					break;
				case "Byte":
					result = 0.0;
					break;
				case "SByte":
					result = -128.0;
					break;
				case "Boolean":
					result = 0.0;
					break;
				case "Double":
					result = -3.4028234663852886E+38;
					break;
				case "Single":
					result = -3.4028234663852886E+38;
					break;
				}
				return result;
			}
			return _minValue;
		}
		set
		{
			_minValue = value;
		}
	}

	public double MaxValue
	{
		get
		{
			if (double.IsNaN(_maxValue))
			{
				double result = 0.0;
				switch (ValueType)
				{
				case "Int32":
					result = 2147483647.0;
					break;
				case "Int16":
					result = 32767.0;
					break;
				case "Int64":
					result = 9.223372036854776E+18;
					break;
				case "UInt64":
					result = 1.8446744073709552E+19;
					break;
				case "UInt32":
					result = 4294967295.0;
					break;
				case "UInt16":
					result = 65535.0;
					break;
				case "Byte":
					result = 255.0;
					break;
				case "SByte":
					result = 127.0;
					break;
				case "Boolean":
					result = 1.0;
					break;
				case "Double":
					result = 3.4028234663852886E+38;
					break;
				case "Single":
					result = 3.4028234663852886E+38;
					break;
				}
				return result;
			}
			return _maxValue;
		}
		set
		{
			_maxValue = value;
		}
	}

	public ClassReflection SelfCR { get; set; } = null;

	public bool IsMatchType(ValuetypeEnum valueType)
	{
		bool result = false;
		switch (valueType)
		{
		case ValuetypeEnum.Float:
			result = isMatchFloatType();
			break;
		case ValuetypeEnum.Int:
			result = isMatchIntType();
			break;
		case ValuetypeEnum.Bool:
			result = isMatchBoolType();
			break;
		case ValuetypeEnum.String:
			result = isMatchStringType();
			break;
		case ValuetypeEnum.Num:
			result = isMatchIntType() || isMatchBoolType() || isMatchFloatType();
			break;
		case ValuetypeEnum.List:
			result = isMatchListType();
			break;
		case (ValuetypeEnum)12:
			result = isMatchIntType() || isMatchBoolType() || isMatchFloatType() || isMatchStringType();
			break;
		}
		return result;
	}

	public void SetValue(object value)
	{
		try
		{
			Type propertyType = TA.PropertyType;
			if (propertyType.IsAssignableFrom(value.GetType()))
			{
				TA.SetValue(OwnerObjA, value);
			}
			else if (value is string value2)
			{
				setValue(value2);
			}
		}
		catch (Exception)
		{
		}
	}

	public object GetValue()
	{
		try
		{
			return TA.GetValue(OwnerObjA);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private bool isMatchFloatType()
	{
		return ValueType == "Double" || ValueType == "Single";
	}

	private bool isMatchIntType()
	{
		return ValueType == "Int32" || ValueType == "Int16" || ValueType == "Int64" || ValueType == "UInt64" || ValueType == "UInt32" || ValueType == "UInt16" || ValueType == "Byte" || ValueType == "SByte" || ValueType == "Boolean";
	}

	private bool isMatchBoolType()
	{
		return ValueType == "Boolean";
	}

	private bool isMatchStringType()
	{
		return ValueType == "String";
	}

	private bool isMatchListType()
	{
		return ValueType.Contains("ObservableCollection") || ValueType.Contains("List");
	}

	private bool isNum(string strValue)
	{
		if (strValue == "True" || strValue == "False")
		{
			return true;
		}
		string pattern = "^-?\\d+$";
		string pattern2 = "^-?\\d+(\\.\\d+)?$";
		return Regex.IsMatch(strValue, pattern) || Regex.IsMatch(strValue, pattern2);
	}

	private void setValue(string strValue)
	{
		if (!string.IsNullOrEmpty(strValue) && isNum(strValue))
		{
			object value = null;
			switch (ValueType)
			{
			case "Int32":
				value = Convert.ToInt32(strValue);
				break;
			case "Int16":
				value = Convert.ToInt16(strValue);
				break;
			case "Int64":
				value = Convert.ToInt64(strValue);
				break;
			case "UInt64":
				value = Convert.ToUInt64(strValue);
				break;
			case "UInt32":
				value = Convert.ToUInt32(strValue);
				break;
			case "UInt16":
				value = Convert.ToUInt16(strValue);
				break;
			case "Byte":
				value = Convert.ToByte(strValue);
				break;
			case "SByte":
				value = Convert.ToSByte(strValue);
				break;
			case "Boolean":
				value = ((!(strValue == "0") && !(strValue == "False")) ? ((object)true) : ((object)false));
				break;
			case "Double":
				value = Convert.ToDouble(strValue);
				break;
			case "Single":
				value = Convert.ToSingle(strValue);
				break;
			}
			TA.SetValue(OwnerObjA, value);
		}
	}
}
