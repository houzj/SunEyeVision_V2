using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;

internal sealed class TypeNamePatternConverter : NamedPatternConverter
{
	protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
	{
		return loggingEvent.LocationInformation.ClassName;
	}
}
