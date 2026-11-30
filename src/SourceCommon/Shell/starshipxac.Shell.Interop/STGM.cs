namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal static class STGM
{
	public const uint STGM_READ = 0u;

	public const uint STGM_WRITE = 1u;

	public const uint STGM_READWRITE = 2u;

	public const uint STGM_SHARE_DENY_NONE = 64u;

	public const uint STGM_SHARE_DENY_READ = 48u;

	public const uint STGM_SHARE_DENY_WRITE = 32u;

	public const uint STGM_SHARE_EXCLUSIVE = 16u;

	public const uint STGM_PRIORITY = 262144u;

	public const uint STGM_CREATE = 4096u;

	public const uint STGM_CONVERT = 131072u;

	public const uint STGM_FAILIFTHERE = 0u;

	public const uint STGM_DIRECT = 0u;

	public const uint STGM_TRANSACTED = 65536u;

	public const uint STGM_NOSCRATCH = 1048576u;

	public const uint STGM_NOSNAPSHOT = 2097152u;

	public const uint STGM_SIMPLE = 134217728u;

	public const uint STGM_DIRECT_SWMR = 4194304u;

	public const uint STGM_DELETEONRELEASE = 67108864u;
}
