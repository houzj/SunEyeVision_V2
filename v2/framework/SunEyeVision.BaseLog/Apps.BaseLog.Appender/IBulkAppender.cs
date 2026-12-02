using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Appender;

public interface IBulkAppender : IAppender
{
	void DoAppend(LoggingEvent[] loggingEvents);
}
