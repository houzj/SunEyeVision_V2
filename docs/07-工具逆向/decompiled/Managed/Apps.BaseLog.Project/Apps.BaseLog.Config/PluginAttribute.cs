using System;
using Apps.BaseLog.Core;
using Apps.BaseLog.Plugin;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Config;

[Serializable]
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class PluginAttribute : Attribute, IPluginFactory
{
	private string m_typeName;

	private Type m_type;

	public Type Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public string TypeName
	{
		get
		{
			return m_typeName;
		}
		set
		{
			m_typeName = value;
		}
	}

	public PluginAttribute(string typeName)
	{
		m_typeName = typeName;
	}

	public PluginAttribute(Type type)
	{
		m_type = type;
	}

	public IPlugin CreatePlugin()
	{
		Type type = m_type;
		if (m_type == null)
		{
			type = SystemInfo.GetTypeFromString(m_typeName, throwOnError: true, ignoreCase: true);
		}
		if (!typeof(IPlugin).IsAssignableFrom(type))
		{
			throw new LogException("Plugin type [" + type.FullName + "] does not implement the Apps.BaseLog.IPlugin interface");
		}
		return (IPlugin)Activator.CreateInstance(type);
	}

	public override string ToString()
	{
		if (m_type != null)
		{
			return "PluginAttribute[Type=" + m_type.FullName + "]";
		}
		return "PluginAttribute[Type=" + m_typeName + "]";
	}
}
