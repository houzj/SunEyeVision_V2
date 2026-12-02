using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Appender;

public interface IAppender
{
	string Name { get; set; }

	void Close();

	void DoAppend(LoggingEvent loggingEvent);
}
