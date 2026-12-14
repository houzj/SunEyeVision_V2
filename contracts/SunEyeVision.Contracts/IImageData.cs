namespace SunEyeVision.Contracts;

/// <summary>
/// SDK 对外最小图像数据契约。原声明位于 SunEyeVision.Controls.RenderInterface.IImageData；
/// 为使 Contracts/PlatformSDKCS 的 public 面不依赖内部 UI 程序集，在契约层保留同形声明。
/// </summary>
public interface IImageData
{
	int Width { get; }

	int Height { get; }

	byte[] Buffer { get; set; }

	string MemoryAddress { get; }

	string PixelFormat { get; }
}
