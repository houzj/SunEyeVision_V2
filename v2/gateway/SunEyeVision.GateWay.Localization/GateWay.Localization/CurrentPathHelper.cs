using System;

namespace SunEyeVision.GateWay.Localization;

public class CurrentPathHelper
{
	public bool IsSDKMode;

	public bool IsExeMode;

	private static readonly CurrentPathHelper instance;

	public static CurrentPathHelper Instance => instance;

	static CurrentPathHelper()
	{
		instance = new CurrentPathHelper();
		string config = ConfigurationHelper.GetConfig("StartClientMode");
		string config2 = ConfigurationHelper.GetConfig("ExeMode");
		if (string.IsNullOrWhiteSpace(config) || config.Equals("1"))
		{
			instance.IsSDKMode = true;
		}
		if (config2 == "1")
		{
			instance.IsExeMode = true;
		}
	}

	private CurrentPathHelper()
	{
	}

	/// <summary>
	/// 网关资源根目录。原件在 SDK 形态下按注册表 AssemblyFoldersEx\VisionMaster 定位，
	/// 机器上装有原厂程序时会静默指向原厂目录；本产品统一取自身安装目录。
	/// </summary>
	public string GetCurrentPath()
	{
		if (IsExeMode)
		{
			return AppDomain.CurrentDomain.BaseDirectory;
		}
		return AppDomain.CurrentDomain.BaseDirectory + "\\SunEyeVision.GateWay";
	}
}
