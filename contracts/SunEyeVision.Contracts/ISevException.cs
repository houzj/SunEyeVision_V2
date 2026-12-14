namespace SunEyeVision.Contracts;

/// <summary>
/// SDK 对外最小异常契约。原声明位于 SunEyeVision.Controls.BaseInterface.ISevException；
/// 为使 Contracts/PlatformSDKCS 的 public 面不依赖内部 UI 程序集，在契约层保留同形声明。
/// </summary>
public interface ISevException
{
	int errorCode { get; }

	string Message { get; }
}
