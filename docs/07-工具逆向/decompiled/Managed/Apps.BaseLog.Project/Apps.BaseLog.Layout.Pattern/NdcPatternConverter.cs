using System.IO;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class NdcPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty("NDC"));
	}
}
