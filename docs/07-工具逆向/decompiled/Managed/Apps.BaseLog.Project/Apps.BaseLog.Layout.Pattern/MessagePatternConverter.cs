using System.IO;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class MessagePatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		loggingEvent.WriteRenderedMessage(writer);
	}
}
