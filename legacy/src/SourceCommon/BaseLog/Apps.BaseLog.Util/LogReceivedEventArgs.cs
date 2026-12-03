using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public class LogReceivedEventArgs : EventArgs
{
	private readonly LogLog loglog;

	public LogLog LogLog => loglog;

	public LogReceivedEventArgs(LogLog loglog)
	{
		this.loglog = loglog;
	}
}
