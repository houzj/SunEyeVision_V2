using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;

internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		writer.Write(loggingEvent.LocationInformation.MethodName);
	}
}
