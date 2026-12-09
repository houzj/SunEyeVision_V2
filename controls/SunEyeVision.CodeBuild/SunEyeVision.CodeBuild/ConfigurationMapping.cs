using System;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class ConfigurationMapping
{
	private class Entry
	{
		public ConfigurationAndPlatform Config;

		public bool Build = true;

		public bool Deploy;

		public Entry(ConfigurationAndPlatform config)
		{
			Config = config;
		}

		public Entry Clone()
		{
			return (Entry)MemberwiseClone();
		}
	}

	private Dictionary<ConfigurationAndPlatform, Entry> dict = new Dictionary<ConfigurationAndPlatform, Entry>();

	public event EventHandler Changed = delegate
	{
	};

	private Entry GetOrCreateEntry(ConfigurationAndPlatform solutionConfiguration)
	{
		if (!dict.TryGetValue(solutionConfiguration, out var value))
		{
			value = new Entry(new ConfigurationAndPlatform(solutionConfiguration.Configuration, MSBuildInternals.FixPlatformNameForProject(solutionConfiguration.Platform)));
			dict.Add(solutionConfiguration, value);
		}
		return value;
	}

	public ConfigurationAndPlatform GetProjectConfiguration(ConfigurationAndPlatform solutionConfiguration)
	{
		lock (dict)
		{
			if (dict.TryGetValue(solutionConfiguration, out var value))
			{
				return value.Config;
			}
			return new ConfigurationAndPlatform(solutionConfiguration.Configuration, MSBuildInternals.FixPlatformNameForProject(solutionConfiguration.Platform));
		}
	}

	public void SetProjectConfiguration(ConfigurationAndPlatform solutionConfiguration, ConfigurationAndPlatform projectConfiguration)
	{
		if (string.IsNullOrEmpty(projectConfiguration.Configuration))
		{
			throw new ArgumentException("Invalid project configuration");
		}
		if (string.IsNullOrEmpty(projectConfiguration.Platform))
		{
			throw new ArgumentException("Invalid project platform");
		}
		lock (dict)
		{
			GetOrCreateEntry(solutionConfiguration).Config = new ConfigurationAndPlatform(projectConfiguration.Configuration, MSBuildInternals.FixPlatformNameForProject(projectConfiguration.Platform));
		}
		Changed(this, EventArgs.Empty);
	}

	public bool IsBuildEnabled(ConfigurationAndPlatform solutionConfiguration)
	{
		lock (dict)
		{
			if (dict.TryGetValue(solutionConfiguration, out var value))
			{
				return value.Build;
			}
			return true;
		}
	}

	public void SetBuildEnabled(ConfigurationAndPlatform solutionConfiguration, bool value)
	{
		lock (dict)
		{
			GetOrCreateEntry(solutionConfiguration).Build = value;
		}
		Changed(this, EventArgs.Empty);
	}

	public bool IsDeployEnabled(ConfigurationAndPlatform solutionConfiguration)
	{
		lock (dict)
		{
			if (dict.TryGetValue(solutionConfiguration, out var value))
			{
				return value.Deploy;
			}
			return false;
		}
	}

	public void SetDeployEnabled(ConfigurationAndPlatform solutionConfiguration, bool value)
	{
		lock (dict)
		{
			GetOrCreateEntry(solutionConfiguration).Deploy = value;
		}
		Changed(this, EventArgs.Empty);
	}

	public void Remove(ConfigurationAndPlatform solutionConfiguration)
	{
		bool flag;
		lock (dict)
		{
			flag = dict.Remove(solutionConfiguration);
		}
		if (flag)
		{
			Changed(this, EventArgs.Empty);
		}
	}

	public void CopySolutionConfiguration(ConfigurationAndPlatform sourceSolutionConfiguration, ConfigurationAndPlatform targetSolutionConfiguration)
	{
		lock (dict)
		{
			if (dict.TryGetValue(sourceSolutionConfiguration, out var value))
			{
				dict[targetSolutionConfiguration] = value.Clone();
			}
		}
		Changed(this, EventArgs.Empty);
	}

	public void RenameSolutionConfiguration(ConfigurationAndPlatform sourceSolutionConfiguration, ConfigurationAndPlatform targetSolutionConfiguration)
	{
		lock (dict)
		{
			if (dict.TryGetValue(sourceSolutionConfiguration, out var value))
			{
				dict.Remove(sourceSolutionConfiguration);
				dict.Add(targetSolutionConfiguration, value);
			}
		}
		Changed(this, EventArgs.Empty);
	}
}
