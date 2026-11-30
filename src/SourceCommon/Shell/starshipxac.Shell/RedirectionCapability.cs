namespace SunEyeVision.SourceCommon.Shell.Shell;

public enum RedirectionCapability : uint
{
	None = 0u,
	AllowAll = 255u,
	Redirectable = 1u,
	DenyAll = 1048320u,
	DenyPolicyRedirected = 256u,
	DenyPolicy = 512u,
	DenyPermissions = 1024u
}
