using System;
using SunEyeVision.BaseLog.Repository;

namespace SunEyeVision.BaseLog.Core;

public interface ILogger
{
	string Name { get; }

	ILoggerRepository Repository { get; }

	void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception);

	void Log(LoggingEvent logEvent);

	bool IsEnabledFor(Level level);
}
