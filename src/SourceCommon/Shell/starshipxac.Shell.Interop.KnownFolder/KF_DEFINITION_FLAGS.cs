using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

[Flags]
public enum KF_DEFINITION_FLAGS : uint
{
	KFDF_LOCAL_REDIRECT_ONLY = 2u,
	KFDF_ROAMABLE = 4u,
	KFDF_PRECREATE = 8u,
	KFDF_STREAM = 0x10u,
	KFDF_PUBLISHEXPANDEDPATH = 0x20u,
	KFDF_NO_REDIRECT_UI = 0x40u
}
