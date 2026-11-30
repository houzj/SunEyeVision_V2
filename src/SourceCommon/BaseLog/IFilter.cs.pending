using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Filter;

public interface IFilter : IOptionHandler
{
	IFilter Next { get; set; }

	FilterDecision Decide(LoggingEvent loggingEvent);
}
