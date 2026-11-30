using Apps.BaseLog.Core;

namespace Apps.BaseLog.Appender;

public interface IAppender
{
	string Name { get; set; }

	void Close();

	void DoAppend(LoggingEvent loggingEvent);
}
