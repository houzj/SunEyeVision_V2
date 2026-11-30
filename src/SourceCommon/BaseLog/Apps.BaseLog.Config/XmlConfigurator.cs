using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Xml;
using SunEyeVision.SourceCommon.BaseLog.Repository;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Config;

public sealed class XmlConfigurator
{
	private sealed class ConfigureAndWatchHandler : IDisposable
	{
		private FileInfo m_configFile;

		private ILoggerRepository m_repository;

		private Timer m_timer;

		private const int TimeoutMillis = 500;

		private FileSystemWatcher m_watcher;

		[SecuritySafeCritical]
		public ConfigureAndWatchHandler(ILoggerRepository repository, FileInfo configFile)
		{
			m_repository = repository;
			m_configFile = configFile;
			m_watcher = new FileSystemWatcher();
			m_watcher.Path = m_configFile.DirectoryName;
			m_watcher.Filter = m_configFile.Name;
			m_watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime;
			m_watcher.Changed += ConfigureAndWatchHandler_OnChanged;
			m_watcher.Created += ConfigureAndWatchHandler_OnChanged;
			m_watcher.Deleted += ConfigureAndWatchHandler_OnChanged;
			m_watcher.Renamed += ConfigureAndWatchHandler_OnRenamed;
			m_watcher.EnableRaisingEvents = true;
			m_timer = new Timer(OnWatchedFileChange, null, -1, -1);
		}

		private void ConfigureAndWatchHandler_OnChanged(object source, FileSystemEventArgs e)
		{
			LogLog.Debug(declaringType, string.Concat("ConfigureAndWatchHandler: ", e.ChangeType, " [", m_configFile.FullName, "]"));
			m_timer.Change(500, -1);
		}

		private void ConfigureAndWatchHandler_OnRenamed(object source, RenamedEventArgs e)
		{
			LogLog.Debug(declaringType, string.Concat("ConfigureAndWatchHandler: ", e.ChangeType, " [", m_configFile.FullName, "]"));
			m_timer.Change(500, -1);
		}

		private void OnWatchedFileChange(object state)
		{
			InternalConfigure(m_repository, m_configFile);
		}

		[SecuritySafeCritical]
		public void Dispose()
		{
			m_watcher.EnableRaisingEvents = false;
			m_watcher.Dispose();
			m_timer.Dispose();
		}
	}

	private static readonly Hashtable m_repositoryName2ConfigAndWatchHandler = new Hashtable();

	private static readonly Type declaringType = typeof(XmlConfigurator);

	private XmlConfigurator()
	{
	}

	public static ICollection Configure()
	{
		return Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
	}

	public static ICollection Configure(ILoggerRepository repository)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	private static void InternalConfigure(ILoggerRepository repository)
	{
		LogLog.Debug(declaringType, "configuring repository [" + repository.Name + "] using .config file section");
		try
		{
			LogLog.Debug(declaringType, "Application config file is [" + SystemInfo.ConfigurationFileLocation + "]");
		}
		catch
		{
			LogLog.Debug(declaringType, "Application config file location unknown");
		}
		try
		{
			XmlElement xmlElement = null;
			if (!(ConfigurationManager.GetSection("SunEyeVision.SourceCommon.BaseLog") is XmlElement element))
			{
				LogLog.Error(declaringType, "Failed to find configuration section 'SunEyeVision.SourceCommon.BaseLog' in the application's .config file. Check your .config file for the <SunEyeVision.SourceCommon.BaseLog> and <configSections> elements. The configuration section should look like: <section name=\"SunEyeVision.SourceCommon.BaseLog\" type=\"SunEyeVision.SourceCommon.BaseLog.Config.Log4NetConfigurationSectionHandler,SunEyeVision.SourceCommon.BaseLog\" />");
			}
			else
			{
				InternalConfigureFromXml(repository, element);
			}
		}
		catch (ConfigurationException ex)
		{
			if (ex.BareMessage.IndexOf("Unrecognized element") >= 0)
			{
				LogLog.Error(declaringType, "Failed to parse config file. Check your .config file is well formed XML.", ex);
				return;
			}
			string text = "<section name=\"SunEyeVision.SourceCommon.BaseLog\" type=\"SunEyeVision.SourceCommon.BaseLog.Config.Log4NetConfigurationSectionHandler," + Assembly.GetExecutingAssembly().FullName + "\" />";
			LogLog.Error(declaringType, "Failed to parse config file. Is the <configSections> specified as: " + text, ex);
		}
	}

	public static ICollection Configure(XmlElement element)
	{
		ArrayList arrayList = new ArrayList();
		ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigureFromXml(repository, element);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	public static ICollection Configure(ILoggerRepository repository, XmlElement element)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			LogLog.Debug(declaringType, "configuring repository [" + repository.Name + "] using XML element");
			InternalConfigureFromXml(repository, element);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	public static ICollection Configure(FileInfo configFile)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
			return arrayList;
		}
	}

	public static ICollection Configure(Uri configUri)
	{
		ArrayList arrayList = new ArrayList();
		ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository, configUri);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	public static ICollection Configure(Stream configStream)
	{
		ArrayList arrayList = new ArrayList();
		ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository, configStream);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	public static ICollection Configure(ILoggerRepository repository, FileInfo configFile)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository, configFile);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	private static void InternalConfigure(ILoggerRepository repository, FileInfo configFile)
	{
		LogLog.Debug(declaringType, string.Concat("configuring repository [", repository.Name, "] using file [", configFile, "]"));
		if (configFile == null)
		{
			LogLog.Error(declaringType, "Configure called with null 'configFile' parameter");
		}
		else if (File.Exists(configFile.FullName))
		{
			FileStream fileStream = null;
			int num = 5;
			while (--num >= 0)
			{
				try
				{
					fileStream = configFile.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
				}
				catch (IOException exception)
				{
					if (num == 0)
					{
						LogLog.Error(declaringType, "Failed to open XML config file [" + configFile.Name + "]", exception);
						fileStream = null;
					}
					Thread.Sleep(250);
					continue;
				}
				break;
			}
			if (fileStream != null)
			{
				try
				{
					InternalConfigure(repository, fileStream);
				}
				finally
				{
					fileStream.Close();
				}
			}
		}
		else
		{
			LogLog.Debug(declaringType, "config file [" + configFile.FullName + "] not found. Configuration unchanged.");
		}
	}

	public static ICollection Configure(ILoggerRepository repository, Uri configUri)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository, configUri);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	private static void InternalConfigure(ILoggerRepository repository, Uri configUri)
	{
		LogLog.Debug(declaringType, string.Concat("configuring repository [", repository.Name, "] using URI [", configUri, "]"));
		if (configUri == null)
		{
			LogLog.Error(declaringType, "Configure called with null 'configUri' parameter");
			return;
		}
		if (configUri.IsFile)
		{
			InternalConfigure(repository, new FileInfo(configUri.LocalPath));
			return;
		}
		WebRequest webRequest = null;
		try
		{
			webRequest = WebRequest.Create(configUri);
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, string.Concat("Failed to create WebRequest for URI [", configUri, "]"), exception);
		}
		if (webRequest == null)
		{
			return;
		}
		try
		{
			webRequest.Credentials = CredentialCache.DefaultCredentials;
		}
		catch
		{
		}
		try
		{
			WebResponse response = webRequest.GetResponse();
			if (response == null)
			{
				return;
			}
			try
			{
				using Stream configStream = response.GetResponseStream();
				InternalConfigure(repository, configStream);
			}
			finally
			{
				response.Close();
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, string.Concat("Failed to request config from URI [", configUri, "]"), exception2);
		}
	}

	public static ICollection Configure(ILoggerRepository repository, Stream configStream)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigure(repository, configStream);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	private static void InternalConfigure(ILoggerRepository repository, Stream configStream)
	{
		LogLog.Debug(declaringType, "configuring repository [" + repository.Name + "] using stream");
		if (configStream == null)
		{
			LogLog.Error(declaringType, "Configure called with null 'configStream' parameter");
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Parse;
			XmlReader reader = XmlReader.Create(configStream, xmlReaderSettings);
			xmlDocument.Load(reader);
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Error while loading XML configuration", exception);
			xmlDocument = null;
		}
		if (xmlDocument != null)
		{
			LogLog.Debug(declaringType, "loading XML configuration");
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("SunEyeVision.SourceCommon.BaseLog");
			if (elementsByTagName.Count == 0)
			{
				LogLog.Debug(declaringType, "XML configuration does not contain a <SunEyeVision.SourceCommon.BaseLog> element. Configuration Aborted.");
			}
			else if (elementsByTagName.Count > 1)
			{
				LogLog.Error(declaringType, "XML configuration contains [" + elementsByTagName.Count + "] <SunEyeVision.SourceCommon.BaseLog> elements. Only one is allowed. Configuration Aborted.");
			}
			else
			{
				InternalConfigureFromXml(repository, elementsByTagName[0] as XmlElement);
			}
		}
	}

	public static ICollection ConfigureAndWatch(FileInfo configFile)
	{
		ArrayList arrayList = new ArrayList();
		ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigureAndWatch(repository, configFile);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	public static ICollection ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
	{
		ArrayList arrayList = new ArrayList();
		using (new LogLog.LogReceivedAdapter(arrayList))
		{
			InternalConfigureAndWatch(repository, configFile);
		}
		repository.ConfigurationMessages = arrayList;
		return arrayList;
	}

	private static void InternalConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
	{
		LogLog.Debug(declaringType, string.Concat("configuring repository [", repository.Name, "] using file [", configFile, "] watching for file updates"));
		if (configFile == null)
		{
			LogLog.Error(declaringType, "ConfigureAndWatch called with null 'configFile' parameter");
			return;
		}
		InternalConfigure(repository, configFile);
		try
		{
			lock (m_repositoryName2ConfigAndWatchHandler)
			{
				ConfigureAndWatchHandler configureAndWatchHandler = (ConfigureAndWatchHandler)m_repositoryName2ConfigAndWatchHandler[configFile.FullName];
				if (configureAndWatchHandler != null)
				{
					m_repositoryName2ConfigAndWatchHandler.Remove(configFile.FullName);
					configureAndWatchHandler.Dispose();
				}
				configureAndWatchHandler = new ConfigureAndWatchHandler(repository, configFile);
				m_repositoryName2ConfigAndWatchHandler[configFile.FullName] = configureAndWatchHandler;
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Failed to initialize configuration file watcher for file [" + configFile.FullName + "]", exception);
		}
	}

	private static void InternalConfigureFromXml(ILoggerRepository repository, XmlElement element)
	{
		if (element == null)
		{
			LogLog.Error(declaringType, "ConfigureFromXml called with null 'element' parameter");
			return;
		}
		if (repository == null)
		{
			LogLog.Error(declaringType, "ConfigureFromXml called with null 'repository' parameter");
			return;
		}
		LogLog.Debug(declaringType, "Configuring Repository [" + repository.Name + "]");
		if (!(repository is IXmlRepositoryConfigurator xmlRepositoryConfigurator))
		{
			LogLog.Warn(declaringType, string.Concat("Repository [", repository, "] does not support the XmlConfigurator"));
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement element2 = (XmlElement)xmlDocument.AppendChild(xmlDocument.ImportNode(element, deep: true));
		xmlRepositoryConfigurator.Configure(element2);
	}
}
