using System;
using System.Security;
using System.Threading;

namespace SunEyeVision.BaseLog.Util;

public sealed class LogicalThreadContextProperties : ContextPropertiesBase
{
	private const string c_SlotName = "SunEyeVision.BaseLog.Util.LogicalThreadContextProperties";

	private bool m_disabled;

	private static readonly Type declaringType = typeof(LogicalThreadContextProperties);

	public override object this[string key]
	{
		get
		{
			return GetProperties(create: false)?[key];
		}
		set
		{
			SetCallContextData(new PropertiesDictionary(GetProperties(create: true)) { [key] = value });
		}
	}

	internal LogicalThreadContextProperties()
	{
	}

	public void Remove(string key)
	{
		PropertiesDictionary properties = GetProperties(create: false);
		if (properties != null)
		{
			PropertiesDictionary propertiesDictionary = new PropertiesDictionary(properties);
			propertiesDictionary.Remove(key);
			SetCallContextData(propertiesDictionary);
		}
	}

	public void Clear()
	{
		if (GetProperties(create: false) != null)
		{
			SetCallContextData(new PropertiesDictionary());
		}
	}

	internal PropertiesDictionary GetProperties(bool create)
	{
		if (!m_disabled)
		{
			try
			{
				PropertiesDictionary propertiesDictionary = GetCallContextData();
				if ((propertiesDictionary == null) & create)
				{
					propertiesDictionary = new PropertiesDictionary();
					SetCallContextData(propertiesDictionary);
				}
				return propertiesDictionary;
			}
			catch (SecurityException exception)
			{
				m_disabled = true;
				LogLog.Warn(declaringType, "SecurityException while accessing CallContext. Disabling LogicalThreadContextProperties", exception);
			}
		}
		if (create)
		{
			return new PropertiesDictionary();
		}
		return null;
	}

	// .NET Core 起不再提供 System.Runtime.Remoting.Messaging.CallContext，
	// 用 AsyncLocal 承接同一语义（逻辑线程内流动、跨 await 保持）。
	private static readonly AsyncLocal<PropertiesDictionary> s_slot = new();

	private static PropertiesDictionary GetCallContextData()
	{
		return s_slot.Value;
	}

	private static void SetCallContextData(PropertiesDictionary properties)
	{
		s_slot.Value = properties;
	}
}
