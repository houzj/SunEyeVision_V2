using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public interface IAppender
{
	string Name { get; set; }

	void Close();

	void DoAppend(LoggingEvent loggingEvent);
}
