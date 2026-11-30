using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.UtilSpace;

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
		Match match = RegNumber.Match(strInput);
		return match.Success;
	}

	public static bool IsNumberSign(string strInput)
	{
		Match match = RegNumberSign.Match(strInput);
		return match.Success;
	}

	public static bool IsDecimal(string strInput)
	{
		Match match = RegDecimal.Match(strInput);
		return match.Success;
	}

	public static bool IsDecimalSign(string strInput)
	{
		Match match = RegDecimalSign.Match(strInput);
		return match.Success;
	}

	public static bool IsEmail(string strInput)
	{
		Match match = RegEmail.Match(strInput);
		return match.Success;
	}

	public static bool IsPhone(string strInput)
	{
		Match match = RegPhone.Match(strInput);
		return match.Success;
	}

	public static bool IsPostCode(string strInput)
	{
		Match match = RegPostCode.Match(strInput);
		return match.Success;
	}
}
