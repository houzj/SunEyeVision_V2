using System.IO;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		writer.Write(loggingEvent.LocationInformation.MethodName);
	}
}
