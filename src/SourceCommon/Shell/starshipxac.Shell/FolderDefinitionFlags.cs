using System;

namespace SunEyeVision.SourceCommon.Shell.Shell;

[Flags]
public enum FolderDefinitionFlags : uint
{
	None = 0u,
	LocalRedirectOnly = 2u,
	Roamable = 4u,
	Precreate = 8u,
	Stream = 0x10u,
	PublishExpandedPath = 0x20u,
	NoRedirectUI = 0x40u
}
