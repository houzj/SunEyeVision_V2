using System;

namespace SunEyeVision.Utility.SingleInstance;

/// <summary>
/// 产品资源根目录解析。
/// 原件按“注册表安装路径 / exe / RP”三种形态定位 Lang、ColorStyle、ColorCFG 等资源目录
/// （原件 <c>VM.Utility.SingleInstance/CurrentPathHelper.cs:38-105</c>）。
/// 本产品只有桌面 exe 形态，安装目录即程序目录，因此统一取 <see cref="AppContext.BaseDirectory"/>，
/// 不再读写 VisionMaster 相关注册表项——否则机器上装有原厂程序时会静默指向原厂目录。
/// </summary>
public class CurrentPathHelper
{
	/// <summary>本产品不存在 SDK 形态；保留原名以对接原件调用方。</summary>
	public bool IsSDKMode = false;

	/// <summary>本产品不存在 RP 形态。</summary>
	public bool IsRpMode = false;

	private static readonly CurrentPathHelper instance;

	public static CurrentPathHelper Instance => instance;

	static CurrentPathHelper()
	{
		instance = new CurrentPathHelper();
	}

	private CurrentPathHelper()
	{
	}

	/// <summary>资源根目录，带尾部目录分隔符（原件调用方按字符串拼接使用）。</summary>
	public string GetCurrentPath()
	{
		string path = AppContext.BaseDirectory;
		return path.EndsWith("\\") ? path : path + "\\";
	}

	public string GetRegistryPath()
	{
		return GetCurrentPath();
	}

	public string GetSevInstallPath()
	{
		return GetCurrentPath();
	}
}
