using System.IO;
using System.Web;
using Apps.BaseLog.Core;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Layout.Pattern;

internal sealed class AspNetCachePatternConverter : AspNetPatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
	{
		if (HttpRuntime.Cache != null)
		{
			if (Option != null)
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache[Option]);
			}
			else
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache.GetEnumerator());
			}
		}
		else
		{
			writer.Write(SystemInfo.NotAvailableText);
		}
	}
}
