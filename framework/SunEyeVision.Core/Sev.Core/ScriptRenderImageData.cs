using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本 ShowImage 的 <see cref="IImageData"/> 适配器。
/// 原厂 <c>IRender.Image</c> 直接收 <c>Apps.Data.ImageData</c>（ShellRun.xaml.cs:286-302）；
/// 本侧 Core 不引用数据实现程序集，故用最小适配器承载同一份宽高/缓冲/格式，
/// 由渲染控件按原厂口径构造 <c>SunEyeVision.Data.ImageData</c> 后送入 ImageViewBox。
/// </summary>
public sealed class ScriptRenderImageData : IImageData
{
	public ScriptRenderImageData(int width, int height, byte[] buffer, string pixelFormat)
	{
		Width = width;
		Height = height;
		Buffer = buffer;
		PixelFormat = pixelFormat;
	}

	public int Width { get; }

	public int Height { get; }

	public byte[] Buffer { get; set; }

	public string MemoryAddress => null;

	public string PixelFormat { get; }
}
