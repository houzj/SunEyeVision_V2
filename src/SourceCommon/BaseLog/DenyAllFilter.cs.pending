using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Filter;

public sealed class DenyAllFilter : FilterSkeleton
{
	public override FilterDecision Decide(LoggingEvent loggingEvent)
	{
		return FilterDecision.Deny;
	}
}
