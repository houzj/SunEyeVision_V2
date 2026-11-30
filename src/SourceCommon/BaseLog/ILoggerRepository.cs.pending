using System.Collections;
using SunEyeVision.SourceCommon.BaseLog.Appender;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.ObjectRenderer;
using SunEyeVision.SourceCommon.BaseLog.Plugin;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Repository;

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
