using System;
using System.Collections.Generic;
using HalconDotNet;

namespace SunEyeVision.Tool.Inspect;

/// <summary>
/// 训练：把「训练图（可多张 OK 图）+ 训练区域 + 可选掩膜 + 可选定位模型」建成 <see cref="InspectModel"/>。
///
/// 与原厂训练面板的对应关系（legacy .../IMVSInspectModuControl）：
/// - 训练区域由 TrainRegionPage 画（SetRoiData → SetROIData，TrainRegionPage.xaml.cs:342-364）；
/// - 定位模型由 LocationModelPage / FeatureMatch 训练（AddMatchModelData，
///   FeaturepatMatchCompatible.cs:48-56 用托管 CreateModel 生成）；
/// - 检测模型由批量训练页从多张 OK 图统计（BatchTrainPage，AddInspModelData）。
/// 本方把「统计」这一步放进本工具（原厂在 SDK 里，格式未公开），口径写在类注释与测试里。
///
/// 参考图口径：每张训练图按训练 ROI 旋转对齐取样后逐像素取均值（多张时 N 张等权）。
/// 这样批量训练页选 N 张 OK 图时，参考块就是 N 张的均值，噪声按 1/√N 收敛 —— 这是「多张 OK 图训练」的
/// 直接含义；原厂 SDK 内部是否同样取均值无证据，这里按最保守口径实现并显式记录。
/// </summary>
internal static class InspectTrainer
{
	/// <summary>
	/// 建模型。<paramref name="maskPixels"/> 为训练图尺寸的掩膜（非 0 = 参与检测），可为 null。
	/// </summary>
	public static InspectModel Build(
		IList<InspectTrainImages.Frame> frames,
		InspectRect roi,
		byte[] maskPixels,
		int maskWidth,
		int maskHeight,
		byte[] matchModel,
		int matchPolarity,
		double fixPointX,
		double fixPointY)
	{
		if (frames == null || frames.Count == 0)
		{
			throw new InvalidOperationException("缺陷检测训练失败：训练图为空");
		}
		if (roi.Width < 1 || roi.Height < 1)
		{
			throw new InvalidOperationException($"缺陷检测训练失败：训练区域无效 {roi.Width}×{roi.Height}");
		}
		int width = frames[0].Width;
		int height = frames[0].Height;
		foreach (InspectTrainImages.Frame frame in frames)
		{
			if (frame.Width != width || frame.Height != height)
			{
				throw new InvalidOperationException(
					$"缺陷检测训练失败：训练图尺寸不一致（{width}×{height} 与 {frame.Width}×{frame.Height}）");
			}
		}

		int patchWidth = Math.Max(1, (int)Math.Round(roi.Width));
		int patchHeight = Math.Max(1, (int)Math.Round(roi.Height));
		if (patchWidth > width || patchHeight > height)
		{
			throw new InvalidOperationException(
				$"缺陷检测训练失败：训练区域 {patchWidth}×{patchHeight} 超出训练图 {width}×{height}");
		}

		double[] accumulator = new double[patchWidth * patchHeight];
		foreach (InspectTrainImages.Frame frame in frames)
		{
			byte[] patch = InspectImageOps.SampleRect(frame.Pixels, width, height, roi, out int pw, out int ph);
			if (pw != patchWidth || ph != patchHeight)
			{
				throw new InvalidOperationException("缺陷检测训练失败：训练区域取样尺寸不一致");
			}
			for (int index = 0; index < accumulator.Length; index++)
			{
				accumulator[index] += patch[index];
			}
		}
		byte[] reference = new byte[accumulator.Length];
		for (int index = 0; index < reference.Length; index++)
		{
			reference[index] = (byte)Math.Round(accumulator[index] / frames.Count, MidpointRounding.AwayFromZero);
		}

		byte[] mask = Array.Empty<byte>();
		if (maskPixels != null && maskPixels.Length != 0)
		{
			if (maskWidth <= 0 || maskHeight <= 0 || maskPixels.Length != maskWidth * maskHeight)
			{
				throw new InvalidOperationException(
					$"缺陷检测训练失败：训练掩膜尺寸无效（{maskWidth}×{maskHeight}，{maskPixels.Length} 字节）");
			}
			mask = InspectImageOps.SampleRectNearest(maskPixels, maskWidth, maskHeight, roi, patchWidth, patchHeight);
		}

		InspectModel model = new InspectModel
		{
			TrainingWidth = width,
			TrainingHeight = height,
			RoiCenterX = roi.CenterX,
			RoiCenterY = roi.CenterY,
			RoiWidth = roi.Width,
			RoiHeight = roi.Height,
			RoiAngleDeg = roi.AngleDeg,
			FixPointX = fixPointX,
			FixPointY = fixPointY,
			MatchPolarity = matchPolarity,
			RefWidth = patchWidth,
			RefHeight = patchHeight,
			RefPixels = reference,
			Mask = mask
		};
		if (matchModel != null && matchModel.Length != 0)
		{
			ReadMatchGeometry(matchModel, model);
			model.MatchModel = matchModel;
		}
		else
		{
			// 无定位模型：基准点就是训练 ROI 中心（等价于把训练坐标系与运行坐标系视为同一位置）。
			model.FixPointX = roi.CenterX;
			model.FixPointY = roi.CenterY;
		}
		model.Validate();
		return model;
	}

	/// <summary>从 HALCON 序列化 NCC 模型读模板框几何（尺寸 + 框中心相对基准点的偏移）。</summary>
	private static void ReadMatchGeometry(byte[] matchModel, InspectModel model)
	{
		HTuple modelId = null;
		HObject region = null;
		try
		{
			modelId = InspectImageOps.DeserializeNccModel(matchModel);
			HOperatorSet.GetNccModelRegion(out region, modelId);
			HOperatorSet.SmallestRectangle1(region, out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
			HOperatorSet.AreaCenter(region, out HTuple area, out HTuple centerRow, out HTuple centerColumn);
			HOperatorSet.GetNccModelOrigin(modelId, out HTuple originRow, out HTuple originColumn);
			try
			{
				model.MatchBoxWidth = column2[0].D - column1[0].D + 1.0;
				model.MatchBoxHeight = row2[0].D - row1[0].D + 1.0;
				// 建模期 origin = fixPoint - areaCenter（HalconNccMatchModel.Create:159-174 同口径），
				// 所以「框中心相对基准点」= areaCenter - fixPoint = -origin。
				model.MatchOffsetRow = -originRow[0].D;
				model.MatchOffsetColumn = -originColumn[0].D;
			}
			finally
			{
				row1.Dispose();
				column1.Dispose();
				row2.Dispose();
				column2.Dispose();
				area.Dispose();
				centerRow.Dispose();
				centerColumn.Dispose();
				originRow.Dispose();
				originColumn.Dispose();
			}
		}
		catch (HOperatorException ex)
		{
			throw new InvalidOperationException(
				$"缺陷检测训练失败：AddMatchModelData 不是可解析的 HALCON NCC 模型（{ex.Message}）", ex);
		}
		finally
		{
			modelId?.Dispose();
			region?.Dispose();
		}
	}
}
