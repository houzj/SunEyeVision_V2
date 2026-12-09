using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace SunEyeVision.CodeBuild;

public static class StringParser
{
	private static readonly ConcurrentDictionary<string, IStringTagProvider> prefixedStringTagProviders = InitializePrefixedStringTagProviders();

	private static readonly ConcurrentStack<IStringTagProvider> stringTagProviders = new ConcurrentStack<IStringTagProvider>();

	private static ConcurrentDictionary<string, IStringTagProvider> InitializePrefixedStringTagProviders()
	{
		ConcurrentDictionary<string, IStringTagProvider> concurrentDictionary = new ConcurrentDictionary<string, IStringTagProvider>(StringComparer.OrdinalIgnoreCase);
		Assembly entryAssembly = Assembly.GetEntryAssembly();
		if (entryAssembly != null)
		{
			string location = entryAssembly.Location;
			concurrentDictionary["exe"] = new PropertyObjectTagProvider(FileVersionInfo.GetVersionInfo(location));
		}
		return concurrentDictionary;
	}

	public static string Parse(string input)
	{
		return Parse(input, null);
	}

	public static void RegisterStringTagProvider(IStringTagProvider tagProvider)
	{
		if (tagProvider == null)
		{
			throw new ArgumentNullException("tagProvider");
		}
		stringTagProviders.Push(tagProvider);
	}

	public static string Parse(string input, params StringTagPair[] customTags)
	{
		if (input == null)
		{
			return null;
		}
		int num = 0;
		StringBuilder stringBuilder = null;
		do
		{
			int num2 = num;
			num = input.IndexOf("${", num, StringComparison.Ordinal);
			if (num < 0)
			{
				if (stringBuilder == null)
				{
					return input;
				}
				if (num2 < input.Length)
				{
					stringBuilder.Append(input, num2, input.Length - num2);
				}
				return stringBuilder.ToString();
			}
			if (stringBuilder == null)
			{
				stringBuilder = ((num != 0) ? new StringBuilder(input, 0, num, num + 16) : new StringBuilder());
			}
			else if (num > num2)
			{
				stringBuilder.Append(input, num2, num - num2);
			}
			int num3 = input.IndexOf('}', num + 1);
			if (num3 < 0)
			{
				stringBuilder.Append("${");
				num += 2;
				continue;
			}
			string text = input.Substring(num + 2, num3 - num - 2);
			string value = GetValue(text, customTags);
			if (value == null)
			{
				stringBuilder.Append("${");
				stringBuilder.Append(text);
				stringBuilder.Append('}');
			}
			else
			{
				stringBuilder.Append(value);
			}
			num = num3 + 1;
		}
		while (num < input.Length);
		return stringBuilder.ToString();
	}

	public static string GetValue(string propertyName, params StringTagPair[] customTags)
	{
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyName == "$")
		{
			return "$";
		}
		if (customTags != null)
		{
			for (int i = 0; i < customTags.Length; i++)
			{
				StringTagPair stringTagPair = customTags[i];
				if (propertyName.Equals(stringTagPair.Tag, StringComparison.OrdinalIgnoreCase))
				{
					return stringTagPair.Value;
				}
			}
		}
		int num = propertyName.IndexOf(':');
		if (num <= 0)
		{
			if (propertyName.Equals("DATE", StringComparison.OrdinalIgnoreCase))
			{
				return DateTime.Today.ToShortDateString();
			}
			if (propertyName.Equals("TIME", StringComparison.OrdinalIgnoreCase))
			{
				return DateTime.Now.ToShortTimeString();
			}
			if (propertyName.Equals("ProductName", StringComparison.OrdinalIgnoreCase))
			{
				return ServiceSingleton.GetRequiredService<IMessageService>().ProductName;
			}
			if (propertyName.Equals("GUID", StringComparison.OrdinalIgnoreCase))
			{
				return Guid.NewGuid().ToString().ToUpperInvariant();
			}
			if (propertyName.Equals("USER", StringComparison.OrdinalIgnoreCase))
			{
				return Environment.UserName;
			}
			if (propertyName.Equals("Version", StringComparison.OrdinalIgnoreCase))
			{
				return "5.1.0.5216";
			}
			if (propertyName.Equals("CONFIGDIRECTORY", StringComparison.OrdinalIgnoreCase))
			{
				return ServiceSingleton.GetRequiredService<IPropertyService>().ConfigDirectory;
			}
			foreach (IStringTagProvider stringTagProvider in stringTagProviders)
			{
				string text = stringTagProvider.ProvideString(propertyName, customTags);
				if (text != null)
				{
					return text;
				}
			}
			return null;
		}
		if (propertyName.StartsWith("res:", StringComparison.OrdinalIgnoreCase))
		{
			IResourceService resourceService = (IResourceService)ServiceSingleton.ServiceProvider.GetService(typeof(IResourceService));
			if (resourceService == null)
			{
				return null;
			}
			try
			{
				return Parse(resourceService.GetString(propertyName.Substring(4)), customTags);
			}
			catch
			{
				return null;
			}
		}
		string text2 = propertyName.Substring(0, num);
		propertyName = propertyName.Substring(num + 1);
		switch (text2.ToUpperInvariant())
		{
		case "SDKTOOLPATH":
			return FileUtility.GetSdkPath(propertyName);
		case "ADDINPATH":
			foreach (AddIn addIn in ServiceSingleton.GetRequiredService<IAddInTree>().AddIns)
			{
				if (addIn.Manifest.Identities.ContainsKey(propertyName))
				{
					return Path.GetDirectoryName(addIn.FileName);
				}
			}
			return null;
		case "DATE":
			try
			{
				return DateTime.Now.ToString(propertyName, CultureInfo.CurrentCulture);
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
		case "ENV":
			return Environment.GetEnvironmentVariable(propertyName);
		case "PROPERTY":
			return GetProperty(propertyName);
		default:
		{
			if (prefixedStringTagProviders.TryGetValue(text2, out var value))
			{
				return value.ProvideString(propertyName, customTags);
			}
			return null;
		}
		}
	}

	private static string GetProperty(string propertyName)
	{
		int num = propertyName.LastIndexOf("??", StringComparison.Ordinal);
		if (num >= 0)
		{
			propertyName.Substring(num + 2);
			propertyName = propertyName.Substring(0, num);
		}
		return null;
	}
}
