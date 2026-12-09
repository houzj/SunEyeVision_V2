using System;
using System.Collections.Generic;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Tool.CircleFind;

namespace SunEyeVision.Tool.MatrixCircleFind;

/// <summary>
/// 阵列圆检测区（像素坐标）。矩形 + 横向个数 M + 纵向个数 N + 单圆内/外径，
/// 由参数页 <c>RoiType</c> 的 <see cref="RoiMatrixCircle"/> 条目按图像尺寸还原。
/// </summary>
internal sealed class MatrixCircleGrid
{
	/// <summary>矩形检测区中心 X（像素）。</summary>
	public double CenterX { get; init; }

	/// <summary>矩形检测区中心 Y（像素）。</summary>
	public double CenterY { get; init; }

	/// <summary>矩形检测区宽（像素）。</summary>
	public double Width { get; init; }

	/// <summary>矩形检测区高（像素）。</summary>
	public double Height { get; init; }

	/// <summary>矩形检测区角度（度，顺时针为正）。</summary>
	public double AngleDegrees { get; init; }

	/// <summary>横向圆个数 M（手册 .tools/vm-manual.txt:2725）。</summary>
	public uint M { get; init; }

	/// <summary>纵向圆个数 N（手册 .tools/vm-manual.txt:2725）。</summary>
	public uint N { get; init; }

	/// <summary>单个圆外径（像素，来自 ROI 的 Radius/MaxRadius）。</summary>
	public double Radius { get; init; }

	/// <summary>单个圆内径（像素，来自 ROI 的 MinRadius）。</summary>
	public double MinRadius { get; init; }

	public int CellCount => (int)(M * N);

	/// <summary>
	/// 格子 (col,row) 的圆心（像素）。换算证据：
	/// 画布侧 <c>MartrixCircleBackControl.DrawCircles</c>（controls/SunEyeVision.BaseControls/
	/// SevBaseControls.Base.ImageView.ROI/MartrixCircleBackControl.xaml.cs:196-214）——
	/// 纵向步距 <c>Height/(N-1)</c>、横向步距 <c>Width/(M-1)</c>（只有 1 个时步距 0），
	/// 圆心在矩形局部坐标 <c>(col*stepX, row*stepY)</c>（原点 = 矩形左上角，即相对矩形中心偏移
	/// <c>(col*stepX − 宽/2, row*stepY − 高/2)</c>），整组圆随矩形绕其中心一起旋转（RectAngle 绑模型 Angle）。
	/// 序号 = <c>row*M + col</c>（同文件 :213、:219、:225 给每个圆标的编号）。
	/// </summary>
	public (double X, double Y) CellCenter(int col, int row)
	{
		double stepX = M > 1 ? Width / (M - 1) : 0d;
		double stepY = N > 1 ? Height / (N - 1) : 0d;
		// 圆心在矩形局部坐标里的位置（原点 = 矩形左上角）。
		double localX = col * stepX - Width / 2d;
		double localY = row * stepY - Height / 2d;
		double radians = AngleDegrees * Math.PI / 180d;
		double cos = Math.Cos(radians);
		double sin = Math.Sin(radians);
		// 图像坐标 y 向下：正角度顺时针，故用标准旋转矩阵即可落到顺时针方向；旋转中心是矩形中心。
		return (CenterX + localX * cos - localY * sin, CenterY + localX * sin + localY * cos);
	}
}

/// <summary>单格查找结果：状态 1 = 找到圆（手册 .tools/vm-manual.txt:7520 附近「1代表查找到圆，0代表未查找到圆」）。</summary>
internal sealed class MatrixCircleCellResult
{
	public int Index { get; init; }

	public int Col { get; init; }

	public int Row { get; init; }

	public double CenterX { get; init; }

	public double CenterY { get; init; }

	/// <summary>1 = 找到圆，0 = 未找到（含拟合失败）。</summary>
	public int Status { get; set; }

	/// <summary>该格是否通过判据（半径/拟合误差/拟合点数）。</summary>
	public bool Passed { get; set; }

	/// <summary>成功时的圆查找结果；失败为 null。</summary>
	public CircleFindOutcome Outcome { get; set; }

	/// <summary>失败原因（仅用于日志/异常信息，不发布）。</summary>
	public string FailureReason { get; set; }
}

/// <summary>
/// 「输出圆个数」判据（OutputCircleNumEnable / OutputCircleNumLimitLow / OutputCircleNumLimitHigh）。
/// 单独成结构是为了不改动共享的 <see cref="CircleFindOptions"/>（圆查找没有这两项判据）。
/// 声明与区间：IMVSMatrixCircleFindModuAlgorithmTab.xml:463-515。
/// </summary>
internal readonly struct MatrixCircleCountLimit
{
	public MatrixCircleCountLimit(bool enable, int low, int high)
	{
		Enable = enable;
		Low = low;
		High = high;
	}

	public bool Enable { get; }

	public int Low { get; }

	public int High { get; }
}

/// <summary>一次阵列圆查找的完整结果。</summary>
internal sealed class MatrixCircleFindResult
{
	public List<MatrixCircleCellResult> Cells { get; } = new List<MatrixCircleCellResult>();

	/// <summary>找到的圆个数（= 状态为 1 的格子数，对应输出 MatrixCircleFindNum）。</summary>
	public int FoundCount { get; set; }

	/// <summary>模块判定：所有格都找到圆且都通过判据，并且输出圆个数在限制内。</summary>
	public bool Passed { get; set; }
}

/// <summary>
/// 阵列圆查找算法：把阵列 ROI 展开成 M×N 个格子，逐格复用已交付的圆查找
/// （tools/SunEyeVision.Tool.CircleFind/CircleFindAlgorithm.cs，链接进本程序集）：
/// 格内以「内径=ROI MinRadius、外径=ROI Radius、整圆」组搜索带 → 径向卡尺求边 → 剔除 → 圆拟合 → 判据。
///
/// 与圆查找的差异（原厂同源，手册 .tools/vm-manual.txt:7334-7336「阵列圆查找的算法原理基于圆查找」）：
///   · 单格失败不中断整次执行：状态置 0 继续下一格（手册：输出每个圆是否存在）；
///   · 模块判定额外看「输出圆个数」区间（OutputCircleNumEnable/Low/High，AlgorithmTab.xml:463-515）；
///   · 格内不再做初定位：格子本身就是扇环，CoarseDetectFlag/CCDSampleScale/CCDCircleThresh 不改变行为
///     （阵列布点来自 ROI，初定位在阵列语境下无对应语义，属未取证项，报告登记）。
/// </summary>
internal static class MatrixCircleFindAlgorithm
{
	/// <summary>Mono8 协议码（ImageData.IMVS_PIX_MONO8）。</summary>
	internal const uint Mono8PixelFormat = 17301505u;

	/// <summary>
	/// 位深守卫：只迁移了 Mono8 链路。framework 的 <c>GetPixelFormatByProtocol</c> 会把未知协议码
	/// 折叠成 Gray8（framework/SunEyeVision.Data/Apps.Data/ImageData.cs:466-478），
	/// 因此必须看 DetailedPixelFormat，16bit/彩色显式拒绝，不能按 8 位把缓冲静默截断
	/// （口径同 Caliper / RectFind / QuadrangleFind）。
	/// </summary>
	public static void EnsureMono8(ImageData image)
	{
		if (image == null)
		{
			throw new ArgumentNullException(nameof(image));
		}
		if (image.DetailedPixelFormat != 0 && image.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException(
				$"阵列圆查找工具只支持黑白 8 位（Mono8）输入，当前像素格式 {image.DetailedPixelFormat}；请先转换为 Mono8。");
		}
	}

	public static MatrixCircleFindResult Run(ImageData image, MatrixCircleGrid grid, CircleFindOptions options,
		MatrixCircleCountLimit countLimit, Func<double, double, bool> isBlindArea = null)
	{
		EnsureMono8(image);
		if (grid == null)
		{
			throw new ArgumentNullException(nameof(grid));
		}
		if (grid.M == 0 || grid.N == 0)
		{
			throw new InvalidOperationException(
				$"阵列圆检测区无效：横向个数 M={grid.M}、纵向个数 N={grid.N}，两者都必须大于 0。");
		}
		if (!(grid.Radius > 0))
		{
			throw new InvalidOperationException(
				$"阵列圆检测区无效：单圆外径 {grid.Radius} 必须大于 0（参数页 ROI 的「外径」）。");
		}
		if (grid.MinRadius < 0 || grid.MinRadius >= grid.Radius)
		{
			throw new InvalidOperationException(
				$"阵列圆检测区无效：单圆内径 {grid.MinRadius} 必须落在 [0, 外径 {grid.Radius}) 内（参数页 ROI 的「内径」）。");
		}

		var result = new MatrixCircleFindResult();
		int index = 0;
		for (int row = 0; row < grid.N; row++)
		{
			for (int col = 0; col < grid.M; col++)
			{
				(double centerX, double centerY) = grid.CellCenter(col, row);
				var cell = new MatrixCircleCellResult
				{
					Index = index++,
					Col = col,
					Row = row,
					CenterX = centerX,
					CenterY = centerY
				};
				var annulus = new SearchAnnulus
				{
					CenterX = centerX,
					CenterY = centerY,
					InnerRadius = grid.MinRadius,
					OuterRadius = grid.Radius,
					StartAngle = 0d,
					AngleExtend = 360d
				};
				try
				{
					cell.Outcome = CircleFindAlgorithm.Run(image, annulus, options, isBlindArea);
					cell.Status = 1;
					cell.Passed = cell.Outcome.Passed;
				}
				catch (InvalidOperationException exception)
				{
					// 单格没找到边/拟合失败：状态 0，继续下一格（原厂按格输出是否存在）。
					cell.Status = 0;
					cell.Passed = false;
					cell.FailureReason = exception.Message;
				}
				if (cell.Status == 1)
				{
					result.FoundCount++;
				}
				result.Cells.Add(cell);
			}
		}

		result.Passed = Judge(countLimit, result, grid.CellCount);
		return result;
	}

	/// <summary>
	/// 判定：每个格都找到圆（状态 1）、每格都通过圆查找判据（半径/拟合误差/拟合点数），
	/// 且「输出圆个数」开关打开时找到个数落在区间内。
	/// 圆查找判据来源见 CircleFindAlgorithm.Judge（IMVSCircleFindModuAlgorithmTab.xml 同名列）；
	/// 输出圆个数判据见 IMVSMatrixCircleFindModuAlgorithmTab.xml:463-515（OutputCircleNumEnable/LimitLow/LimitHigh）。
	/// </summary>
	private static bool Judge(MatrixCircleCountLimit countLimit, MatrixCircleFindResult result, int cellCount)
	{
		foreach (MatrixCircleCellResult cell in result.Cells)
		{
			if (cell.Status != 1 || !cell.Passed)
			{
				return false;
			}
		}
		if (countLimit.Enable
			&& (result.FoundCount < countLimit.Low || result.FoundCount > countLimit.High))
		{
			return false;
		}
		return cellCount > 0;
	}
}
