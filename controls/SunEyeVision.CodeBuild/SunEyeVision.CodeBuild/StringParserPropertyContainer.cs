using System.Collections.Concurrent;

namespace SunEyeVision.CodeBuild;

public sealed class StringParserPropertyContainer : IStringTagProvider
{
	public static readonly StringParserPropertyContainer LocalizedProperty = new StringParserPropertyContainer();

	public static readonly StringParserPropertyContainer FileCreation = new StringParserPropertyContainer();

	private ConcurrentDictionary<string, string> values = new ConcurrentDictionary<string, string>();

	public string this[string key]
	{
		get
		{
			if (values.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				values[key] = value;
			}
			else
			{
				values.TryRemove(key, out var _);
			}
		}
	}

	private StringParserPropertyContainer()
	{
		StringParser.RegisterStringTagProvider(this);
	}

	public string ProvideString(string tag, StringTagPair[] customTags)
	{
		return this[tag];
	}
}
