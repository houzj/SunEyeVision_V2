using System;
using System.Collections.Generic;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;

namespace SunEyeVision.CodeBuild;

public static class MSBuildInternals
{
	public static readonly object SolutionProjectCollectionLock = new object();

	public static readonly StringComparer PropertyNameComparer = StringComparer.Ordinal;

	public static readonly StringComparer ConfigurationNameComparer = ConfigurationAndPlatform.ConfigurationNameComparer;

	public const string MSBuildXmlNamespace = "http://schemas.microsoft.com/developer/msbuild/2003";

	internal static void UnloadProject(ProjectCollection projectCollection, Project project)
	{
		lock (SolutionProjectCollectionLock)
		{
		}
	}

	internal static Project LoadProject(ProjectCollection projectCollection, ProjectRootElement rootElement, IDictionary<string, string> globalProps)
	{
		lock (SolutionProjectCollectionLock)
		{
			string text = rootElement.ToolsVersion;
			if (string.IsNullOrEmpty(text))
			{
				text = projectCollection.DefaultToolsVersion;
			}
			return new Project(rootElement, globalProps, text, projectCollection);
		}
	}

	public static string Escape(string text)
	{
		return ProjectCollection.Escape(text);
	}

	public static string Unescape(string text)
	{
		return ProjectCollection.Unescape(text);
	}

	public static string FixPlatformNameForProject(string platformName)
	{
		if (ConfigurationAndPlatform.ConfigurationNameComparer.Equals(platformName, "Any CPU"))
		{
			return "AnyCPU";
		}
		return platformName;
	}

	public static string FixPlatformNameForSolution(string platformName)
	{
		if (ConfigurationAndPlatform.ConfigurationNameComparer.Equals(platformName, "AnyCPU"))
		{
			return "Any CPU";
		}
		return platformName;
	}

	internal static PropertyStorageLocations GetLocationFromCondition(ProjectElement element)
	{
		while (element != null)
		{
			if (!string.IsNullOrEmpty(element.Condition))
			{
				return GetLocationFromCondition(element.Condition);
			}
			element = element.Parent;
		}
		return PropertyStorageLocations.Base;
	}

	internal static PropertyStorageLocations GetLocationFromCondition(string condition)
	{
		if (string.IsNullOrEmpty(condition))
		{
			return PropertyStorageLocations.Base;
		}
		PropertyStorageLocations propertyStorageLocations = PropertyStorageLocations.Unchanged;
		if (condition.IndexOf("$(Configuration)", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			propertyStorageLocations |= PropertyStorageLocations.ConfigurationSpecific;
		}
		if (condition.IndexOf("$(Platform)", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			propertyStorageLocations |= PropertyStorageLocations.PlatformSpecific;
		}
		return propertyStorageLocations;
	}
}
