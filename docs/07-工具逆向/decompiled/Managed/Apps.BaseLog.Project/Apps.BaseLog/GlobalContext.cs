using Apps.BaseLog.Util;

namespace Apps.BaseLog;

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
		Properties["Apps.BaseLog:HostName"] = SystemInfo.HostName;
	}
}
