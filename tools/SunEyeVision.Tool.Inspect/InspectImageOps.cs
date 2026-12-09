using System;
using System.Runtime.InteropServices;
using HalconDotNet;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.Inspect;

/// <summary>矩形区域（像素坐标；X = 列、Y = 行；角度为图像坐标下顺时针为正）。</summary>
internal struct InspectRect
{
	public double CenterX;
	public double CenterY;
	public double Width;
	public double Height;
	public double AngleDeg;

	public InspectRect(double centerX, double centerY, double width, double height, double angleDeg)
	{
		CenterX = centerX;
		CenterY = centerY;
		Width = width;
		Height = height;
		AngleDeg = angleDeg;
	}

	public double HalfDiagonal => Math.Sqrt(Width * Width + Height * Height) / 2.0;
}

/// <summary>
/// HALCON 图像小工具：ImageData ↔ HObject、按矩形 ROI 取样成轴对齐小块。
///
/// 取样口径与训练面板一致（InspectPanel.xaml.cs:530-613 用 OpenCV 取训练图并把训练 ROI / 匹配框画到预览上）：
/// 检测与训练都以「ROI 中心 + 宽高 + 角度」定义区域，取图时把区域旋转对齐成轴对齐小块，
/// 这样同一套块比对逻辑在训练期与运行期完全同构。
/// </summary>
internal static class InspectImageOps
{
	/// <summary>本轮允许的唯一像素格式：Mono8（原厂训练面板对非 Gray8 直接拒绝，InspectPanel.xaml.cs:228-232）。</summary>
	public const uint Mono8PixelFormat = 17301505u;

	public static HObject ToHImage(ImageData image)
	{
		if (image == null || image.ImageBuffer == null)
		{
			throw new InvalidOperationException("输入图像为空");
		}
		return ToHImage(image.ImageBuffer, image.Width, image.Height);
	}

	public static HObject ToHImage(byte[] pixels, int width, int height)
	{
		if (pixels == null || pixels.Length < width * height)
		{
			throw new InvalidOperationException(
				$"图像字节数不足：{pixels?.Length ?? 0} < {width}×{height}");
		}
		GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
		try
		{
			HOperatorSet.GenImage1(out HObject image, "byte", width, height, handle.AddrOfPinnedObject());
			return image;
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>把图像像素读成 Mono8 字节（域外像素按 0）。</summary>
	public static byte[] ReadBytes(HObject image, out int width, out int height)
	{
		HOperatorSet.GetImageSize(image, out HTuple w, out HTuple h);
		width = w.I;
		height = h.I;
		w.Dispose();
		h.Dispose();
		HOperatorSet.GetImagePointer1(image, out HTuple pointer, out HTuple type, out HTuple pw, out HTuple ph);
		pw.Dispose();
		ph.Dispose();
		bool isByte = type.S == "byte";
		type.Dispose();
		if (!isByte)
		{
			throw new InvalidOperationException("图像不是 8 位灰度（byte），缺陷检测只支持 Mono8");
		}
		byte[] buffer = new byte[width * height];
		Marshal.Copy(pointer.IP, buffer, 0, buffer.Length);
		pointer.Dispose();
		return buffer;
	}

	/// <summary>按 ROI 取样：返回旋转对齐后的轴对齐小块（宽高取整，至少 1 像素）。</summary>
	public static byte[] SampleRect(byte[] pixels, int width, int height, InspectRect roi, out int patchWidth, out int patchHeight)
	{
		patchWidth = Math.Max(1, (int)Math.Round(roi.Width));
		patchHeight = Math.Max(1, (int)Math.Round(roi.Height));
		if (patchWidth > width || patchHeight > height)
		{
			throw new InvalidOperationException(
				$"ROI 尺寸 {patchWidth}×{patchHeight} 超出图像 {width}×{height}");
		}
		using HObject image = ToHImage(pixels, width, height);
		return SampleRect(image, roi, ref patchWidth, ref patchHeight);
	}

	public static byte[] SampleRect(HObject image, InspectRect roi, ref int patchWidth, ref int patchHeight)
	{
		InspectRect rect = roi;
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			throw new InvalidOperationException($"ROI 尺寸无效：{rect.Width}×{rect.Height}");
		}
		HOperatorSet.HomMat2dIdentity(out HTuple hom);
		try
		{
			// HALCON 的平移参数是 (Tx, Ty) = (列, 行)；旋转/平移都是右乘，故最终 p' = R(-θ)(p - c) + (w/2, h/2)。
			HOperatorSet.HomMat2dTranslate(hom, -rect.CenterX, -rect.CenterY, out HTuple translated);
			hom.Dispose();
			hom = translated;
			HOperatorSet.HomMat2dRotate(hom, -rect.AngleDeg * Math.PI / 180.0, 0, 0, out HTuple rotated);
			hom.Dispose();
			hom = rotated;
			HOperatorSet.HomMat2dTranslate(hom, patchWidth / 2.0, patchHeight / 2.0, out HTuple centered);
			hom.Dispose();
			hom = centered;

			HOperatorSet.AffineTransImage(image, out HObject moved, hom, "bilinear", "false");
			try
			{
				HOperatorSet.CropRectangle1(moved, out HObject cropped, 0, 0, patchHeight - 1, patchWidth - 1);
				try
				{
					return ReadBytes(cropped, out _, out _);
				}
				finally
				{
					cropped.Dispose();
				}
			}
			finally
			{
				moved.Dispose();
			}
		}
		finally
		{
			hom.Dispose();
		}
	}

	/// <summary>按 ROI 取样掩膜时使用最近邻，避免插值把 0/1 掩膜变成灰阶。</summary>
	public static byte[] SampleRectNearest(byte[] pixels, int width, int height, InspectRect roi, int patchWidth, int patchHeight)
	{
		using HObject image = ToHImage(pixels, width, height);
		HOperatorSet.HomMat2dIdentity(out HTuple hom);
		try
		{
			HOperatorSet.HomMat2dTranslate(hom, -roi.CenterX, -roi.CenterY, out HTuple translated);
			hom.Dispose();
			hom = translated;
			HOperatorSet.HomMat2dRotate(hom, -roi.AngleDeg * Math.PI / 180.0, 0, 0, out HTuple rotated);
			hom.Dispose();
			hom = rotated;
			HOperatorSet.HomMat2dTranslate(hom, patchWidth / 2.0, patchHeight / 2.0, out HTuple centered);
			hom.Dispose();
			hom = centered;
			HOperatorSet.AffineTransImage(image, out HObject moved, hom, "nearest_neighbor", "false");
			try
			{
				HOperatorSet.CropRectangle1(moved, out HObject cropped, 0, 0, patchHeight - 1, patchWidth - 1);
				try
				{
					return ReadBytes(cropped, out _, out _);
				}
				finally
				{
					cropped.Dispose();
				}
			}
			finally
			{
				moved.Dispose();
			}
		}
		finally
		{
			hom.Dispose();
		}
	}

	/// <summary>把矩形参数写成 Display/输出口需要的 5 个分量（保持 float 精度，与原厂端口类型一致）。</summary>
	public static void WriteRect(InspectRect rect, Action<string, double> target)
	{
		target("CenterX", rect.CenterX);
		target("CenterY", rect.CenterY);
		target("Width", rect.Width);
		target("Height", rect.Height);
		target("Angle", rect.AngleDeg);
	}

	/// <summary>
	/// HALCON 序列化项字节 → NCC 模型句柄（与 HalconNccMatchModel.DeserializeModel:499-523 同口径：
	/// create_serialized_item_ptr + deserialize_ncc_model；直接调 deserialize_ncc_model 传字节会失败）。
	/// </summary>
	public static HTuple DeserializeNccModel(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			throw new InvalidOperationException("定位模型字节为空");
		}
		IntPtr buffer = Marshal.AllocHGlobal(payload.Length);
		try
		{
			Marshal.Copy(payload, 0, buffer, payload.Length);
			using HTuple pointer = new HTuple(buffer);
			using HTuple size = new HTuple(payload.Length);
			HOperatorSet.CreateSerializedItemPtr(pointer, size, "true", out HTuple item);
			try
			{
				HOperatorSet.DeserializeNccModel(item, out HTuple modelId);
				return modelId;
			}
			finally
			{
				HOperatorSet.ClearSerializedItem(item);
				item.Dispose();
			}
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
