using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog;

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
		Properties["SunEyeVision.SourceCommon.BaseLog:HostName"] = SystemInfo.HostName;
	}
}
