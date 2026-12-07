namespace SunEyeVision.GlobalScriptUI;

public enum RefrencesType
{
	System,
	GlobalScript,
	GlobalScriptCustom,
	ShellScript,
	ShellScriptCustom,
	Unknow,
	/// <summary>产品核心程序集（原厂 VM 类型，命名中立化为 SunEyeVision.*）。</summary>
	Core,
	/// <summary>产品平台 SDK 程序集（原厂平台 SDK，命名中立化为 SunEyeVision.PlatformSDKCS）。</summary>
	Platform
}
