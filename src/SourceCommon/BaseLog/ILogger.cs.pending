using System;
using SunEyeVision.SourceCommon.BaseLog.Repository;

namespace SunEyeVision.SourceCommon.BaseLog.Core;

public interface ILogger
{
	string Name { get; }

	ILoggerRepository Repository { get; }

	void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception);

	void Log(LoggingEvent logEvent);

	bool IsEnabledFor(Level level);
}
