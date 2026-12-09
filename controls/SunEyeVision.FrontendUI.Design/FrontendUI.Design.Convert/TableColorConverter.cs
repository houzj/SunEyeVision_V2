using System;
using System.Globalization;
using System.Windows.Data;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class TableColorConverter : IValueConverter
{
	private readonly string dfColorValue = "#FFD9D9D9";

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string colorValue = dfColorValue;
		if (value == null || parameter == null)
		{
			return colorValue;
		}
		if (!(parameter is DataColumnItem { ColorConditionList: not null } dataColumnItem))
		{
			return colorValue;
		}
		foreach (ColorConditionInfo colorCondition in dataColumnItem.ColorConditionList)
		{
			if (colorCondition == null)
			{
				continue;
			}
			if (dataColumnItem.ValueType == "int")
			{
				if (string.IsNullOrWhiteSpace(colorCondition.CompareValue) || !int.TryParse(colorCondition.CompareValue, out var result) || !int.TryParse(value.ToString(), out var result2))
				{
					continue;
				}
				switch (colorCondition.CompareType)
				{
				case "==":
					if (result2 == result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (result2 != result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case ">":
					if (result2 > result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "<":
					if (result2 < result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case ">=":
					if (result2 >= result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "<=":
					if (result2 <= result)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				}
			}
			else if (dataColumnItem.ValueType == "float")
			{
				if (string.IsNullOrWhiteSpace(colorCondition.CompareValue) || !float.TryParse(colorCondition.CompareValue, out var result3) || !float.TryParse(value.ToString(), out var result4))
				{
					continue;
				}
				switch (colorCondition.CompareType)
				{
				case "==":
					if (result4 == result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (result4 != result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case ">":
					if (result4 > result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "<":
					if (result4 < result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case ">=":
					if (result4 >= result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "<=":
					if (result4 <= result3)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				}
			}
			else
			{
				if (!(dataColumnItem.ValueType == "string"))
				{
					continue;
				}
				switch (colorCondition.CompareType)
				{
				case "==":
					if (value.ToString() == colorCondition.CompareValue)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (value.ToString() != colorCondition.CompareValue)
					{
						colorValue = colorCondition.ColorValue;
						return colorValue;
					}
					break;
				}
			}
		}
		if (string.IsNullOrWhiteSpace(colorValue))
		{
			return dfColorValue;
		}
		return colorValue;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private string Compare(string compareType, double fInputValue, double fCMPValue, string dfColorValue, string colorValue)
	{
		string result = dfColorValue;
		switch (compareType)
		{
		case "==":
			if (fInputValue == fCMPValue)
			{
				result = colorValue;
			}
			break;
		case "!=":
		case "<>":
			if (fInputValue != fCMPValue)
			{
				result = colorValue;
			}
			break;
		case ">":
			if (fInputValue > fCMPValue)
			{
				result = colorValue;
			}
			break;
		case "<":
			if (fInputValue < fCMPValue)
			{
				result = colorValue;
			}
			break;
		case ">=":
			if (fInputValue >= fCMPValue)
			{
				result = colorValue;
			}
			break;
		case "<=":
			if (fInputValue <= fCMPValue)
			{
				result = colorValue;
			}
			break;
		}
		return result;
	}
}
