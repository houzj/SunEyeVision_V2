using System;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class Formatter
{
	public object Value { get; set; }

	public string Format { get; set; }

	public override string ToString()
	{
		return Value.toString(Format);
	}

	public string GetValue(object value)
	{
		if (value is InvalidValue)
		{
			return value.ToString();
		}
		if (value != null && !(value is Array))
		{
			return value.ToString();
		}
		if (!(value is Array array))
		{
			return string.Empty;
		}
		return (array.Length == 0) ? string.Empty : array.GetValue(0).toString(Format);
	}
}
