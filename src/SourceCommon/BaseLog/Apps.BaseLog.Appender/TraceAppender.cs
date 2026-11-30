#define TRACE
using System;
using System.Diagnostics;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class TraceAppender : AppenderSkeleton
{
	private bool m_immediateFlush = true;

	private PatternLayout m_category = new PatternLayout("%logger");

	public bool ImmediateFlush
	{
		get
		{
			return m_immediateFlush;
		}
		set
		{
			m_immediateFlush = value;
		}
	}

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

	protected override bool RequiresLayout => true;

	public TraceAppender()
	{
	}

	[Obsolete("Instead use the default constructor and set the Layout property")]
	public TraceAppender(ILayout layout)
	{
		Layout = layout;
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		Trace.Write(RenderLoggingEvent(loggingEvent), m_category.Format(loggingEvent));
		if (m_immediateFlush)
		{
			Trace.Flush();
		}
	}
}
