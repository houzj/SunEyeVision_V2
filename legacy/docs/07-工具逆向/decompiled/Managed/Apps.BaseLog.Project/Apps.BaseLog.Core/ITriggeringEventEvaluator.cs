namespace Apps.BaseLog.Core;

public interface ITriggeringEventEvaluator
{
	bool IsTriggeringEvent(LoggingEvent loggingEvent);
}
