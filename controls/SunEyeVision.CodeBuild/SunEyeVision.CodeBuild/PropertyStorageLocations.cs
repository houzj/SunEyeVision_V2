using System;

namespace SunEyeVision.CodeBuild;

[Flags]
public enum PropertyStorageLocations
{
	Unchanged = 0,
	Unknown = 0,
	Base = 1,
	ConfigurationSpecific = 2,
	PlatformSpecific = 4,
	ConfigurationAndPlatformSpecific = ConfigurationSpecific | PlatformSpecific,
	UserFile = 8
}
