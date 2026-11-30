using Apps.BaseLog.Appender;

namespace Apps.BaseLog.Repository;

public interface IBasicRepositoryConfigurator
{
	void Configure(IAppender appender);

	void Configure(params IAppender[] appenders);
}
