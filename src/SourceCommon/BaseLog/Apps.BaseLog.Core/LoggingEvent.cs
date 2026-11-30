using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Principal;
using System.Threading;
using SunEyeVision.SourceCommon.BaseLog.Repository;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Core;

[Serializable]
public class LoggingEvent : ISerializable
{
	private static readonly Type declaringType = typeof(LoggingEvent);

	private LoggingEventData m_data;

	private CompositeProperties m_compositeProperties;

	private PropertiesDictionary m_eventProperties;

	private readonly Type m_callerStackBoundaryDeclaringType;

	private readonly object m_message;

	private readonly Exception m_thrownException;

	private ILoggerRepository m_repository;

	private FixFlags m_fixFlags;

	private bool m_cacheUpdatable = true;

	public const string HostNameProperty = "SunEyeVision.SourceCommon.BaseLog:HostName";

	public const string IdentityProperty = "SunEyeVision.SourceCommon.BaseLog:Identity";

	public const string UserNameProperty = "SunEyeVision.SourceCommon.BaseLog:UserName";

	public static DateTime StartTime => SystemInfo.ProcessStartTime;

	public Level Level => m_data.Level;

	public DateTime TimeStamp => m_data.TimeStamp;

	public string LoggerName => m_data.LoggerName;

	public LocationInfo LocationInformation
	{
		get
		{
			if (m_data.LocationInfo == null && m_cacheUpdatable)
			{
				m_data.LocationInfo = new LocationInfo(m_callerStackBoundaryDeclaringType);
			}
			return m_data.LocationInfo;
		}
	}

	public object MessageObject => m_message;

	public Exception ExceptionObject => m_thrownException;

	public ILoggerRepository Repository => m_repository;

	public string RenderedMessage
	{
		get
		{
			if (m_data.Message == null && m_cacheUpdatable)
			{
				if (m_message == null)
				{
					m_data.Message = "";
				}
				else if (m_message is string)
				{
					m_data.Message = m_message as string;
				}
				else if (m_repository != null)
				{
					m_data.Message = m_repository.RendererMap.FindAndRender(m_message);
				}
				else
				{
					m_data.Message = m_message.ToString();
				}
			}
			return m_data.Message;
		}
	}

	public string ThreadName
	{
		get
		{
			if (m_data.ThreadName == null && m_cacheUpdatable)
			{
				m_data.ThreadName = Thread.CurrentThread.Name;
				if (m_data.ThreadName == null || m_data.ThreadName.Length == 0)
				{
					try
					{
						m_data.ThreadName = SystemInfo.CurrentThreadId.ToString(NumberFormatInfo.InvariantInfo);
					}
					catch (SecurityException)
					{
						LogLog.Debug(declaringType, "Security exception while trying to get current thread ID. Error Ignored. Empty thread name.");
						m_data.ThreadName = Thread.CurrentThread.GetHashCode().ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			return m_data.ThreadName;
		}
	}

	public string UserName
	{
		get
		{
			if (m_data.UserName == null && m_cacheUpdatable)
			{
				try
				{
					WindowsIdentity current = WindowsIdentity.GetCurrent();
					if (current != null && current.Name != null)
					{
						m_data.UserName = current.Name;
					}
					else
					{
						m_data.UserName = "";
					}
				}
				catch (SecurityException)
				{
					LogLog.Debug(declaringType, "Security exception while trying to get current windows identity. Error Ignored. Empty user name.");
					m_data.UserName = "";
				}
			}
			return m_data.UserName;
		}
	}

	public string Identity
	{
		get
		{
			if (m_data.Identity == null && m_cacheUpdatable)
			{
				try
				{
					if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
					{
						m_data.Identity = Thread.CurrentPrincipal.Identity.Name;
					}
					else
					{
						m_data.Identity = "";
					}
				}
				catch (ObjectDisposedException)
				{
					LogLog.Debug(declaringType, "Object disposed exception while trying to get current thread principal. Error Ignored. Empty identity name.");
					m_data.Identity = "";
				}
				catch (SecurityException)
				{
					LogLog.Debug(declaringType, "Security exception while trying to get current thread principal. Error Ignored. Empty identity name.");
					m_data.Identity = "";
				}
			}
			return m_data.Identity;
		}
	}

	public string Domain
	{
		get
		{
			if (m_data.Domain == null && m_cacheUpdatable)
			{
				m_data.Domain = SystemInfo.ApplicationFriendlyName;
			}
			return m_data.Domain;
		}
	}

	public PropertiesDictionary Properties
	{
		get
		{
			if (m_data.Properties != null)
			{
				return m_data.Properties;
			}
			if (m_eventProperties == null)
			{
				m_eventProperties = new PropertiesDictionary();
			}
			return m_eventProperties;
		}
	}

	public FixFlags Fix
	{
		get
		{
			return m_fixFlags;
		}
		set
		{
			FixVolatileData(value);
		}
	}

	public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, string loggerName, Level level, object message, Exception exception)
	{
		m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
		m_message = message;
		m_repository = repository;
		m_thrownException = exception;
		m_data.LoggerName = loggerName;
		m_data.Level = level;
		m_data.TimeStamp = DateTime.Now;
	}

	public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data, FixFlags fixedData)
	{
		m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
		m_repository = repository;
		m_data = data;
		m_fixFlags = fixedData;
	}

	public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data)
		: this(callerStackBoundaryDeclaringType, repository, data, FixFlags.All)
	{
	}

	public LoggingEvent(LoggingEventData data)
		: this(null, null, data)
	{
	}

	protected LoggingEvent(SerializationInfo info, StreamingContext context)
	{
		m_data.LoggerName = info.GetString("LoggerName");
		m_data.Level = (Level)info.GetValue("Level", typeof(Level));
		m_data.Message = info.GetString("Message");
		m_data.ThreadName = info.GetString("ThreadName");
		m_data.TimeStamp = info.GetDateTime("TimeStamp");
		m_data.LocationInfo = (LocationInfo)info.GetValue("LocationInfo", typeof(LocationInfo));
		m_data.UserName = info.GetString("UserName");
		m_data.ExceptionString = info.GetString("ExceptionString");
		m_data.Properties = (PropertiesDictionary)info.GetValue("Properties", typeof(PropertiesDictionary));
		m_data.Domain = info.GetString("Domain");
		m_data.Identity = info.GetString("Identity");
		m_fixFlags = FixFlags.All;
	}

	internal void EnsureRepository(ILoggerRepository repository)
	{
		if (repository != null)
		{
			m_repository = repository;
		}
	}

	public void WriteRenderedMessage(TextWriter writer)
	{
		if (m_data.Message != null)
		{
			writer.Write(m_data.Message);
		}
		else if (m_message != null)
		{
			if (m_message is string)
			{
				writer.Write(m_message as string);
			}
			else if (m_repository != null)
			{
				m_repository.RendererMap.FindAndRender(m_message, writer);
			}
			else
			{
				writer.Write(m_message.ToString());
			}
		}
	}

	[SecurityCritical]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("LoggerName", m_data.LoggerName);
		info.AddValue("Level", m_data.Level);
		info.AddValue("Message", m_data.Message);
		info.AddValue("ThreadName", m_data.ThreadName);
		info.AddValue("TimeStamp", m_data.TimeStamp);
		info.AddValue("LocationInfo", m_data.LocationInfo);
		info.AddValue("UserName", m_data.UserName);
		info.AddValue("ExceptionString", m_data.ExceptionString);
		info.AddValue("Properties", m_data.Properties);
		info.AddValue("Domain", m_data.Domain);
		info.AddValue("Identity", m_data.Identity);
	}

	public LoggingEventData GetLoggingEventData()
	{
		return GetLoggingEventData(FixFlags.Partial);
	}

	public LoggingEventData GetLoggingEventData(FixFlags fixFlags)
	{
		Fix = fixFlags;
		return m_data;
	}

	[Obsolete("Use GetExceptionString instead")]
	public string GetExceptionStrRep()
	{
		return GetExceptionString();
	}

	public string GetExceptionString()
	{
		if (m_data.ExceptionString == null && m_cacheUpdatable)
		{
			if (m_thrownException != null)
			{
				if (m_repository != null)
				{
					m_data.ExceptionString = m_repository.RendererMap.FindAndRender(m_thrownException);
				}
				else
				{
					m_data.ExceptionString = m_thrownException.ToString();
				}
			}
			else
			{
				m_data.ExceptionString = "";
			}
		}
		return m_data.ExceptionString;
	}

	[Obsolete("Use Fix property")]
	public void FixVolatileData()
	{
		Fix = FixFlags.All;
	}

	[Obsolete("Use Fix property")]
	public void FixVolatileData(bool fastButLoose)
	{
		if (fastButLoose)
		{
			Fix = FixFlags.Partial;
		}
		else
		{
			Fix = FixFlags.All;
		}
	}

	protected void FixVolatileData(FixFlags flags)
	{
		object obj = null;
		m_cacheUpdatable = true;
		FixFlags fixFlags = (flags ^ m_fixFlags) & flags;
		if (fixFlags > FixFlags.None)
		{
			if ((fixFlags & FixFlags.Message) != 0)
			{
				obj = RenderedMessage;
				m_fixFlags |= FixFlags.Message;
			}
			if ((fixFlags & FixFlags.ThreadName) != 0)
			{
				obj = ThreadName;
				m_fixFlags |= FixFlags.ThreadName;
			}
			if ((fixFlags & FixFlags.LocationInfo) != 0)
			{
				obj = LocationInformation;
				m_fixFlags |= FixFlags.LocationInfo;
			}
			if ((fixFlags & FixFlags.UserName) != 0)
			{
				obj = UserName;
				m_fixFlags |= FixFlags.UserName;
			}
			if ((fixFlags & FixFlags.Domain) != 0)
			{
				obj = Domain;
				m_fixFlags |= FixFlags.Domain;
			}
			if ((fixFlags & FixFlags.Identity) != 0)
			{
				obj = Identity;
				m_fixFlags |= FixFlags.Identity;
			}
			if ((fixFlags & FixFlags.Exception) != 0)
			{
				obj = GetExceptionString();
				m_fixFlags |= FixFlags.Exception;
			}
			if ((fixFlags & FixFlags.Properties) != 0)
			{
				CacheProperties();
				m_fixFlags |= FixFlags.Properties;
			}
		}
		m_cacheUpdatable = false;
	}

	private void CreateCompositeProperties()
	{
		m_compositeProperties = new CompositeProperties();
		if (m_eventProperties != null)
		{
			m_compositeProperties.Add(m_eventProperties);
		}
		PropertiesDictionary properties = LogicalThreadContext.Properties.GetProperties(create: false);
		if (properties != null)
		{
			m_compositeProperties.Add(properties);
		}
		PropertiesDictionary properties2 = ThreadContext.Properties.GetProperties(create: false);
		if (properties2 != null)
		{
			m_compositeProperties.Add(properties2);
		}
		PropertiesDictionary propertiesDictionary = new PropertiesDictionary();
		propertiesDictionary["SunEyeVision.SourceCommon.BaseLog:UserName"] = UserName;
		propertiesDictionary["SunEyeVision.SourceCommon.BaseLog:Identity"] = Identity;
		m_compositeProperties.Add(propertiesDictionary);
		m_compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
	}

	private void CacheProperties()
	{
		if (m_data.Properties != null || !m_cacheUpdatable)
		{
			return;
		}
		if (m_compositeProperties == null)
		{
			CreateCompositeProperties();
		}
		PropertiesDictionary propertiesDictionary = m_compositeProperties.Flatten();
		PropertiesDictionary propertiesDictionary2 = new PropertiesDictionary();
		foreach (DictionaryEntry item in (IEnumerable)propertiesDictionary)
		{
			if (item.Key is string key)
			{
				object obj = item.Value;
				if (obj is IFixingRequired fixingRequired)
				{
					obj = fixingRequired.GetFixedObject();
				}
				if (obj != null)
				{
					propertiesDictionary2[key] = obj;
				}
			}
		}
		m_data.Properties = propertiesDictionary2;
	}

	public object LookupProperty(string key)
	{
		if (m_data.Properties != null)
		{
			return m_data.Properties[key];
		}
		if (m_compositeProperties == null)
		{
			CreateCompositeProperties();
		}
		return m_compositeProperties[key];
	}

	public PropertiesDictionary GetProperties()
	{
		if (m_data.Properties != null)
		{
			return m_data.Properties;
		}
		if (m_compositeProperties == null)
		{
			CreateCompositeProperties();
		}
		return m_compositeProperties.Flatten();
	}
}
