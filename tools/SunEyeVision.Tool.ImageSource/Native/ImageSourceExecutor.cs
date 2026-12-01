using System;
using System.IO;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

namespace SunEyeVision.Tool.ImageSource.Native;

/// <summary>
/// 图像源模块的托管执行体：原厂执行在服务端模块（<c>ImageSourceModule.dll</c>）里完成，
/// 客户端 <see cref="ImageSourceModuleTool.Run"/> 只下发执行命令。
/// 本类替代服务端那一步：按模块当前的图像路径读图，并把结果写成原厂
/// <see cref="ImageSourceResult"/> 能映射的端口值
/// （<c>Image</c>/<c>Width</c>/<c>Height</c>/<c>PixelFormat</c>，
/// 见 <c>ModuleResultManager.SetImageResultData</c> 的取值名）。
/// </summary>
/// <remarks>
/// 联调口径：单通道按 Mono8（<c>17301505</c>）输出，彩色输入先转灰度；
/// 相机采集与多图轮播未接，属未实现范围。
/// </remarks>
public static class ImageSourceExecutor
{
	/// <summary>原厂像素格式编码：Mono8。</summary>
	public const int PixelFormatMono8 = 17301505;

	/// <summary>执行一次图像源模块，返回原厂错误码（0 成功）。</summary>
	public static int Execute(uint moduleId)
	{
		if (!PlatformKernel.TryGetImageSourcePath(moduleId, out string path))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!File.Exists(path))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		using HImage source = new HImage(path);
		HOperatorSet.CountChannels(source, out HTuple channels);
		HImage gray = source;
		HObject grayObject = null;
		try
		{
			if (channels.I > 1)
			{
				HOperatorSet.Rgb1ToGray(source, out grayObject);
				gray = new HImage(grayObject);
			}
			IntPtr pointer = gray.GetImagePointer1(out string type, out int width, out int height);
			_ = type;
			int length = width * height;
			byte[] pixels = new byte[length];
			Marshal.Copy(pointer, pixels, 0, length);

			var publisher = new ModuleResultPublisher();
			publisher.AddImage("Image", pixels);
			publisher.AddInt("Width", width);
			publisher.AddInt("Height", height);
			publisher.AddInt("PixelFormat", PixelFormatMono8);
			publisher.AddInt("FrameNum", 1);
			byte[] payload = publisher.Build(out int count);
			PlatformKernel.PublishModuleResult(moduleId, payload, count);
			return 0;
		}
		finally
		{
			if (gray != source)
			{
				gray.Dispose();
			}
			grayObject?.Dispose();
		}
	}
}
