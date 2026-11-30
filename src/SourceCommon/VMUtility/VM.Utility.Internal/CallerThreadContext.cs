using System;
using System.Threading;

namespace SunEyeVision.SourceCommon.VMUtility.Internal;

internal class CallerThreadContext
{
	private static readonly AsyncLocal<object> s_callContext = new AsyncLocal<object>();

	private object _callContext;

	private object _httpContext;

	public bool CapturedCallContext => _callContext != null;

	public bool CapturedHttpContext => _httpContext != null;

	private CallerThreadContext()
	{
	}

	public static CallerThreadContext Capture(bool captureCallContext, bool captureHttpContext)
	{
		CallerThreadContext callerThreadContext = new CallerThreadContext();
		if (captureCallContext)
		{
			callerThreadContext._callContext = s_callContext.Value;
		}
		return callerThreadContext;
	}

	public static void Apply(CallerThreadContext callerThreadContext)
	{
		if (callerThreadContext == null)
		{
			throw new ArgumentNullException("callerThreadContext");
		}
		if (callerThreadContext._callContext != null)
		{
			s_callContext.Value = callerThreadContext._callContext;
		}
	}
}
