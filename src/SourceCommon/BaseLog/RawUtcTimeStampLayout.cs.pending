using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

public class RawUtcTimeStampLayout : IRawLayout
{
	public virtual object Format(LoggingEvent loggingEvent)
	{
		return loggingEvent.TimeStamp.ToUniversalTime();
	}
}
