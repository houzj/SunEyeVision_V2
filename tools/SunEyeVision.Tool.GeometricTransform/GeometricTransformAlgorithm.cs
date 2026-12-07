using System;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.GeometricTransform;

/// <summary>几何变换参数快照（一次执行内不变）。</summary>
internal sealed class GeometricOptions
{
	public int MirrorOrientation;   // 0 无 1 水平 2 垂直 3 水平垂直（IMVSGeometricTransformModuAlgorithm.xml）
	public int RotateAngle;         // 0 0° 1 90° 2 180° 3 270°
}

/// <summary>
/// 图像几何变换（镜像 + 旋转），直接重排像素字节。
///
/// 原厂由原生 IMVSGeometricTransformModu.dll 实现，ProcessAlg 先按 MirrorOrientation 调
/// FlipImage(1=VERTICAL / 2=HORIZONTAL)，再按 RotateAngle 调 RotateImage(1=90 / 2=180 / 3=270)。
/// 枚举取值见 MVD_ImageParamDefine.h:144-159（MVD_IMG_ROTATION_ANGLE / MVD_IMG_FLIP_TYPE），
/// 调用顺序见 IMVSGeometricTransformModu.dll 的 CIMVSGeometricTransformModu::ProcessAlg。
/// 镜像语义见原厂帮助“几何变换”（Applications/Help/CH/GUID-A7C9FF45-....html）：
/// 水平＝以垂直中轴左右互换，垂直＝以水平中轴上下互换，水平垂直＝两者先后各做一次。
///
/// 旋转方向：原厂枚举只标 0/90/180/270 未标方向。这里按「顺时针为正」实现
/// （依据原厂结果角度定义：顺时针旋转角度为正，见仿射/缩放帮助的“检测区域角度”），
/// 该方向为推断，待与原厂实机同图对照后确认；翻转本常量即可整体反转 90/270。
/// </summary>
internal static class GeometricTransformAlgorithm
{
	private const bool RotateClockwise = true;

	public static ImageData Run(ImageData source, GeometricOptions options)
	{
		if (source == null || source.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(source));
		}
		int width = source.Width;
		int height = source.Height;
		if (width <= 0 || height <= 0)
		{
			throw new InvalidOperationException($"几何变换输入图像尺寸非法：{width}x{height}");
		}
		int bytesPerPixel = source.ImageBuffer.Length / (width * height);
		if (bytesPerPixel <= 0 || bytesPerPixel * width * height != source.ImageBuffer.Length)
		{
			throw new InvalidOperationException($"几何变换输入图像缓冲区长度 {source.ImageBuffer.Length} 与尺寸 {width}x{height} 不匹配");
		}

		byte[] mirrored = ApplyMirror(source.ImageBuffer, width, height, bytesPerPixel, options.MirrorOrientation);
		int rotatedWidth;
		int rotatedHeight;
		byte[] result = ApplyRotation(mirrored, width, height, bytesPerPixel, options.RotateAngle, out rotatedWidth, out rotatedHeight);

		return new ImageData
		{
			Width = rotatedWidth,
			Height = rotatedHeight,
			ImageBuffer = result,
			Size = result.Length,
			PixelFormat = source.PixelFormat,
			DetailedPixelFormat = source.DetailedPixelFormat
		};
	}

	private static byte[] ApplyMirror(byte[] buffer, int width, int height, int bytesPerPixel, int orientation)
	{
		switch (orientation)
		{
			case 0:
				return buffer;
			case 1:
				return Map(buffer, width, height, bytesPerPixel, width, height,
					(row, col) => (row, width - 1 - col));
			case 2:
				return Map(buffer, width, height, bytesPerPixel, width, height,
					(row, col) => (height - 1 - row, col));
			case 3:
				return Map(buffer, width, height, bytesPerPixel, width, height,
					(row, col) => (height - 1 - row, width - 1 - col));
			default:
				throw new NotSupportedException($"几何变换镜像方向 {orientation} 不受支持（原厂取值 0/1/2/3）");
		}
	}

	private static byte[] ApplyRotation(byte[] buffer, int width, int height, int bytesPerPixel, int angle, out int outWidth, out int outHeight)
	{
		switch (angle)
		{
			case 0:
				outWidth = width;
				outHeight = height;
				return buffer;
			case 1:
				// 90°：输出宽高互换；顺时针时源 (r,c) 落到目标 (c, H-1-r)，故目标 (r,c) 取源 (H-1-c, r)。
				outWidth = height;
				outHeight = width;
				return RotateClockwise
					? Map(buffer, width, height, bytesPerPixel, outWidth, outHeight, (row, col) => (height - 1 - col, row))
					: Map(buffer, width, height, bytesPerPixel, outWidth, outHeight, (row, col) => (col, width - 1 - row));
			case 2:
				outWidth = width;
				outHeight = height;
				return Map(buffer, width, height, bytesPerPixel, outWidth, outHeight, (row, col) => (height - 1 - row, width - 1 - col));
			case 3:
				outWidth = height;
				outHeight = width;
				return RotateClockwise
					? Map(buffer, width, height, bytesPerPixel, outWidth, outHeight, (row, col) => (col, width - 1 - row))
					: Map(buffer, width, height, bytesPerPixel, outWidth, outHeight, (row, col) => (height - 1 - col, row));
			default:
				throw new NotSupportedException($"几何变换旋转角度 {angle} 不受支持（原厂取值 0/1/2/3）");
		}
	}

	private static byte[] Map(byte[] buffer, int width, int height, int bytesPerPixel, int outWidth, int outHeight, Func<int, int, (int Row, int Col)> mapping)
	{
		byte[] result = new byte[outWidth * outHeight * bytesPerPixel];
		for (int row = 0; row < outHeight; row++)
		{
			int sourceRow = row;
			int targetRowOffset = row * outWidth * bytesPerPixel;
			for (int col = 0; col < outWidth; col++)
			{
				(int Row, int Col) source = mapping(sourceRow, col);
				int sourceOffset = (source.Row * width + source.Col) * bytesPerPixel;
				int targetOffset = targetRowOffset + col * bytesPerPixel;
				Buffer.BlockCopy(buffer, sourceOffset, result, targetOffset, bytesPerPixel);
			}
		}
		return result;
	}
}
