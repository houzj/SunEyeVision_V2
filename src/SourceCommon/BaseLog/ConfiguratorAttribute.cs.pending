using System;
using System.Reflection;
using SunEyeVision.SourceCommon.BaseLog.Repository;

namespace SunEyeVision.SourceCommon.BaseLog.Config;

[AttributeUsage(AttributeTargets.Assembly)]
public abstract class ConfiguratorAttribute : Attribute, IComparable
{
	private int m_priority;

	protected ConfiguratorAttribute(int priority)
	{
		m_priority = priority;
	}

	public abstract void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository);

	public int CompareTo(object obj)
	{
		if (this == obj)
		{
			return 0;
		}
		int num = -1;
		if (obj is ConfiguratorAttribute configuratorAttribute)
		{
			num = configuratorAttribute.m_priority.CompareTo(m_priority);
			if (num == 0)
			{
				num = -1;
			}
		}
		return num;
	}
}
