using System.IO;
using System.Web;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class AspNetContextPatternConverter : AspNetPatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
	{
		if (Option != null)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items[Option]);
		}
		else
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items);
		}
	}
}
