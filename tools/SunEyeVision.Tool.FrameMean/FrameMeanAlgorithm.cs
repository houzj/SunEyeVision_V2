using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.FrameMean;

/// <summary>
/// 帧平均累加器（原厂 ImageProcessing/IMVSFrameMeanModu，原生 MVDImageFrameMeanCpp.dll）。
///
/// 原厂帮助 Applications/Help/CH/GUID-3A646FBA-2A8E-43B8-8FE4-37EE0B28F7DA.html：
/// 对最多 100 张输入图像按相同像素位置累加求均值，输出均值图像；命令有三种：
/// 统计当前图像 / 不统计当前图像 / 清空统计图像。输出仅支持 MONO8。
/// 命令取值与计数回写格式按原厂控件取证（IMVSFrameMeanModuControl 反编译 GetParamUnit）：
/// <c>Params["ProcStep"] = "&lt;命令&gt;*&lt;已统计数&gt;*&lt;是否均值&gt;"</c>，命令 1 为统计当前图像，
/// 统计上限 100（StartRunOnce 中 &gt;=100 即拒绝），其余取值按帮助顺序为 2 不统计、3 清空。
/// </summary>
internal sealed class FrameMeanAccumulator
{
	private const int MaxImages = 100;

	private long[] _sum;
	private int _count;
	private int _width;
	private int _height;

	public int Count => _count;

	/// <summary>累加当前图像并输出均值；已达上限时按原厂控件口径拒绝。</summary>
	public ImageData Add(ImageData image)
	{
		EnsureSize(image);
		byte[] src = image.ImageBuffer;
		for (int i = 0; i < src.Length; i++)
		{
			_sum[i] += src[i];
		}
		_count++;
		if (_count > MaxImages)
		{
			throw new InvalidOperationException($"帧平均统计图像上限：{MaxImages} 张（原厂上限 100）");
		}
		return BuildMean(image.Width, image.Height);
	}

	/// <summary>不统计当前图像：输出已统计的均值；尚未统计时输出全 0 图。</summary>
	public ImageData Current(int width, int height)
	{
		if (_sum == null || _width != width || _height != height)
		{
			return Zero(width, height);
		}
		return _count == 0 ? Zero(width, height) : BuildMean(width, height);
	}

	/// <summary>清空统计图像：累加和与计数归零，输出清零后的均值图像。</summary>
	public ImageData Clear(int width, int height)
	{
		_sum = null;
		_count = 0;
		_width = width;
		_height = height;
		return Zero(width, height);
	}

	private void EnsureSize(ImageData image)
	{
		if (_sum != null && _width == image.Width && _height == image.Height)
		{
			return;
		}
		_sum = new long[image.Width * image.Height];
		_count = 0;
		_width = image.Width;
		_height = image.Height;
	}

	private ImageData BuildMean(int width, int height)
	{
		byte[] buffer = new byte[width * height];
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = (byte)Math.Clamp((int)Math.Round(_sum[i] / (double)_count), 0, 255);
		}
		return Create(width, height, buffer);
	}

	private static ImageData Zero(int width, int height)
	{
		return Create(width, height, new byte[width * height]);
	}

	private static ImageData Create(int width, int height, byte[] buffer)
	{
		return new ImageData
		{
			Width = width,
			Height = height,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = System.Windows.Media.PixelFormats.Gray8,
			DetailedPixelFormat = 17301505u
		};
	}
}
