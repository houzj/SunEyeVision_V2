using System;
using System.IO;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Layout.Pattern;

public abstract class PatternLayoutConverter : PatternConverter
{
	private bool m_ignoresException = true;

	public virtual bool IgnoresException
	{
		get
		{
			return m_ignoresException;
		}
		set
		{
			m_ignoresException = value;
		}
	}

	protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent);

	protected override void Convert(TextWriter writer, object state)
	{
		if (state is LoggingEvent loggingEvent)
		{
			Convert(writer, loggingEvent);
			return;
		}
		throw new ArgumentException("state must be of type [" + typeof(LoggingEvent).FullName + "]", "state");
	}
}
