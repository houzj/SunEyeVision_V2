using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout;

public class RawTimeStampLayout : IRawLayout
{
	public virtual object Format(LoggingEvent loggingEvent)
	{
		return loggingEvent.TimeStamp;
	}
}
