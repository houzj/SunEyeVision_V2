using System.Text.RegularExpressions;

namespace SunEyeVision.GateWay.Util;

public class ValidateUtil
{
	private static Regex RegNumber = new Regex("^[0-9]+$");

	private static Regex RegNumberSign = new Regex("^[+-]?[0-9]+$");

	private static Regex RegDecimal = new Regex("^[0-9]+[.]?[0-9]+$");

	private static Regex RegDecimalSign = new Regex("^[+-]?[0-9]+[.]?[0-9]+$");

	private static Regex RegEmail = new Regex("^([a-zA-Z0-9_\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([a-zA-Z0-9\\-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");

	private static Regex RegPhone = new Regex("(^[0-9]{3,4}\\-[0-9]{3,8}$)|(^[0-9]{3,8}$)|(^\\([0-9]{3,4}\\)[0-9]{3,8}$)|(^0{0,1}13[0-9]{9}$)");

	private static Regex RegPostCode = new Regex("\\d{6}");

	public static bool IsBlank(string strInput)
	{
		if (strInput == null || strInput.Trim() == "")
		{
			return true;
		}
		return false;
	}

	public static bool IsNumber(string strInput)
	{
		return RegNumber.Match(strInput).Success;
	}

	public static bool IsNumberSign(string strInput)
	{
		return RegNumberSign.Match(strInput).Success;
	}

	public static bool IsDecimal(string strInput)
	{
		return RegDecimal.Match(strInput).Success;
	}

	public static bool IsDecimalSign(string strInput)
	{
		return RegDecimalSign.Match(strInput).Success;
	}

	public static bool IsEmail(string strInput)
	{
		return RegEmail.Match(strInput).Success;
	}

	public static bool IsPhone(string strInput)
	{
		return RegPhone.Match(strInput).Success;
	}

	public static bool IsPostCode(string strInput)
	{
		return RegPostCode.Match(strInput).Success;
	}
}
