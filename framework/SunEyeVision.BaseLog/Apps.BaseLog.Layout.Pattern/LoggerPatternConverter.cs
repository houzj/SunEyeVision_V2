using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class LoggerPatternConverter : NamedPatternConverter
{
	protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
	{
		return loggingEvent.LoggerName;
	}
}
