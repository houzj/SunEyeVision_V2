using System;
using System.Globalization;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.DateFormatter;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;

internal class DatePatternConverter : PatternLayoutConverter, IOptionHandler
{
	protected IDateFormatter m_dateFormatter;

	private static readonly Type declaringType = typeof(DatePatternConverter);

	public void ActivateOptions()
	{
		string text = Option;
		if (text == null)
		{
			text = "ISO8601";
		}
		if (string.Compare(text, "ISO8601", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			m_dateFormatter = new Iso8601DateFormatter();
			return;
		}
		if (string.Compare(text, "ABSOLUTE", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			m_dateFormatter = new AbsoluteTimeDateFormatter();
			return;
		}
		if (string.Compare(text, "DATE", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			m_dateFormatter = new DateTimeDateFormatter();
			return;
		}
		try
		{
			m_dateFormatter = new SimpleDateFormatter(text);
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Could not instantiate SimpleDateFormatter with [" + text + "]", exception);
			m_dateFormatter = new Iso8601DateFormatter();
		}
	}

	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		try
		{
			m_dateFormatter.FormatDate(loggingEvent.TimeStamp, writer);
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Error occurred while converting date.", exception);
		}
	}
}
