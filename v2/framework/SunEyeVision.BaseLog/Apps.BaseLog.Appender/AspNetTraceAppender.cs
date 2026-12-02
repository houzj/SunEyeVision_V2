using System.Web;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Layout;

namespace SunEyeVision.BaseLog.Appender;

public class AspNetTraceAppender : AppenderSkeleton
{
	private PatternLayout m_category = new PatternLayout("%logger");

	protected override bool RequiresLayout => true;

	public PatternLayout Category
	{
		get
		{
			return m_category;
		}
		set
		{
			m_category = value;
		}
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		if (HttpContext.Current != null && HttpContext.Current.Trace.IsEnabled)
		{
			if (loggingEvent.Level >= Level.Warn)
			{
				HttpContext.Current.Trace.Warn(m_category.Format(loggingEvent), RenderLoggingEvent(loggingEvent));
			}
			else
			{
				HttpContext.Current.Trace.Write(m_category.Format(loggingEvent), RenderLoggingEvent(loggingEvent));
			}
		}
	}
}
