using System.IO;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		writer.Write(loggingEvent.LocationInformation.MethodName);
	}
}
