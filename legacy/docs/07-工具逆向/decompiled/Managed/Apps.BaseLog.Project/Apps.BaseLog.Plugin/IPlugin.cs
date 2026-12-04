using Apps.BaseLog.Repository;

namespace Apps.BaseLog.Plugin;

public interface IPlugin
{
	string Name { get; }

	void Attach(ILoggerRepository repository);

	void Shutdown();
}
