using System;

namespace Apps.BaseLog.Core;

public abstract class SecurityContext
{
	public abstract IDisposable Impersonate(object state);
}
