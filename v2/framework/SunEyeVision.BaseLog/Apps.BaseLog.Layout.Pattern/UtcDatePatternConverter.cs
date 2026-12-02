using System;
using System.IO;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Layout.Pattern;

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
