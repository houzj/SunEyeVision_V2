using System;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild;

public class SupportedFramework
{
	public string Identifier { get; private set; }

	public string Profile { get; private set; }

	public Version MinimumVersion { get; private set; }

	public string DisplayName { get; private set; }

	public string MinimumVersionDisplayName { get; private set; }

	internal SupportedFramework(XElement framework)
	{
		Identifier = ((string)framework.Attribute("Identifier")) ?? string.Empty;
		Profile = ((string)framework.Attribute("Profile")) ?? "*";
		if (Version.TryParse((string)framework.Attribute("MinimumVersion"), out var result))
		{
			MinimumVersion = result;
		}
		DisplayName = (string)framework.Attribute("DisplayName");
		MinimumVersionDisplayName = (string)framework.Attribute("MinimumVersionDisplayName");
	}

	public override string ToString()
	{
		if (string.IsNullOrEmpty(MinimumVersionDisplayName))
		{
			return DisplayName;
		}
		return DisplayName + " " + MinimumVersionDisplayName;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SupportedFramework supportedFramework))
		{
			return false;
		}
		if (Identifier == supportedFramework.Identifier && Profile == supportedFramework.Profile && object.Equals(MinimumVersion, supportedFramework.MinimumVersion) && DisplayName == supportedFramework.DisplayName)
		{
			return MinimumVersionDisplayName == supportedFramework.MinimumVersionDisplayName;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 0;
		if (Identifier != null)
		{
			num += 1000000007 * Identifier.GetHashCode();
		}
		if (Profile != null)
		{
			num += 1000000009 * Profile.GetHashCode();
		}
		if (MinimumVersion != null)
		{
			num += 1000000021 * MinimumVersion.GetHashCode();
		}
		return num;
	}
}
