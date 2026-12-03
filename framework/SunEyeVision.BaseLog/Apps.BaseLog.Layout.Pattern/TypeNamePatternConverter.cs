using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class TypeNamePatternConverter : NamedPatternConverter
{
	protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
	{
		return loggingEvent.LocationInformation.ClassName;
	}
}
