using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout;

public class RawUtcTimeStampLayout : IRawLayout
{
	public virtual object Format(LoggingEvent loggingEvent)
	{
		return loggingEvent.TimeStamp.ToUniversalTime();
	}
}
