using System;
using System.Collections;
using System.IO;
using System.Reflection;
using SunEyeVision.SourceCommon.BaseLog.Config;
using SunEyeVision.SourceCommon.BaseLog.Plugin;
using SunEyeVision.SourceCommon.BaseLog.Repository;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Core;

public class DefaultRepositorySelector : IRepositorySelector
{
	private static readonly Type declaringType = typeof(DefaultRepositorySelector);

	private const string DefaultRepositoryName = "SunEyeVision.SourceCommon.BaseLog-default-repository";

	private readonly Hashtable m_name2repositoryMap = new Hashtable();

	private readonly Hashtable m_assembly2repositoryMap = new Hashtable();

	private readonly Hashtable m_alias2repositoryMap = new Hashtable();

	private readonly Type m_defaultRepositoryType;

	public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
	{
		add
		{
			m_loggerRepositoryCreatedEvent += value;
		}
		remove
		{
			m_loggerRepositoryCreatedEvent -= value;
		}
	}

	private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

	public DefaultRepositorySelector(Type defaultRepositoryType)
	{
		if (defaultRepositoryType == null)
		{
			throw new ArgumentNullException("defaultRepositoryType");
		}
		if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
		{
			throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, string.Concat("Parameter: defaultRepositoryType, Value: [", defaultRepositoryType, "] out of range. Argument must implement the ILoggerRepository interface"));
		}
		m_defaultRepositoryType = defaultRepositoryType;
		LogLog.Debug(declaringType, string.Concat("defaultRepositoryType [", m_defaultRepositoryType, "]"));
	}

	public ILoggerRepository GetRepository(Assembly repositoryAssembly)
	{
		if (repositoryAssembly == null)
		{
			throw new ArgumentNullException("repositoryAssembly");
		}
		return CreateRepository(repositoryAssembly, m_defaultRepositoryType);
	}

	public ILoggerRepository GetRepository(string repositoryName)
	{
		if (repositoryName == null)
		{
			throw new ArgumentNullException("repositoryName");
		}
		lock (this)
		{
			return (m_name2repositoryMap[repositoryName] as ILoggerRepository) ?? throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
		}
	}

	public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
	{
		return CreateRepository(repositoryAssembly, repositoryType, "SunEyeVision.SourceCommon.BaseLog-default-repository", readAssemblyAttributes: true);
	}

	public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType, string repositoryName, bool readAssemblyAttributes)
	{
		if (repositoryAssembly == null)
		{
			throw new ArgumentNullException("repositoryAssembly");
		}
		if (repositoryType == null)
		{
			repositoryType = m_defaultRepositoryType;
		}
		lock (this)
		{
			ILoggerRepository loggerRepository = m_assembly2repositoryMap[repositoryAssembly] as ILoggerRepository;
			if (loggerRepository == null)
			{
				LogLog.Debug(declaringType, string.Concat("Creating repository for assembly [", repositoryAssembly, "]"));
				string repositoryName2 = repositoryName;
				Type repositoryType2 = repositoryType;
				if (readAssemblyAttributes)
				{
					GetInfoForAssembly(repositoryAssembly, ref repositoryName2, ref repositoryType2);
				}
				LogLog.Debug(declaringType, string.Concat("Assembly [", repositoryAssembly, "] using repository [", repositoryName2, "] and repository type [", repositoryType2, "]"));
				loggerRepository = m_name2repositoryMap[repositoryName2] as ILoggerRepository;
				if (loggerRepository == null)
				{
					loggerRepository = CreateRepository(repositoryName2, repositoryType2);
					if (readAssemblyAttributes)
					{
						try
						{
							LoadAliases(repositoryAssembly, loggerRepository);
							LoadPlugins(repositoryAssembly, loggerRepository);
							ConfigureRepository(repositoryAssembly, loggerRepository);
						}
						catch (Exception exception)
						{
							LogLog.Error(declaringType, "Failed to configure repository [" + repositoryName2 + "] from assembly attributes.", exception);
						}
					}
				}
				else
				{
					LogLog.Debug(declaringType, "repository [" + repositoryName2 + "] already exists, using repository type [" + loggerRepository.GetType().FullName + "]");
					if (readAssemblyAttributes)
					{
						try
						{
							LoadPlugins(repositoryAssembly, loggerRepository);
						}
						catch (Exception exception2)
						{
							LogLog.Error(declaringType, "Failed to configure repository [" + repositoryName2 + "] from assembly attributes.", exception2);
						}
					}
				}
				m_assembly2repositoryMap[repositoryAssembly] = loggerRepository;
			}
			return loggerRepository;
		}
	}

	public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
	{
		if (repositoryName == null)
		{
			throw new ArgumentNullException("repositoryName");
		}
		if (repositoryType == null)
		{
			repositoryType = m_defaultRepositoryType;
		}
		lock (this)
		{
			ILoggerRepository loggerRepository = null;
			loggerRepository = m_name2repositoryMap[repositoryName] as ILoggerRepository;
			if (loggerRepository != null)
			{
				throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
			}
			if (m_alias2repositoryMap[repositoryName] is ILoggerRepository loggerRepository2)
			{
				if (loggerRepository2.GetType() == repositoryType)
				{
					LogLog.Debug(declaringType, "Aliasing repository [" + repositoryName + "] to existing repository [" + loggerRepository2.Name + "]");
					loggerRepository = loggerRepository2;
					m_name2repositoryMap[repositoryName] = loggerRepository;
				}
				else
				{
					LogLog.Error(declaringType, "Failed to alias repository [" + repositoryName + "] to existing repository [" + loggerRepository2.Name + "]. Requested repository type [" + repositoryType.FullName + "] is not compatible with existing type [" + loggerRepository2.GetType().FullName + "]");
				}
			}
			if (loggerRepository == null)
			{
				LogLog.Debug(declaringType, string.Concat("Creating repository [", repositoryName, "] using type [", repositoryType, "]"));
				loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
				loggerRepository.Name = repositoryName;
				m_name2repositoryMap[repositoryName] = loggerRepository;
				OnLoggerRepositoryCreatedEvent(loggerRepository);
			}
			return loggerRepository;
		}
	}

	public bool ExistsRepository(string repositoryName)
	{
		lock (this)
		{
			return m_name2repositoryMap.ContainsKey(repositoryName);
		}
	}

	public ILoggerRepository[] GetAllRepositories()
	{
		lock (this)
		{
			ICollection values = m_name2repositoryMap.Values;
			ILoggerRepository[] array = new ILoggerRepository[values.Count];
			values.CopyTo(array, 0);
			return array;
		}
	}

	public void AliasRepository(string repositoryAlias, ILoggerRepository repositoryTarget)
	{
		if (repositoryAlias == null)
		{
			throw new ArgumentNullException("repositoryAlias");
		}
		if (repositoryTarget == null)
		{
			throw new ArgumentNullException("repositoryTarget");
		}
		lock (this)
		{
			if (m_alias2repositoryMap.Contains(repositoryAlias))
			{
				if (repositoryTarget != (ILoggerRepository)m_alias2repositoryMap[repositoryAlias])
				{
					throw new InvalidOperationException("Repository [" + repositoryAlias + "] is already aliased to repository [" + ((ILoggerRepository)m_alias2repositoryMap[repositoryAlias]).Name + "]. Aliases cannot be redefined.");
				}
			}
			else if (m_name2repositoryMap.Contains(repositoryAlias))
			{
				if (repositoryTarget != (ILoggerRepository)m_name2repositoryMap[repositoryAlias])
				{
					throw new InvalidOperationException("Repository [" + repositoryAlias + "] already exists and cannot be aliased to repository [" + repositoryTarget.Name + "].");
				}
			}
			else
			{
				m_alias2repositoryMap[repositoryAlias] = repositoryTarget;
			}
		}
	}

	protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
	{
		m_loggerRepositoryCreatedEvent?.Invoke(this, new LoggerRepositoryCreationEventArgs(repository));
	}

	private void GetInfoForAssembly(Assembly assembly, ref string repositoryName, ref Type repositoryType)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		try
		{
			LogLog.Debug(declaringType, "Assembly [" + assembly.FullName + "] Loaded From [" + SystemInfo.AssemblyLocationInfo(assembly) + "]");
		}
		catch
		{
		}
		try
		{
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(RepositoryAttribute), inherit: false);
			object[] array = customAttributes;
			if (array == null || array.Length == 0)
			{
				LogLog.Debug(declaringType, string.Concat("Assembly [", assembly, "] does not have a RepositoryAttribute specified."));
				return;
			}
			if (array.Length > 1)
			{
				LogLog.Error(declaringType, string.Concat("Assembly [", assembly, "] has multiple SunEyeVision.SourceCommon.BaseLog.Config.RepositoryAttribute assembly attributes. Only using first occurrence."));
			}
			if (!(array[0] is RepositoryAttribute repositoryAttribute))
			{
				LogLog.Error(declaringType, string.Concat("Assembly [", assembly, "] has a RepositoryAttribute but it does not!."));
				return;
			}
			if (repositoryAttribute.Name != null)
			{
				repositoryName = repositoryAttribute.Name;
			}
			if (repositoryAttribute.RepositoryType != null)
			{
				if (typeof(ILoggerRepository).IsAssignableFrom(repositoryAttribute.RepositoryType))
				{
					repositoryType = repositoryAttribute.RepositoryType;
				}
				else
				{
					LogLog.Error(declaringType, string.Concat("DefaultRepositorySelector: Repository Type [", repositoryAttribute.RepositoryType, "] must implement the ILoggerRepository interface."));
				}
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Unhandled exception in GetInfoForAssembly", exception);
		}
	}

	private void ConfigureRepository(Assembly assembly, ILoggerRepository repository)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		if (repository == null)
		{
			throw new ArgumentNullException("repository");
		}
		object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(ConfiguratorAttribute), inherit: false);
		object[] array = customAttributes;
		if (array != null && array.Length != 0)
		{
			Array.Sort(array);
			customAttributes = array;
			for (int i = 0; i < customAttributes.Length; i++)
			{
				ConfiguratorAttribute configuratorAttribute = (ConfiguratorAttribute)customAttributes[i];
				if (configuratorAttribute != null)
				{
					try
					{
						configuratorAttribute.Configure(assembly, repository);
					}
					catch (Exception exception)
					{
						LogLog.Error(declaringType, "Exception calling [" + configuratorAttribute.GetType().FullName + "] .Configure method.", exception);
					}
				}
			}
		}
		if (!(repository.Name == "SunEyeVision.SourceCommon.BaseLog-default-repository"))
		{
			return;
		}
		string appSetting = SystemInfo.GetAppSetting("SunEyeVision.SourceCommon.BaseLog.Config");
		if (appSetting == null || appSetting.Length <= 0)
		{
			return;
		}
		string text = null;
		try
		{
			text = SystemInfo.ApplicationBaseDirectory;
		}
		catch (Exception exception2)
		{
			LogLog.Warn(declaringType, "Exception getting ApplicationBaseDirectory. appSettings SunEyeVision.SourceCommon.BaseLog.Config path [" + appSetting + "] will be treated as an absolute URI", exception2);
		}
		string text2 = appSetting;
		if (text != null)
		{
			text2 = Path.Combine(text, appSetting);
		}
		bool result = false;
		bool.TryParse(SystemInfo.GetAppSetting("SunEyeVision.SourceCommon.BaseLog.Config.Watch"), out result);
		if (result)
		{
			FileInfo configFile = null;
			try
			{
				configFile = new FileInfo(text2);
			}
			catch (Exception exception3)
			{
				LogLog.Error(declaringType, "DefaultRepositorySelector: Exception while parsing SunEyeVision.SourceCommon.BaseLog.Config file physical path [" + text2 + "]", exception3);
			}
			try
			{
				LogLog.Debug(declaringType, "Loading and watching configuration for default repository from AppSettings specified Config path [" + text2 + "]");
				XmlConfigurator.ConfigureAndWatch(repository, configFile);
				return;
			}
			catch (Exception exception4)
			{
				LogLog.Error(declaringType, "DefaultRepositorySelector: Exception calling XmlConfigurator.ConfigureAndWatch method with ConfigFilePath [" + text2 + "]", exception4);
				return;
			}
		}
		Uri uri = null;
		try
		{
			uri = new Uri(text2);
		}
		catch (Exception exception5)
		{
			LogLog.Error(declaringType, "Exception while parsing SunEyeVision.SourceCommon.BaseLog.Config file path [" + appSetting + "]", exception5);
		}
		if (uri != null)
		{
			LogLog.Debug(declaringType, "Loading configuration for default repository from AppSettings specified Config URI [" + uri.ToString() + "]");
			try
			{
				XmlConfigurator.Configure(repository, uri);
			}
			catch (Exception exception6)
			{
				LogLog.Error(declaringType, string.Concat("Exception calling XmlConfigurator.Configure method with ConfigUri [", uri, "]"), exception6);
			}
		}
	}

	private void LoadPlugins(Assembly assembly, ILoggerRepository repository)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		if (repository == null)
		{
			throw new ArgumentNullException("repository");
		}
		object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(PluginAttribute), inherit: false);
		object[] array = customAttributes;
		if (array == null || array.Length == 0)
		{
			return;
		}
		customAttributes = array;
		for (int i = 0; i < customAttributes.Length; i++)
		{
			IPluginFactory pluginFactory = (IPluginFactory)customAttributes[i];
			try
			{
				repository.PluginMap.Add(pluginFactory.CreatePlugin());
			}
			catch (Exception exception)
			{
				LogLog.Error(declaringType, "Failed to create plugin. Attribute [" + pluginFactory.ToString() + "]", exception);
			}
		}
	}

	private void LoadAliases(Assembly assembly, ILoggerRepository repository)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		if (repository == null)
		{
			throw new ArgumentNullException("repository");
		}
		object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(AliasRepositoryAttribute), inherit: false);
		object[] array = customAttributes;
		if (array == null || array.Length == 0)
		{
			return;
		}
		customAttributes = array;
		for (int i = 0; i < customAttributes.Length; i++)
		{
			AliasRepositoryAttribute aliasRepositoryAttribute = (AliasRepositoryAttribute)customAttributes[i];
			try
			{
				AliasRepository(aliasRepositoryAttribute.Name, repository);
			}
			catch (Exception exception)
			{
				LogLog.Error(declaringType, "Failed to alias repository [" + aliasRepositoryAttribute.Name + "]", exception);
			}
		}
	}
}
