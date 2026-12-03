using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

public class RawTimeStampLayout : IRawLayout
{
	public virtual object Format(LoggingEvent loggingEvent)
	{
		return loggingEvent.TimeStamp;
	}
}
