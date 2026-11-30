namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 模块结果基类 | Module result base class
/// </summary>
public abstract class CModuleResultBase
{
	/// <summary>
	/// CH: 错误码 | EN: Error Code
	/// </summary>
	public virtual uint ErrorCode { get; internal set; }

	/// <summary>
	/// CH: 模块执行耗时 | EN: Module Run Time
	/// </summary>
	public virtual float ModuRunTime { get; internal set; }

	/// <summary>
	/// CH: 执行次数 | EN: Execute Count
	/// </summary>
	internal uint ExecuteCount { get; set; }

	public CModuleResultBase()
	{
		ErrorCode = 0u;
		ExecuteCount = 0u;
		ModuRunTime = 0f;
	}
}
