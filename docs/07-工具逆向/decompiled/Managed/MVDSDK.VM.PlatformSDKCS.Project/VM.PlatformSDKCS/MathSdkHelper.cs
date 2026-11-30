using System.Text.RegularExpressions;

namespace VM.PlatformSDKCS;

internal class MathSdkHelper
{
	public static bool IsNumber(string strNumber)
	{
		if (strNumber == null)
		{
			return false;
		}
		Regex regex = new Regex("[^0-9.-]");
		Regex regex2 = new Regex("[0-9]*[.][0-9]*[.][0-9]*");
		Regex regex3 = new Regex("[0-9]*[-][0-9]*[-][0-9]*");
		string text = "^([-]|[.]|[-.]|[0-9])[0-9]*[.]*[0-9]+$";
		string text2 = "^([-]|[0-9])[0-9]*$";
		Regex regex4 = new Regex("(" + text + ")|(" + text2 + ")");
		if (!regex.IsMatch(strNumber) && !regex2.IsMatch(strNumber) && !regex3.IsMatch(strNumber))
		{
			return regex4.IsMatch(strNumber);
		}
		return false;
	}

	public static bool IsConst(string strNumber)
	{
		if (!IsInt(strNumber) && !IsFloat(strNumber))
		{
			return IsString(strNumber);
		}
		return true;
	}

	public static bool IsInt(string strValue)
	{
		return new Regex("^[-|+]?[0-9]+$").IsMatch(strValue);
	}

	public static bool IsFloat(string strValue)
	{
		return new Regex("^([-|+]?[0-9]+)([.]?[0-9]*)$").IsMatch(strValue);
	}

	public static bool IsString(string strValue)
	{
		return new Regex("^[-A-Za-z0-9\\u4e00-\\u9fa5_,]*$").IsMatch(strValue);
	}
}
