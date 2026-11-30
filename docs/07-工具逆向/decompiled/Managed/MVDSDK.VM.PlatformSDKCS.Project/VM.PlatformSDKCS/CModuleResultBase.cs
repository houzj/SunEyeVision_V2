namespace VM.PlatformSDKCS;

public abstract class CModuleResultBase
{
	public uint ErrorCode { get; internal set; }

	public CModuleResultBase()
	{
		ErrorCode = 0u;
	}
}
