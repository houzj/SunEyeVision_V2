using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog;

public sealed class ThreadContext
{
	private static readonly ThreadContextProperties s_properties = new ThreadContextProperties();

	private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(s_properties);

	public static ThreadContextProperties Properties => s_properties;

	public static ThreadContextStacks Stacks => s_stacks;

	private ThreadContext()
	{
	}
}
