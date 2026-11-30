using System.IO;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class IdentityPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		writer.Write(loggingEvent.Identity);
	}
}
