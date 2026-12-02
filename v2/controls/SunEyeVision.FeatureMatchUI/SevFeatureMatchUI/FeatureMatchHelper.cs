using System;
using SunEyeVision.Data;
using SunEyeVision.Log;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 模型辅助操作（原厂 VM.ModuleControl.FeatureMatchHelper 中本面板用到的方法）。
///
/// 原厂 <c>RefreshModelImageData</c> 会在模型图上叠加 ROI 蒙版与边缘点（绿点），
/// 依赖尚未迁移的 ROI 参数层（HikCover/HikCruciform/HikPolygon 系列）与建模引擎；
/// 本实现先只保证「模型缩略图有图」，叠加层随 ROI 层迁移补齐（任务 #66 第 4 步）。
/// </summary>
internal static class FeatureMatchHelper
{
	/// <summary>取模型轮廓点；原厂即转发到模型数据自身的虚方法（子类可覆盖）。</summary>
	public static int GetOutLinePoints(FeaturepatMatchDialogDataBase featurepatMatchData)
	{
		return featurepatMatchData.GetOutLinePoints();
	}

	/// <summary>按当前模型数据生成缩略图（暂无 ROI 蒙版与边缘点叠加）。</summary>
	public static void RefreshModelImageData(FeaturepatMatchDialogDataBase model, bool isMarkFind = false)
	{
		if (model == null || model.CurImageDataA == null)
		{
			return;
		}
		ImageData source = model.CurImageDataA;
		model.ModelImageData = new ImageData
		{
			ImageBuffer = source.ImageBuffer == null ? null : (byte[])source.ImageBuffer.Clone(),
			Width = source.Width,
			Height = source.Height,
			Size = source.Size,
			DetailedPixelFormat = source.DetailedPixelFormat
		};
		LogHelper.Info("模型缩略图叠加层（ROI 蒙版/边缘点）待 ROI 层迁移后补齐，当前仅显示原图");
	}
}
