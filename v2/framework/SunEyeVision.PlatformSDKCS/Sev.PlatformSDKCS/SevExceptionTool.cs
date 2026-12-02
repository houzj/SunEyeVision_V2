using System;

namespace SunEyeVision.PlatformSDKCS;

public class SevExceptionTool
{
	public static SevCoreException GetSevException(Exception ex)
	{
		SevCoreException result = null;
		while (ex != null)
		{
			if (ex is SevCoreException)
			{
				result = (SevCoreException)ex;
				break;
			}
			ex = ex.InnerException;
		}
		return result;
	}
}
