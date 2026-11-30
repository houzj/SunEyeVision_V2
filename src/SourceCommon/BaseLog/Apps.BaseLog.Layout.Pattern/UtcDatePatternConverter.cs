using System;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;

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
