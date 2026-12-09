using HalconDotNet;

namespace SunEyeVision.Tool.CoordinateTransform;

/// <summary>
/// 坐标转换算法（原厂 Calculation/CoordinateTransform）。
///
/// 原理取原厂帮助《坐标转换 · 模块原理》：
///   「通过获取到的划片区域在原图中的划片中心点坐标、宽、高，计算出划片区域左上角在原图中的坐标 P，
///     再将需要转换点的坐标加上坐标 P，即可得到转换点在原图中的坐标信息。」
/// 即 P = (中心点X − 划片宽/2, 中心点Y − 划片高/2)，Dst = Src + P。
/// 帮助《参数配置》另明确：「坐标转换使能」关闭时，输入点和输出点的数据完全一致。
///
/// 实现用 HALCON 齐次矩阵表达该平移（rule-014：只用 HOperatorSet 静态算子）。
/// 未确认（已登记差异）：帮助「模块结果」小节把输出点写成「输入点旋转后得到的点」，
/// 但该模块输入端口没有任何角度项（CoordinateTransform.xml 输入只有点、宽、高），按原理段实现为纯平移。
/// </summary>
internal static class CoordinateTransformAlgorithm
{
	/// <summary>按划片信息把输入点换算到原图坐标。</summary>
	public static CoordinateTransformPoint Run(CoordinateTransformInput input)
	{
		if (!input.CorrectEnable)
		{
			// 原厂帮助：关闭坐标转换使能时输入点与输出点完全一致。
			return new CoordinateTransformPoint(input.SourceX, input.SourceY);
		}

		double offsetX = input.DicingCenterX - (input.DicingWidth / 2.0);
		double offsetY = input.DicingCenterY - (input.DicingHeight / 2.0);

		HOperatorSet.HomMat2dIdentity(out HTuple identity);
		HOperatorSet.HomMat2dTranslate(identity, offsetX, offsetY, out HTuple translate);
		HOperatorSet.AffineTransPoint2d(translate, input.SourceX, input.SourceY, out HTuple dstX, out HTuple dstY);

		return new CoordinateTransformPoint(dstX.D, dstY.D);
	}
}

/// <summary>坐标转换输入：划片中心点 / 划片宽高 / 待转换点 / 使能。</summary>
internal readonly struct CoordinateTransformInput
{
	public CoordinateTransformInput(
		bool correctEnable,
		double dicingCenterX, double dicingCenterY,
		double dicingWidth, double dicingHeight,
		double sourceX, double sourceY)
	{
		CorrectEnable = correctEnable;
		DicingCenterX = dicingCenterX;
		DicingCenterY = dicingCenterY;
		DicingWidth = dicingWidth;
		DicingHeight = dicingHeight;
		SourceX = sourceX;
		SourceY = sourceY;
	}

	public bool CorrectEnable { get; }

	public double DicingCenterX { get; }

	public double DicingCenterY { get; }

	public double DicingWidth { get; }

	public double DicingHeight { get; }

	public double SourceX { get; }

	public double SourceY { get; }
}

/// <summary>坐标转换输出点。</summary>
internal readonly struct CoordinateTransformPoint
{
	public CoordinateTransformPoint(double x, double y)
	{
		X = x;
		Y = y;
	}

	public double X { get; }

	public double Y { get; }
}
