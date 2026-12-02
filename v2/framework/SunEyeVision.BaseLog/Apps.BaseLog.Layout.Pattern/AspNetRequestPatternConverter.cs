using System.IO;
using System.Web;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class AspNetRequestPatternConverter : AspNetPatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
	{
		HttpRequest httpRequest = null;
		try
		{
			httpRequest = httpContext.Request;
		}
		catch (HttpException)
		{
		}
		if (httpRequest != null)
		{
			if (Option != null)
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params[Option]);
			}
			else
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params);
			}
		}
		else
		{
			writer.Write(SystemInfo.NotAvailableText);
		}
	}
}
