using System;
using System.Reflection;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Repository;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Config;

[Serializable]
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class SecurityContextProviderAttribute : ConfiguratorAttribute
{
	private Type m_providerType;

	private static readonly Type declaringType = typeof(SecurityContextProviderAttribute);

	public Type ProviderType
	{
		get
		{
			return m_providerType;
		}
		set
		{
			m_providerType = value;
		}
	}

	public SecurityContextProviderAttribute(Type providerType)
		: base(100)
	{
		m_providerType = providerType;
	}

	public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
	{
		if (m_providerType == null)
		{
			LogLog.Error(declaringType, "Attribute specified on assembly [" + sourceAssembly.FullName + "] with null ProviderType.");
			return;
		}
		LogLog.Debug(declaringType, "Creating provider of type [" + m_providerType.FullName + "]");
		if (!(Activator.CreateInstance(m_providerType) is SecurityContextProvider defaultProvider))
		{
			LogLog.Error(declaringType, "Failed to create SecurityContextProvider instance of type [" + m_providerType.Name + "].");
		}
		else
		{
			SecurityContextProvider.DefaultProvider = defaultProvider;
		}
	}
}
