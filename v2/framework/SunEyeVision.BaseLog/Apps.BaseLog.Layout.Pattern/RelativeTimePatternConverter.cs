using System;
using System.Globalization;
using System.IO;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class RelativeTimePatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		writer.Write(TimeDifferenceInMillis(LoggingEvent.StartTime, loggingEvent.TimeStamp).ToString(NumberFormatInfo.InvariantInfo));
	}

	private static long TimeDifferenceInMillis(DateTime start, DateTime end)
	{
		return (long)(end.ToUniversalTime() - start.ToUniversalTime()).TotalMilliseconds;
	}
}
