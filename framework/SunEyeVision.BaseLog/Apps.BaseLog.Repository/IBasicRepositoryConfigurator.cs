using SunEyeVision.BaseLog.Appender;

namespace SunEyeVision.BaseLog.Repository;

public interface IBasicRepositoryConfigurator
{
	void Configure(IAppender appender);

	void Configure(params IAppender[] appenders);
}
