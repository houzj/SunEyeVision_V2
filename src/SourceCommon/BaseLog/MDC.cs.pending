namespace SunEyeVision.SourceCommon.BaseLog;

public sealed class MDC
{
	private MDC()
	{
	}

	public static string Get(string key)
	{
		return ThreadContext.Properties[key]?.ToString();
	}

	public static void Set(string key, string value)
	{
		ThreadContext.Properties[key] = value;
	}

	public static void Remove(string key)
	{
		ThreadContext.Properties.Remove(key);
	}

	public static void Clear()
	{
		ThreadContext.Properties.Clear();
	}
}
