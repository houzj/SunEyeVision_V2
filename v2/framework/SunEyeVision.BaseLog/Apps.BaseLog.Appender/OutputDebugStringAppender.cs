using System.Runtime.InteropServices;
using System.Security;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Appender;

public class OutputDebugStringAppender : AppenderSkeleton
{
	protected override bool RequiresLayout => true;

	[SecuritySafeCritical]
	protected override void Append(LoggingEvent loggingEvent)
	{
		OutputDebugString(RenderLoggingEvent(loggingEvent));
	}

	[DllImport("Kernel32.dll")]
	protected static extern void OutputDebugString(string message);
}
