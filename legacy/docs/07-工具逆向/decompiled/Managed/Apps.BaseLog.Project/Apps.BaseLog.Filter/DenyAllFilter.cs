using Apps.BaseLog.Core;

namespace Apps.BaseLog.Filter;

public sealed class DenyAllFilter : FilterSkeleton
{
	public override FilterDecision Decide(LoggingEvent loggingEvent)
	{
		return FilterDecision.Deny;
	}
}
