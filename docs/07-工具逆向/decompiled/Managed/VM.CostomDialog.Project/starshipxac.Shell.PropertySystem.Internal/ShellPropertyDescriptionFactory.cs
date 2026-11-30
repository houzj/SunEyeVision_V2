using System.Collections.Concurrent;

namespace starshipxac.Shell.PropertySystem.Internal;

internal class ShellPropertyDescriptionFactory
{
	private static readonly ConcurrentDictionary<ShellPropertyKey, ShellPropertyDescription> Cache;

	static ShellPropertyDescriptionFactory()
	{
		Cache = new ConcurrentDictionary<ShellPropertyKey, ShellPropertyDescription>();
	}

	public static ShellPropertyDescription Create(ShellPropertyKey propertyKey)
	{
		return Cache.GetOrAdd(propertyKey, (ShellPropertyKey propKey) => new ShellPropertyDescription(propKey.PropertyKeyNative));
	}
}
