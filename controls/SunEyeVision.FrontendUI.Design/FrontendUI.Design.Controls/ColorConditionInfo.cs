using System.Text.RegularExpressions;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class ColorConditionInfo
{
	private const int MaxLen = 28;

	private const string Integerpattern = "^-?\\d+$";

	private const string Floatpattern = "^-?\\d+(\\.\\d+)?$";

	private const string StringPattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private string _CompareValue;

	public string ColorValue { get; set; }

	public string CompareValue
	{
		get
		{
			return _CompareValue;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			if (value.Length > 28)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string text = null;
			if (ValueType == "string")
			{
				text = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";
			}
			else if (ValueType == "int")
			{
				text = "^-?\\d+$";
			}
			else if (ValueType == "float")
			{
				text = "^-?\\d+(\\.\\d+)?$";
			}
			if (!string.IsNullOrWhiteSpace(text) && !Regex.IsMatch(value, text))
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
			}
			else if (!(_CompareValue == value))
			{
				_CompareValue = value;
			}
		}
	}

	public string CompareType { get; set; }

	public string[] CompareTypeSources
	{
		get
		{
			if (ValueType == "string")
			{
				return new string[2] { "==", "!=" };
			}
			return new string[6] { "==", "!=", ">", "<", ">=", "<=" };
		}
	}

	public string ValueType { get; set; }
}
