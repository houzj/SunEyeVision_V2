using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class VmExceptionTool
{
	public static VmException GetVmException(Exception ex)
	{
		VmException result = null;
		while (ex != null)
		{
			if (ex is VmException)
			{
				result = (VmException)ex;
				break;
			}
			ex = ex.InnerException;
		}
		return result;
	}
}
