using System.Collections;
using Apps.BaseLog.Appender;
using Apps.BaseLog.Core;
using Apps.BaseLog.ObjectRenderer;
using Apps.BaseLog.Plugin;
using Apps.BaseLog.Util;

namespace Apps.BaseLog.Repository;

public interface ILoggerRepository
{
	string Name { get; set; }

	RendererMap RendererMap { get; }

	PluginMap PluginMap { get; }

	LevelMap LevelMap { get; }

	Level Threshold { get; set; }

	bool Configured { get; set; }

	ICollection ConfigurationMessages { get; set; }

	PropertiesDictionary Properties { get; }

	event LoggerRepositoryShutdownEventHandler ShutdownEvent;

	event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset;

	event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged;

	ILogger Exists(string name);

	ILogger[] GetCurrentLoggers();

	ILogger GetLogger(string name);

	void Shutdown();

	void ResetConfiguration();

	void Log(LoggingEvent logEvent);

	IAppender[] GetAppenders();
}
