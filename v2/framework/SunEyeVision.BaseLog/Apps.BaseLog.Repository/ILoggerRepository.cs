using System.Collections;
using SunEyeVision.BaseLog.Appender;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.ObjectRenderer;
using SunEyeVision.BaseLog.Plugin;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Repository;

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
