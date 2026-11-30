using System;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class DateUtil
{
	public static int GetDaysOfYear(int intYear)
	{
		int num = 0;
		if (IsRuYear(intYear))
		{
			return 366;
		}
		return 365;
	}

	public static int GetDaysOfMonth(int intYear, int intMonth)
	{
		int result = 0;
		switch (intMonth)
		{
		case 1:
			result = 31;
			break;
		case 2:
			result = ((!IsRuYear(intYear)) ? 28 : 29);
			break;
		case 3:
			result = 31;
			break;
		case 4:
			result = 30;
			break;
		case 5:
			result = 31;
			break;
		case 6:
			result = 30;
			break;
		case 7:
			result = 31;
			break;
		case 8:
			result = 31;
			break;
		case 9:
			result = 30;
			break;
		case 10:
			result = 31;
			break;
		case 11:
			result = 30;
			break;
		case 12:
			result = 31;
			break;
		}
		return result;
	}

	public static string GetWeekNameOfDay(DateTime dtInput)
	{
		string result = "";
		switch (dtInput.DayOfWeek.ToString())
		{
		case "Mondy":
			result = "星期一";
			break;
		case "Tuesday":
			result = "星期二";
			break;
		case "Wednesday":
			result = "星期三";
			break;
		case "Thursday":
			result = "星期四";
			break;
		case "Friday":
			result = "星期五";
			break;
		case "Saturday":
			result = "星期六";
			break;
		case "Sunday":
			result = "星期日";
			break;
		}
		return result;
	}

	public static string GetWeekNumberOfDay(DateTime dtInput)
	{
		string result = "";
		switch (dtInput.DayOfWeek.ToString())
		{
		case "Mondy":
			result = "1";
			break;
		case "Tuesday":
			result = "2";
			break;
		case "Wednesday":
			result = "3";
			break;
		case "Thursday":
			result = "4";
			break;
		case "Friday":
			result = "5";
			break;
		case "Saturday":
			result = "6";
			break;
		case "Sunday":
			result = "7";
			break;
		}
		return result;
	}

	public static bool IsRuYear(int iYear)
	{
		if (iYear % 400 == 0 || (iYear % 4 == 0 && iYear % 100 != 0))
		{
			return true;
		}
		return false;
	}

	public static DateTime ConvertStringToDate(string strInput)
	{
		try
		{
			return DateTime.Parse(strInput);
		}
		catch (Exception)
		{
			return DateTime.Today;
		}
	}

	public static string GetFormatDate(DateTime dtInput)
	{
		string text = dtInput.Year.ToString();
		string text2 = dtInput.Month.ToString();
		string text3 = dtInput.Day.ToString();
		text = text.Substring(2, 2);
		text2 = ((text2.Length == 2) ? text2 : ("0" + text2));
		text3 = ((text3.Length == 2) ? text3 : ("0" + text3));
		return text + text2 + text3;
	}

	public static bool IsLegDate(string strDate)
	{
		try
		{
			if (DateTime.Parse(strDate).CompareTo(DateTime.Parse("1800-1-1")) > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
