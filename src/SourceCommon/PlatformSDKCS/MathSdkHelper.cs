using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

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
		return !regex.IsMatch(strNumber) && !regex2.IsMatch(strNumber) && !regex3.IsMatch(strNumber) && regex4.IsMatch(strNumber);
	}

	/// <summary>
	/// 判断输入的字符串是否是int型、float型、string类型的常量---新增---caoweiqiang
	/// </summary>
	/// <param name="strNumber">输入的字符串</param>
	/// <returns></returns>
	public static bool IsConst(string strNumber)
	{
		return IsInt(strNumber) || IsFloat(strNumber) || IsString(strNumber);
	}

	/// <summary>
	/// 判断输入的字符串是否是int型---新增---caoweiqiang
	/// </summary>
	/// <param name="strValue"></param>
	/// <returns></returns>
	public static bool IsInt(string strValue)
	{
		Regex regex = new Regex("^[-|+]?[0-9]+$");
		return regex.IsMatch(strValue);
	}

	/// <summary>
	/// 判断输入的字符串是否是float型---新增---caoweiqiang
	/// </summary>
	/// <param name="strValue"></param>
	/// <returns></returns>
	public static bool IsFloat(string strValue)
	{
		Regex regex = new Regex("^([-|+]?[0-9]+)([.]?[0-9]*)$");
		return regex.IsMatch(strValue);
	}

	/// <summary>
	/// 判断输入的字符串是否是string型---新增---caoweiqiang
	/// </summary>
	/// <param name="strValue"></param>
	/// <returns></returns>
	public static bool IsString(string strValue)
	{
		Regex regex = new Regex("^[-A-Za-z0-9\\u4e00-\\u9fa5_,]*$");
		return regex.IsMatch(strValue);
	}
}
