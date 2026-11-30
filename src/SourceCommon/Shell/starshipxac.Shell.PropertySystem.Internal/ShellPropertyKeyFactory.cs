using System;
using System.Collections.Concurrent;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Internal;

internal static class ShellPropertyKeyFactory
{
	private static readonly ConcurrentDictionary<string, ShellPropertyKey> NameCache;

	private static readonly ConcurrentDictionary<PROPERTYKEY, ShellPropertyKey> IdCache;

	static ShellPropertyKeyFactory()
	{
		NameCache = new ConcurrentDictionary<string, ShellPropertyKey>();
		IdCache = new ConcurrentDictionary<PROPERTYKEY, ShellPropertyKey>();
	}

	internal static ShellPropertyKey Create(string canonicalName)
	{
		return NameCache.GetOrAdd(canonicalName, ShellPropertyKey.FromCanonicalName);
	}

	internal static ShellPropertyKey Create(string formatId, uint propId)
	{
		return Create(new PROPERTYKEY(new Guid(formatId), propId));
	}

	internal static ShellPropertyKey Create(Guid formatId, uint propId)
	{
		return Create(new PROPERTYKEY(formatId, propId));
	}

	internal static ShellPropertyKey Create(PROPERTYKEY propertyKey)
	{
		return IdCache.GetOrAdd(propertyKey, new ShellPropertyKey(propertyKey));
	}
}
