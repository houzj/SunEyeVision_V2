using System;
using System.Runtime.InteropServices;
using System.Windows.Media;
using HalconDotNet;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageFixture;

/// <summary>
/// 图像修正算法（HALCON 链路）。
///
/// 原厂由原生 IMVSImageFixtureModu.dll 完成；本类按手册 13.10.9「图像修正」语义实现：
/// 根据位置修正信息（基准位姿 → 运行位姿）对图像做仿射纠偏，把运行位姿下的物体
/// 映射回基准位姿。输出图像分辨率与输入一致。
/// </summary>
internal static class ImageFixtureAlgorithm
{
	private const uint Mono8PixelFormat = 17301505u;

	/// <summary>把 MONO8 图像数据转成 HALCON 图像；调用方负责释放返回对象。</summary>
	public static HObject ToHImage(ImageData image)
	{
		GCHandle handle = GCHandle.Alloc(image.ImageBuffer, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject himage, "byte", image.Width, image.Height, handle.AddrOfPinnedObject());
			return himage;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 仿射纠偏：把运行位姿图像内容映射回基准位姿。
	/// 点变换 p' = t_base + R(θb)·S_b·S_r⁻¹·R(-θr)·(p - t_run)，
	/// 其中 p 在 (列x, 行y) 图像坐标下，正角为屏幕顺时针（VM 手册角度口径）。
	/// 输出分辨率与输入一致（登记差异清单：原厂输出尺寸规则未逐字取证，按画布不变形处理）。
	/// </summary>
	public static ImageData Run(ImageData source, FixturePose basePose, FixturePose runPose)
	{
		double radB = basePose.AngleDeg * Math.PI / 180.0;
		double radR = runPose.AngleDeg * Math.PI / 180.0;

		// R(θ)（图像坐标 y 向下，正角屏幕顺时针）：[cosθ, -sinθ; sinθ, cosθ]，作用于 (x=列, y=行)
		double cosB = Math.Cos(radB);
		double sinB = Math.Sin(radB);
		double cosR = Math.Cos(radR);
		double sinR = Math.Sin(radR);

		// A = R(θb)·S_b·S_r⁻¹·R(-θr)
		double a11 = cosB * basePose.ScaleX * cosR / runPose.ScaleX + sinB * basePose.ScaleY * sinR / runPose.ScaleY;
		double a12 = -cosB * basePose.ScaleX * sinR / runPose.ScaleX + sinB * basePose.ScaleY * cosR / runPose.ScaleY;
		double a21 = -sinB * basePose.ScaleX * cosR / runPose.ScaleX + cosB * basePose.ScaleY * sinR / runPose.ScaleY;
		double a22 = sinB * basePose.ScaleX * sinR / runPose.ScaleX + cosB * basePose.ScaleY * cosR / runPose.ScaleY;

		// b = t_base - A·t_run
		double tx = basePose.PointX - (a11 * runPose.PointX + a12 * runPose.PointY);
		double ty = basePose.PointY - (a21 * runPose.PointX + a22 * runPose.PointY);

		// HALCON 2D 齐次矩阵元组顺序：[a, b, tx, c, d, ty]，x=列、y=行
		HTuple homMat2D = new HTuple(new double[6] { a11, a12, tx, a21, a22, ty });

		HObject sourceImage = ToHImage(source);
		try
		{
			HOperatorSet.AffineTransImageSize(sourceImage, out HObject corrected, homMat2D, "constant",
				source.Width, source.Height);
			return ToImageData(corrected);
		}
		finally
		{
			sourceImage.Dispose();
		}
	}

	private static ImageData ToImageData(HObject image)
	{
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple _, out HTuple width, out HTuple height);
		int w = width.I;
		int h = height.I;
		byte[] buffer = new byte[w * h];
		Marshal.Copy(new IntPtr(pointer.L), buffer, 0, buffer.Length);
		return new ImageData
		{
			Width = w,
			Height = h,
			ImageBuffer = buffer,
			Size = buffer.Length,
			PixelFormat = PixelFormats.Gray8,
			DetailedPixelFormat = Mono8PixelFormat
		};
	}
}
