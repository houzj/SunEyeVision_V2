using System;
using System.Collections;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class MemoryAppender : AppenderSkeleton
{
	protected ArrayList m_eventsList;

	protected FixFlags m_fixFlags = FixFlags.All;

	[Obsolete("Use Fix property")]
	public virtual bool OnlyFixPartialEventData
	{
		get
		{
			return Fix == FixFlags.Partial;
		}
		set
		{
			if (value)
			{
				Fix = FixFlags.Partial;
			}
			else
			{
				Fix = FixFlags.All;
			}
		}
	}

	public virtual FixFlags Fix
	{
		get
		{
			return m_fixFlags;
		}
		set
		{
			m_fixFlags = value;
		}
	}

	public MemoryAppender()
	{
		m_eventsList = new ArrayList();
	}

	public virtual LoggingEvent[] GetEvents()
	{
		lock (m_eventsList.SyncRoot)
		{
			return (LoggingEvent[])m_eventsList.ToArray(typeof(LoggingEvent));
		}
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		loggingEvent.Fix = Fix;
		lock (m_eventsList.SyncRoot)
		{
			m_eventsList.Add(loggingEvent);
		}
	}

	public virtual void Clear()
	{
		lock (m_eventsList.SyncRoot)
		{
			m_eventsList.Clear();
		}
	}

	public virtual LoggingEvent[] PopAllEvents()
	{
		lock (m_eventsList.SyncRoot)
		{
			LoggingEvent[] result = (LoggingEvent[])m_eventsList.ToArray(typeof(LoggingEvent));
			m_eventsList.Clear();
			return result;
		}
	}
}
