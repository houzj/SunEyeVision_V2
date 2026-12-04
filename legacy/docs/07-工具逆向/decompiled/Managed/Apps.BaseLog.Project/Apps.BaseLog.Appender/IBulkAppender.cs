using Apps.BaseLog.Core;

namespace Apps.BaseLog.Appender;

public interface IBulkAppender : IAppender
{
	void DoAppend(LoggingEvent[] loggingEvents);
}
