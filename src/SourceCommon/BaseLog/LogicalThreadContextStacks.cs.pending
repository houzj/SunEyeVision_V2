using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class LogicalThreadContextStacks
{
	private readonly LogicalThreadContextProperties m_properties;

	private static readonly Type declaringType = typeof(LogicalThreadContextStacks);

	public LogicalThreadContextStack this[string key]
	{
		get
		{
			LogicalThreadContextStack logicalThreadContextStack = null;
			object obj = m_properties[key];
			if (obj == null)
			{
				logicalThreadContextStack = new LogicalThreadContextStack(key, registerNew);
				m_properties[key] = logicalThreadContextStack;
			}
			else
			{
				logicalThreadContextStack = obj as LogicalThreadContextStack;
				if (logicalThreadContextStack == null)
				{
					string text = SystemInfo.NullText;
					try
					{
						text = obj.ToString();
					}
					catch
					{
					}
					LogLog.Error(declaringType, "ThreadContextStacks: Request for stack named [" + key + "] failed because a property with the same name exists which is a [" + obj.GetType().Name + "] with value [" + text + "]");
					logicalThreadContextStack = new LogicalThreadContextStack(key, registerNew);
				}
			}
			return logicalThreadContextStack;
		}
	}

	internal LogicalThreadContextStacks(LogicalThreadContextProperties properties)
	{
		m_properties = properties;
	}

	private void registerNew(string stackName, LogicalThreadContextStack stack)
	{
		m_properties[stackName] = stack;
	}
}
