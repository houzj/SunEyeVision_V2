using System;

namespace SunEyeVision.SourceCommon.VMUtility;

public class CommonHelper
{
	public static string GetExceptionString(Exception ex, string str = null)
	{
		if (str == null)
		{
			str = string.Empty;
		}
		str = str + ex.Message + "\r\n";
		str = str + ex.StackTrace + "\r\n";
		if (ex.InnerException != null)
		{
			str = GetExceptionString(ex.InnerException, str);
		}
		return str;
	}
}
