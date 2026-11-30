namespace SunEyeVision.SourceCommon.BaseLog.Repository.Hierarchy;

public interface ILoggerFactory
{
	Logger CreateLogger(ILoggerRepository repository, string name);
}
