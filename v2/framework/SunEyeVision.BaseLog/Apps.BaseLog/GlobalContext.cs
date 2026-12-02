using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog;

public sealed class GlobalContext
{
	private static readonly GlobalContextProperties s_properties;

	public static GlobalContextProperties Properties => s_properties;

	private GlobalContext()
	{
	}

	static GlobalContext()
	{
		s_properties = new GlobalContextProperties();
		Properties["SunEyeVision.BaseLog:HostName"] = SystemInfo.HostName;
	}
}
