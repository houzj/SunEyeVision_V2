namespace SunEyeVision.VersionControl;

/// <summary>
/// 授权等级对外状态（原件 UIVersionControlManagerCS）。
/// 本产品不做加密狗授权分级：原件的 DefaultVersionControlManager 通过 P/Invoke 调用
/// 原厂 VersionControl.dll（HelloWorld/GetDongleSeries/LoginDongle）判定产品等级，
/// 按既定决定不实现，故此处只保留消费方需要的等级枚举与静态状态，
/// 等级判定恒为"不低于配置等级"（所有功能开放），不做静默降级。
/// 方案版本控制的实现（原件 VM.Core/VMVersionControlManager）仍实现
/// <see cref="IVersionControlManager"/>，通过 <see cref="VersionControlManager"/> 注入。
/// </summary>
public class UIVersionControlManagerCS
{
	public enum DongleSeriesEnum
	{
		Reserved = -1,
		Default = 0,
		EDU = 1,
		STD = 2,
		RUN = 3,
		PRO = 50,
		MAX = 100
	}

	public static DongleSeriesEnum curDongleSeries = DongleSeriesEnum.Default;

	public static DongleSeriesEnum ProLevel = DongleSeriesEnum.PRO;

	public static DongleSeriesEnum MaxLevel = DongleSeriesEnum.MAX;

	public static IVersionControlManager VersionControlManager { get; set; }

	/// <summary>
	/// 原件在无加密狗或读取失败时返回 true（视为低于配置等级、按等级收敛功能）。
	/// 本产品不启用授权分级，恒定返回 false。
	/// </summary>
	public static bool IsDongleLowerThanConfig(DongleSeriesEnum value)
	{
		return false;
	}
}
