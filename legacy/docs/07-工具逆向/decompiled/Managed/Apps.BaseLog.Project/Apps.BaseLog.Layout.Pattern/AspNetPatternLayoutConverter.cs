using System.IO;
using System.Web;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal abstract class AspNetPatternLayoutConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		if (HttpContext.Current == null)
		{
			writer.Write(SystemInfo.NotAvailableText);
		}
		else
		{
			Convert(writer, loggingEvent, HttpContext.Current);
		}
	}

	protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext);
}
