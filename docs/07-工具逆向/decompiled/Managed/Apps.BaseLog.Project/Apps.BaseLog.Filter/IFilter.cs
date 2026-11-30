using Apps.BaseLog.Core;

namespace Apps.BaseLog.Filter;

public interface IFilter : IOptionHandler
{
	IFilter Next { get; set; }

	FilterDecision Decide(LoggingEvent loggingEvent);
}
