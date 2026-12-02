using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Filter;

public sealed class DenyAllFilter : FilterSkeleton
{
	public override FilterDecision Decide(LoggingEvent loggingEvent)
	{
		return FilterDecision.Deny;
	}
}
