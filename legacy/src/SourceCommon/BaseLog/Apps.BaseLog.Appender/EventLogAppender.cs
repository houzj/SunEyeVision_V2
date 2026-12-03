using System;
using System.Diagnostics;
using System.Security;
using System.Threading;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class EventLogAppender : AppenderSkeleton
{
	public class Level2EventLogEntryType : LevelMappingEntry
	{
		private EventLogEntryType m_entryType;

		public EventLogEntryType EventLogEntryType
		{
			get
			{
				return m_entryType;
			}
			set
			{
				m_entryType = value;
			}
		}
	}

	private string m_logName;

	private string m_applicationName;

	private string m_machineName;

	private LevelMapping m_levelMapping = new LevelMapping();

	private SunEyeVision.SourceCommon.BaseLog.Core.SecurityContext m_securityContext;

	private int m_eventId;

	private short m_category;

	private static readonly Type declaringType = typeof(EventLogAppender);

	private static readonly int MAX_EVENTLOG_MESSAGE_SIZE_DEFAULT = 32766;

	private static readonly int MAX_EVENTLOG_MESSAGE_SIZE_VISTA_OR_NEWER = 31837;

	private static readonly int MAX_EVENTLOG_MESSAGE_SIZE = GetMaxEventLogMessageSize();

	public string LogName
	{
		get
		{
			return m_logName;
		}
		set
		{
			m_logName = value;
		}
	}

	public string ApplicationName
	{
		get
		{
			return m_applicationName;
		}
		set
		{
			m_applicationName = value;
		}
	}

	public string MachineName
	{
		get
		{
			return m_machineName;
		}
		set
		{
		}
	}

	public SunEyeVision.SourceCommon.BaseLog.Core.SecurityContext SecurityContext
	{
		get
		{
			return m_securityContext;
		}
		set
		{
			m_securityContext = value;
		}
	}

	public int EventId
	{
		get
		{
			return m_eventId;
		}
		set
		{
			m_eventId = value;
		}
	}

	public short Category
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

	public EventLogAppender()
	{
		m_applicationName = Thread.GetDomain().FriendlyName;
		m_logName = "Application";
		m_machineName = ".";
	}

	[Obsolete("Instead use the default constructor and set the Layout property")]
	public EventLogAppender(ILayout layout)
		: this()
	{
		Layout = layout;
	}

	public void AddMapping(Level2EventLogEntryType mapping)
	{
		m_levelMapping.Add(mapping);
	}

	public override void ActivateOptions()
	{
		try
		{
			base.ActivateOptions();
			if (m_securityContext == null)
			{
				m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			bool flag = false;
			string text = null;
			using (SecurityContext.Impersonate(this))
			{
				flag = EventLog.SourceExists(m_applicationName);
				if (flag)
				{
					text = EventLog.LogNameFromSourceName(m_applicationName, m_machineName);
				}
			}
			if (flag && text != m_logName)
			{
				LogLog.Debug(declaringType, "Changing event source [" + m_applicationName + "] from log [" + text + "] to log [" + m_logName + "]");
			}
			else if (!flag)
			{
				LogLog.Debug(declaringType, "Creating event source Source [" + m_applicationName + "] in log " + m_logName + "]");
			}
			string text2 = null;
			using (SecurityContext.Impersonate(this))
			{
				if (flag && text != m_logName)
				{
					EventLog.DeleteEventSource(m_applicationName, m_machineName);
					CreateEventSource(m_applicationName, m_logName, m_machineName);
					text2 = EventLog.LogNameFromSourceName(m_applicationName, m_machineName);
				}
				else if (!flag)
				{
					CreateEventSource(m_applicationName, m_logName, m_machineName);
					text2 = EventLog.LogNameFromSourceName(m_applicationName, m_machineName);
				}
			}
			m_levelMapping.ActivateOptions();
			LogLog.Debug(declaringType, "Source [" + m_applicationName + "] is registered to log [" + text2 + "]");
		}
		catch (SecurityException e)
		{
			ErrorHandler.Error("Caught a SecurityException trying to access the EventLog.  Most likely the event source " + m_applicationName + " doesn't exist and must be created by a local administrator.  Will disable EventLogAppender.  See http://logging.apache.org/log4net/release/faq.html#trouble-EventLog", e);
			Threshold = Level.Off;
		}
	}

	private static void CreateEventSource(string source, string logName, string machineName)
	{
		EventLog.CreateEventSource(new EventSourceCreationData(source, logName)
		{
			MachineName = machineName
		});
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		int eventID = m_eventId;
		object obj = loggingEvent.LookupProperty("EventID");
		if (obj != null)
		{
			if (obj is int)
			{
				eventID = (int)obj;
			}
			else
			{
				string text = obj as string;
				if (text == null)
				{
					text = obj.ToString();
				}
				if (text != null && text.Length > 0)
				{
					if (SystemInfo.TryParse(text, out int val))
					{
						eventID = val;
					}
					else
					{
						ErrorHandler.Error("Unable to parse event ID property [" + text + "].");
					}
				}
			}
		}
		short category = m_category;
		object obj2 = loggingEvent.LookupProperty("Category");
		if (obj2 != null)
		{
			if (obj2 is short)
			{
				category = (short)obj2;
			}
			else
			{
				string text2 = obj2 as string;
				if (text2 == null)
				{
					text2 = obj2.ToString();
				}
				if (text2 != null && text2.Length > 0)
				{
					if (SystemInfo.TryParse(text2, out short val2))
					{
						category = val2;
					}
					else
					{
						ErrorHandler.Error("Unable to parse event category property [" + text2 + "].");
					}
				}
			}
		}
		try
		{
			string text3 = RenderLoggingEvent(loggingEvent);
			if (text3.Length > MAX_EVENTLOG_MESSAGE_SIZE)
			{
				text3 = text3.Substring(0, MAX_EVENTLOG_MESSAGE_SIZE);
			}
			EventLogEntryType entryType = GetEntryType(loggingEvent.Level);
			using (SecurityContext.Impersonate(this))
			{
				EventLog.WriteEntry(m_applicationName, text3, entryType, eventID, category);
			}
		}
		catch (Exception e)
		{
			ErrorHandler.Error("Unable to write to event log [" + m_logName + "] using source [" + m_applicationName + "]", e);
		}
	}

	protected virtual EventLogEntryType GetEntryType(Level level)
	{
		if (m_levelMapping.Lookup(level) is Level2EventLogEntryType level2EventLogEntryType)
		{
			return level2EventLogEntryType.EventLogEntryType;
		}
		if (level >= Level.Error)
		{
			return EventLogEntryType.Error;
		}
		if (level == Level.Warn)
		{
			return EventLogEntryType.Warning;
		}
		return EventLogEntryType.Information;
	}

	private static int GetMaxEventLogMessageSize()
	{
		if (Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.Major >= 6)
		{
			return MAX_EVENTLOG_MESSAGE_SIZE_VISTA_OR_NEWER;
		}
		return MAX_EVENTLOG_MESSAGE_SIZE_DEFAULT;
	}
}
