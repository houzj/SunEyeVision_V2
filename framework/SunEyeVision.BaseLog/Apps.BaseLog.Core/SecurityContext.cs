using System;

namespace SunEyeVision.BaseLog.Core;

public abstract class SecurityContext
{
	public abstract IDisposable Impersonate(object state);
}
