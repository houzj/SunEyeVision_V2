using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using Binarization = SunEyeVision.Tool.ImageBinarization;
using Enhance = SunEyeVision.Tool.ImageEnhance;
using Filter = SunEyeVision.Tool.ImageFilter;
using Morph = SunEyeVision.Tool.ImageMorph;
using Shade = SunEyeVision.Tool.ShadeCorrect;

namespace SunEyeVision.Tool.ImageCombineProcess;

/// <summary>组合处理结果：<see cref="OutputImage"/> 是链尾图像，<see cref="ProcessImage"/> 是参数页选中的中间结果图。</summary>
internal sealed class CombineResult
{
	/// <summary>输出图像（原厂 <c>OutputImage.OutImage</c>，ProcessOutputRst 的 pOutImage）。</summary>
	public ImageData OutputImage;

	/// <summary>处理结果图像（原厂 <c>PImage.ProcImage</c>；未选中步骤时为输入原图）。</summary>
	public ImageData ProcessImage;
}

/// <summary>
/// 图像组合处理（原厂 ImageProcessing/IMVSImageCombineProcessModu）。
///
/// 语义取自 <c>IMVSImageCombineProcessModu.dll</c>
/// （SHA256 08603e8ee31212272d7bbe5705a202d65b3979b695f40275978c2a5f164fbe9e）：
/// <list type="bullet">
/// <item><c>CMyAlgorithmManager::Process</c> @0x180022550：按 <c>nProcessCount</c> 顺序遍历步骤，
///   <c>bEnabled == 0</c> 跳过；按 <c>nTypeIndex</c> 分发到 1 二值化 / 2 形态学 / 3 滤波 / 4 增强 / 5 阴影校正，
///   每步输出作为下一步输入；<c>nTypeIndex</c> 不在 1..5 时打日志并返回 <c>0xE00000FF</c>。</item>
/// <item>同函数：<c>*(int *)(this + 0x15e14) == i</c> 时把该步输出记为结果图（参数页选中的「处理结果图」序号，
///   0 基，对应控件写入的 <c>ProcedureImageIndex</c>）。</item>
/// <item><c>ProcessOutputRst</c> @0x1800237a0：结果图为空时按输入图发布 <c>ProcImage</c>；输出 ROI 由输入 ROI 原样回传。</item>
/// <item>五个 <c>ProcessImage*</c> 各自按 <c>nAlgorithmIndex</c> 把参数值串写进同名算法参数：
///   Binary 0x180022870、Morph 0x180023220、Filter 0x180022f20、Enhance 0x180022be0、ShadeCorrect 0x1800234e0。</item>
/// </list>
///
/// 子算法实现复用已交付的五个工具算法源文件（链接编译，非复制）：它们与原生侧一样按同名参数驱动，
/// 因此这里只做「AlgorithmIndex → 参数名」与「链式传递」两层映射。
///
/// 未迁移（与原厂差异，按纪律显式报错，不静默降级）：
/// 原厂把输入 ROI 列表（<c>param_1+0x20..0x28</c> 经 <c>vt+0x20</c>）与输入掩膜（<c>+0x110/+0x118</c> 经 <c>vt+0x80</c>）
/// 下发给每个子算法做限域处理；本方五个子算法中只有二值化支持掩膜、均不支持 ROI 限域，
/// 因此当前组合链按整幅图像处理，连接输入掩膜 / 扇环 ROI / 位置修正时直接报错。
/// </summary>
internal static class ImageCombineProcessAlgorithm
{
	/// <summary>原厂 Process 中未知类别与空输出的返回码 <c>-0x1fffff01</c>。</summary>
	public const uint UnknownTypeCode = 0xE00000FFu;

	/// <summary>原厂 Process 中空入参的返回码 <c>-0x1fffffff</c>。</summary>
	public const uint NullArgumentCode = 0xE0000001u;

	/// <summary>
	/// 按顺序执行组合链。
	/// </summary>
	/// <param name="input">输入图像（<c>InputImage.InImage</c>）。</param>
	/// <param name="steps">参数页给出的处理步骤（空链时输出即输入）。</param>
	/// <param name="procedureImageIndex">结果图步骤序号（0 基；-1 或未命中表示不选，结果图回落为输入图）。</param>
	public static CombineResult Run(ImageData input, IReadOnlyList<ImageProcessStep> steps, int procedureImageIndex)
	{
		if (input?.ImageBuffer == null)
		{
			throw new ArgumentNullException(nameof(input));
		}
		steps ??= Array.Empty<ImageProcessStep>();

		ImageData current = input;
		ImageData processImage = null;
		for (int i = 0; i < steps.Count; i++)
		{
			ImageProcessStep step = steps[i];
			if (step == null || !step.Enabled)
			{
				continue;
			}
			current = Apply(step, current);
			if (i == procedureImageIndex)
			{
				processImage = current;
			}
		}

		return new CombineResult
		{
			OutputImage = current,
			ProcessImage = processImage ?? input
		};
	}

	/// <summary>执行单个步骤；类别不在 1..5 时按原厂口径报错（返回码 0xE00000FF）。</summary>
	private static ImageData Apply(ImageProcessStep step, ImageData image)
	{
		switch (step.TypeIndex)
		{
			case ImageProcessTypes.Binary:
				return ApplyBinary(step, image);
			case ImageProcessTypes.Morph:
				return ApplyMorph(step, image);
			case ImageProcessTypes.Filter:
				return ApplyFilter(step, image);
			case ImageProcessTypes.Enhance:
				return ApplyEnhance(step, image);
			case ImageProcessTypes.ShadeCorrect:
				return ApplyShadeCorrect(step, image);
			default:
				throw new NotSupportedException(
					$"图像合成步骤类别 nTypeIndex={step.TypeIndex} 不受支持（原厂仅定义 1 二值化 / 2 形态学 / 3 滤波 / 4 增强 / 5 阴影校正，返回码 0x{UnknownTypeCode:X8}）");
		}
	}

	/// <summary>二值化步骤：ProcessImageBinary 0x180022870 的九个参数槽位。</summary>
	private static ImageData ApplyBinary(ImageProcessStep step, ImageData image)
	{
		Binarization.BinaryOptions options = new Binarization.BinaryOptions
		{
			BinaryType = ImageProcessValue.ToInt(step.Parameters, 0x070501, 1),
			LowThreshold = ImageProcessValue.ToDouble(step.Parameters, 0x070502, 0),
			HighThreshold = ImageProcessValue.ToDouble(step.Parameters, 0x070503, 255),
			KernelWidth = ImageProcessValue.ToInt(step.Parameters, 0x070504, 3),
			KernelHeight = ImageProcessValue.ToInt(step.Parameters, 0x070505, 3),
			GaussKernelSize = ImageProcessValue.ToInt(step.Parameters, 0x070506, 3),
			GaussSigma = ImageProcessValue.ToDouble(step.Parameters, 0x070507, 1),
			CompareType = ImageProcessValue.ToInt(step.Parameters, 0x07050C, 0),
			ThresholdOffset = ImageProcessValue.ToDouble(step.Parameters, 0x07050D, 0),
			NonRoiType = 0,
			// 组合包参数页只声明 4 种二值化（HardThreshold/MeanThreshold/GaussianThreshold/OTSU，
			// IMVSImageCombineProcessModuAlgorithmTab.xml 的 IMVSBinaryModu 枚举），没有 Sauvola 及其调整项；
			// 这四项固定 0，OTSU 的取暗/亮方向由此取「暗」（与子工具同口径）。
			SauvolaAdjustCoef = 0,
			SauvolaRange = 0,
			SauvolaSegType = 0,
			SauvolaWinWidth = 0,
			SauvolaWinHeight = 0
		};
		Binarization.BinaryOutput output = Binarization.ImageBinarizationAlgorithm.Run(image, options, default, null);
		return output.Image;
	}

	/// <summary>形态学步骤：ProcessImageMorph 0x180023220 的五个参数槽位。</summary>
	private static ImageData ApplyMorph(ImageProcessStep step, ImageData image)
	{
		Morph.MorphOptions options = new Morph.MorphOptions
		{
			MorphType = ImageProcessValue.ToInt(step.Parameters, 0x070101, 1),
			MorphShape = ImageProcessValue.ToInt(step.Parameters, 0x070102, 0),
			Iterations = ImageProcessValue.ToInt(step.Parameters, 0x070103, 1),
			KernelWidth = ImageProcessValue.ToInt(step.Parameters, 0x070104, 3),
			KernelHeight = ImageProcessValue.ToInt(step.Parameters, 0x070105, 3)
		};
		return Morph.ImageMorphAlgorithm.Run(image, options);
	}

	/// <summary>滤波步骤：ProcessImageFilter 0x180022f20 的六个参数槽位（边缘阈值拆成高/低两个索引）。</summary>
	private static ImageData ApplyFilter(ImageProcessStep step, ImageData image)
	{
		Filter.FilterOptions options = new Filter.FilterOptions
		{
			FilterType = ImageProcessValue.ToInt(step.Parameters, 0x070401, 1),
			KernelWidth = ImageProcessValue.ToInt(step.Parameters, 0x070402, 3),
			KernelHeight = ImageProcessValue.ToInt(step.Parameters, 0x070403, 3),
			GaussKernelSize = ImageProcessValue.ToInt(step.Parameters, 0x070404, 3),
			EdgeLow = ImageProcessValue.ToInt(step.Parameters, 0x070407, 0),
			EdgeHigh = ImageProcessValue.ToInt(step.Parameters, 0x070406, 0)
		};
		return Filter.ImageFilterAlgorithm.Run(image, options);
	}

	/// <summary>增强步骤：ProcessImageEnhance 0x180022be0 的七个参数槽位。</summary>
	private static ImageData ApplyEnhance(ImageProcessStep step, ImageData image)
	{
		Enhance.EnhanceOptions options = new Enhance.EnhanceOptions
		{
			EnhanceType = ImageProcessValue.ToInt(step.Parameters, 0x070001, 4),
			ContrastFactor = ImageProcessValue.ToInt(step.Parameters, 0x070002, 100),
			SharpenStrength = ImageProcessValue.ToInt(step.Parameters, 0x070003, 0),
			Gamma = ImageProcessValue.ToDouble(step.Parameters, 0x070004, 1),
			SharpenKernelSize = ImageProcessValue.ToInt(step.Parameters, 0x070005, 3),
			BrightGain = ImageProcessValue.ToInt(step.Parameters, 0x070011, 0),
			BrightOffset = ImageProcessValue.ToInt(step.Parameters, 0x070012, 0)
		};
		return Enhance.ImageEnhanceAlgorithm.Run(image, options);
	}

	/// <summary>阴影校正步骤：ProcessImageShadeCorrect 0x1800234e0 的五个参数槽位。</summary>
	private static ImageData ApplyShadeCorrect(ImageProcessStep step, ImageData image)
	{
		Shade.ShadeOptions options = new Shade.ShadeOptions
		{
			Direction = ImageProcessValue.ToInt(step.Parameters, 0x07000C, 3),
			Ratio = ImageProcessValue.ToInt(step.Parameters, 0x07000D, 1),
			Gain = ImageProcessValue.ToInt(step.Parameters, 0x07000E, 0),
			Offset = ImageProcessValue.ToInt(step.Parameters, 0x07000F, 0x80),
			Noise = ImageProcessValue.ToInt(step.Parameters, 0x070010, 0)
		};
		return Shade.ShadeCorrectAlgorithm.Run(image, options, static (_, _) => true);
	}
}
