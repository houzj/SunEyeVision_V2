using System;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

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
