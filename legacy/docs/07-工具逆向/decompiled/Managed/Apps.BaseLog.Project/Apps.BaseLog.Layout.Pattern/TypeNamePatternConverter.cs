using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class TypeNamePatternConverter : NamedPatternConverter
{
	protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
	{
		return loggingEvent.LocationInformation.ClassName;
	}
}
