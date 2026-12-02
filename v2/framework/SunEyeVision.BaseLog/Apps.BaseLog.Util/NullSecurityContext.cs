using System;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Util;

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
