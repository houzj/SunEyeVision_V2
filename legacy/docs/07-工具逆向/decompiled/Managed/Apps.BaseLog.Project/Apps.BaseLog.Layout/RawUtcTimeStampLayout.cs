using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout;

public class RawUtcTimeStampLayout : IRawLayout
{
	public virtual object Format(LoggingEvent loggingEvent)
	{
		return loggingEvent.TimeStamp.ToUniversalTime();
	}
}
