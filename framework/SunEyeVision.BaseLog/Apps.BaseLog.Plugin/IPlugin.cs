using SunEyeVision.BaseLog.Repository;

namespace SunEyeVision.BaseLog.Plugin;

public interface IPlugin
{
	string Name { get; }

	void Attach(ILoggerRepository repository);

	void Shutdown();
}
