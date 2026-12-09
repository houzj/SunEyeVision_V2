using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace SunEyeVision.FrontendUI.Design.Controls;

public static class DecimalFormatter
{
	public const int MaxLen = 10;

	private const string DefaultF = "0.###############";

	private const string DefaultD = "0";

	private const string DPattern = "^%\\d+d$";

	private const string FPattern = "^%\\d+\\.\\d+f$";

	private const string SPattern = "^%s$";

	private const string IntegerPattern = "\\d+";

	public static int[] GeInt(string input)
	{
		MatchCollection matchCollection = Regex.Matches(input, "\\d+");
		return (matchCollection.Count > 0) ? (from object match in matchCollection
			select int.Parse(match.ToString())).ToArray() : new int[1];
	}

	public static string toString(this object value, string format)
	{
		if (value == null)
		{
			return string.Empty;
		}
		Type type = value.GetType();
		if (type == typeof(double) || type == typeof(int) || type == typeof(float))
		{
			return System.Convert.ToDouble(value).toString2(format);
		}
		return value.ToString();
	}

	public static string toString2(this double value, string format)
	{
		string text = "0";
		string text2 = "0.###############";
		if (string.IsNullOrEmpty(format) || Regex.IsMatch(format, "^%s$"))
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}
		Match match = Regex.Match(format, "^%\\d+d$");
		if (match.Length > 0)
		{
			int num = GeInt(match.Value)[0];
			if (num > 10)
			{
				num = 10;
			}
			if (num > 0)
			{
				text = new string(Enumerable.Repeat('0', num).ToArray());
			}
			return value.ToString(text);
		}
		Match match2 = Regex.Match(format, "^%\\d+\\.\\d+f$");
		if (match2.Length == 0)
		{
			return value.ToString($"{text}{text2.Substring(1)}");
		}
		int[] array = GeInt(match2.Value);
		if (array.Length != 2)
		{
			return value.ToString($"{text}{text2}".Substring(1));
		}
		text = new string(Enumerable.Repeat('0', (array[0] < 10) ? array[0] : 10).ToArray());
		text2 = "0." + new string(Enumerable.Repeat('0', (array[1] < 10) ? array[1] : 10).ToArray());
		return value.ToString($"{text}{text2}".Substring(1));
	}
}
