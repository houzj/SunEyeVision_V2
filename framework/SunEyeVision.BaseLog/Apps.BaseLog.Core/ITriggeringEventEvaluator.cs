namespace SunEyeVision.BaseLog.Core;

public interface ITriggeringEventEvaluator
{
	bool IsTriggeringEvent(LoggingEvent loggingEvent);
}
