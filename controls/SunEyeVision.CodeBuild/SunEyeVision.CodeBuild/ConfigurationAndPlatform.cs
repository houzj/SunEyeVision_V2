using System;
using System.Text.RegularExpressions;

namespace SunEyeVision.CodeBuild;

public struct ConfigurationAndPlatform : IEquatable<ConfigurationAndPlatform>
{
	public static readonly StringComparer ConfigurationNameComparer = StringComparer.OrdinalIgnoreCase;

	private static readonly Regex configurationRegEx = new Regex("'(?<property>[^']*)'\\s*==\\s*'(?<value>[^']*)'", RegexOptions.Compiled);

	private readonly string configuration;

	private readonly string platform;

	public string Platform => platform;

	public string Configuration => configuration;

	public static bool IsValidName(string name)
	{
		if (!string.IsNullOrEmpty(name) && MSBuildInternals.Escape(name) == name && name.Trim() == name && FileUtility.IsValidDirectoryEntryName(name) && name.IndexOf('\'') < 0)
		{
			return name.IndexOf('.') < 0;
		}
		return false;
	}

	public static ConfigurationAndPlatform FromCondition(string condition)
	{
		Match match = configurationRegEx.Match(condition);
		if (match.Success)
		{
			string text = match.Result("${property}");
			string key = match.Result("${value}");
			return text switch
			{
				"$(Configuration)|$(Platform)" => FromKey(key), 
				"$(Configuration)" => new ConfigurationAndPlatform(key, null), 
				"$(Platform)" => new ConfigurationAndPlatform(null, key), 
				_ => default, 
			};
		}
		return default;
	}

	public static ConfigurationAndPlatform FromKey(string key)
	{
		int num = key.IndexOf('|');
		if (num < 0)
		{
			return default;
		}
		return new ConfigurationAndPlatform(key.Substring(0, num), key.Substring(num + 1));
	}

	public ConfigurationAndPlatform(string configuration, string platform)
	{
		this.configuration = configuration;
		this.platform = platform;
	}

	public override bool Equals(object obj)
	{
		if (obj is ConfigurationAndPlatform)
		{
			return Equals((ConfigurationAndPlatform)obj);
		}
		return false;
	}

	public bool Equals(ConfigurationAndPlatform other)
	{
		if (ConfigurationNameComparer.Equals(configuration, other.configuration))
		{
			return ConfigurationNameComparer.Equals(platform, other.platform);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((configuration != null) ? ConfigurationNameComparer.GetHashCode(configuration) : 0) ^ ((platform != null) ? ConfigurationNameComparer.GetHashCode(platform) : 0);
	}

	public static bool operator ==(ConfigurationAndPlatform left, ConfigurationAndPlatform right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ConfigurationAndPlatform left, ConfigurationAndPlatform right)
	{
		return !left.Equals(right);
	}

	public override string ToString()
	{
		return configuration + "|" + platform;
	}

	public string ToCondition()
	{
		if (configuration == null)
		{
			return CreateCondition(configuration, platform, PropertyStorageLocations.PlatformSpecific);
		}
		if (platform == null)
		{
			return CreateCondition(configuration, platform, PropertyStorageLocations.ConfigurationSpecific);
		}
		return CreateCondition(configuration, platform, PropertyStorageLocations.ConfigurationAndPlatformSpecific);
	}

	internal static string CreateCondition(string configuration, string platform, PropertyStorageLocations location)
	{
		switch (location & PropertyStorageLocations.ConfigurationAndPlatformSpecific)
		{
		case PropertyStorageLocations.ConfigurationSpecific:
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return " '$(Configuration)' == '" + configuration + "' ";
		case PropertyStorageLocations.PlatformSpecific:
			if (platform == null)
			{
				throw new ArgumentNullException("platform");
			}
			return " '$(Platform)' == '" + platform + "' ";
		case PropertyStorageLocations.ConfigurationAndPlatformSpecific:
			if (platform == null)
			{
				throw new ArgumentNullException("platform");
			}
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			return " '$(Configuration)|$(Platform)' == '" + configuration + "|" + platform + "' ";
		default:
			return null;
		}
	}
}
