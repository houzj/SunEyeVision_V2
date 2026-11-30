using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog;

public sealed class LogicalThreadContext
{
	private static readonly LogicalThreadContextProperties s_properties = new LogicalThreadContextProperties();

	private static readonly LogicalThreadContextStacks s_stacks = new LogicalThreadContextStacks(s_properties);

	public static LogicalThreadContextProperties Properties => s_properties;

	public static LogicalThreadContextStacks Stacks => s_stacks;

	private LogicalThreadContext()
	{
	}
}
