using System;
using System.IO;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal class UtcDatePatternConverter : DatePatternConverter
{
	private static readonly Type declaringType = typeof(UtcDatePatternConverter);

	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		try
		{
			m_dateFormatter.FormatDate(loggingEvent.TimeStamp.ToUniversalTime(), writer);
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Error occurred while converting date.", exception);
		}
	}
}
