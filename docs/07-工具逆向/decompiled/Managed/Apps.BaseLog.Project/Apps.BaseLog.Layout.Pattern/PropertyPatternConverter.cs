using System.IO;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class PropertyPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		if (Option != null)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty(Option));
		}
		else
		{
			PatternConverter.WriteDictionary(writer, loggingEvent.Repository, loggingEvent.GetProperties());
		}
	}
}
