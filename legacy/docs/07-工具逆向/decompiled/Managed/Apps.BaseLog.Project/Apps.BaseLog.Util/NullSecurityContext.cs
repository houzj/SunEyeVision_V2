using System;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Util;

public sealed class NullSecurityContext : SecurityContext
{
	public static readonly NullSecurityContext Instance = new NullSecurityContext();

	private NullSecurityContext()
	{
	}

	public override IDisposable Impersonate(object state)
	{
		return null;
	}
}
