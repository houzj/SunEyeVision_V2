using System;
using System.Net;
using System.Text;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class RemoteSyslogAppender : UdpAppender
{
	public enum SyslogSeverity
	{
		Emergency,
		Alert,
		Critical,
		Error,
		Warning,
		Notice,
		Informational,
		Debug
	}

	public enum SyslogFacility
	{
		Kernel,
		User,
		Mail,
		Daemons,
		Authorization,
		Syslog,
		Printer,
		News,
		Uucp,
		Clock,
		Authorization2,
		Ftp,
		Ntp,
		Audit,
		Alert,
		Clock2,
		Local0,
		Local1,
		Local2,
		Local3,
		Local4,
		Local5,
		Local6,
		Local7
	}

	public class LevelSeverity : LevelMappingEntry
	{
		private SyslogSeverity m_severity;

		public SyslogSeverity Severity
		{
			get
			{
				return m_severity;
			}
			set
			{
				m_severity = value;
			}
		}
	}

	private const int DefaultSyslogPort = 514;

	private SyslogFacility m_facility = SyslogFacility.User;

	private PatternLayout m_identity;

	private LevelMapping m_levelMapping = new LevelMapping();

	private const int c_renderBufferSize = 256;

	private const int c_renderBufferMaxCapacity = 1024;

	public PatternLayout Identity
	{
		get
		{
			return m_identity;
		}
		set
		{
			m_identity = value;
		}
	}

	public SyslogFacility Facility
	{
		get
		{
			return m_facility;
		}
		set
		{
			m_facility = value;
		}
	}

	public RemoteSyslogAppender()
	{
		RemotePort = 514;
		RemoteAddress = IPAddress.Parse("127.0.0.1");
		Encoding = Encoding.ASCII;
	}

	public void AddMapping(LevelSeverity mapping)
	{
		m_levelMapping.Add(mapping);
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		try
		{
			int value = GeneratePriority(m_facility, GetSeverity(loggingEvent.Level));
			string value2 = ((m_identity == null) ? loggingEvent.Domain : m_identity.Format(loggingEvent));
			string text = RenderLoggingEvent(loggingEvent);
			int i = 0;
			StringBuilder stringBuilder = new StringBuilder();
			while (i < text.Length)
			{
				stringBuilder.Length = 0;
				stringBuilder.Append('<');
				stringBuilder.Append(value);
				stringBuilder.Append('>');
				stringBuilder.Append(value2);
				stringBuilder.Append(": ");
				for (; i < text.Length; i++)
				{
					char c = text[i];
					if (c >= ' ' && c <= '~')
					{
						stringBuilder.Append(c);
					}
					else if (c == '\r' || c == '\n')
					{
						if (text.Length > i + 1 && (text[i + 1] == '\r' || text[i + 1] == '\n'))
						{
							i++;
						}
						i++;
						break;
					}
				}
				byte[] bytes = Encoding.GetBytes(stringBuilder.ToString());
				Client.Send(bytes, bytes.Length, RemoteEndPoint);
			}
		}
		catch (Exception e)
		{
			ErrorHandler.Error("Unable to send logging event to remote syslog " + RemoteAddress.ToString() + " on port " + RemotePort + ".", e, ErrorCode.WriteFailure);
		}
	}

	public override void ActivateOptions()
	{
		base.ActivateOptions();
		m_levelMapping.ActivateOptions();
	}

	protected virtual SyslogSeverity GetSeverity(Level level)
	{
		if (m_levelMapping.Lookup(level) is LevelSeverity levelSeverity)
		{
			return levelSeverity.Severity;
		}
		if (level >= Level.Alert)
		{
			return SyslogSeverity.Alert;
		}
		if (level >= Level.Critical)
		{
			return SyslogSeverity.Critical;
		}
		if (level >= Level.Error)
		{
			return SyslogSeverity.Error;
		}
		if (level >= Level.Warn)
		{
			return SyslogSeverity.Warning;
		}
		if (level >= Level.Notice)
		{
			return SyslogSeverity.Notice;
		}
		if (level >= Level.Info)
		{
			return SyslogSeverity.Informational;
		}
		return SyslogSeverity.Debug;
	}

	public static int GeneratePriority(SyslogFacility facility, SyslogSeverity severity)
	{
		if (facility < SyslogFacility.Kernel || facility > SyslogFacility.Local7)
		{
			throw new ArgumentException("SyslogFacility out of range", "facility");
		}
		if (severity < SyslogSeverity.Emergency || severity > SyslogSeverity.Debug)
		{
			throw new ArgumentException("SyslogSeverity out of range", "severity");
		}
		return (int)((int)facility * 8 + severity);
	}
}
