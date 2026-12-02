using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Filter;

public interface IFilter : IOptionHandler
{
	IFilter Next { get; set; }

	FilterDecision Decide(LoggingEvent loggingEvent);
}
