using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class LoggerPatternConverter : NamedPatternConverter
{
	protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
	{
		return loggingEvent.LoggerName;
	}
}
