using System;
using System.Collections.ObjectModel;
using SunEyeVision.Data;
using SunEyeVision.PcUi.ImageView;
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

	/// <summary>模型大对象深拷贝（原厂同名方法：图像缓冲、模型图、掩膜、模型数据、边缘点）。</summary>
	public static void DeepCopyModelBigData(FeaturepatMatchDialogDataBase curModelData, FeaturepatMatchDialogDataBase tempData)
	{
		if (curModelData == null || tempData == null)
		{
			return;
		}
		int length = curModelData.CurImageDataA.Height * curModelData.CurImageDataA.Width;
		tempData.CurImageDataA.ImageBuffer = new byte[length];
		Buffer.BlockCopy(curModelData.CurImageDataA.ImageBuffer, 0, tempData.CurImageDataA.ImageBuffer, 0, length);
		if (curModelData.ModelImageData != null)
		{
			tempData.ModelImageData = new ImageData();
			int num = curModelData.ModelImageData.Height * curModelData.ModelImageData.Width * 3;
			tempData.ModelImageData.ImageBuffer = new byte[num];
			Buffer.BlockCopy(curModelData.ModelImageData.ImageBuffer, 0, tempData.ModelImageData.ImageBuffer, 0, num);
			tempData.ModelImageData.Height = curModelData.ModelImageData.Height;
			tempData.ModelImageData.Width = curModelData.ModelImageData.Width;
			tempData.ModelImageData.PixelFormat = curModelData.ModelImageData.PixelFormat;
		}
		if (curModelData.otherMask != null)
		{
			tempData.otherMask = new byte[length];
			Buffer.BlockCopy(curModelData.otherMask, 0, tempData.otherMask, 0, length);
		}
		if (curModelData.ModelData != null)
		{
			tempData.ModelData = new byte[curModelData.ModelData.Length];
			Buffer.BlockCopy(curModelData.ModelData, 0, tempData.ModelData, 0, curModelData.ModelData.Length);
		}
		tempData.PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
		foreach (MVBPATMATCH_EDGEPOINT_OUT point in curModelData.PointsData)
		{
			tempData.PointsData.Add(point);
		}
	}

	/// <summary>
	/// 模型版本适配。原厂在版本为空（旧版模型）时按 HikImageView 设计宽度做一次坐标缩放；
	/// 本项目不考虑旧文件兼容（方案持久化走自有格式），此处只更新版本号并通知界面刷新。
	/// </summary>
	public static void AdaptVersion(FeaturepatMatchDialogDataBase featurepatMatchDialogData)
	{
		if (featurepatMatchDialogData == null)
		{
			return;
		}
		featurepatMatchDialogData.NotifyPropertyChanged("ItemsData");
		featurepatMatchDialogData.NotifyPropertyChanged("FixPointX");
		featurepatMatchDialogData.NotifyPropertyChanged("FixPointY");
		featurepatMatchDialogData.version = FeaturepatMatchDialogDataBase.curVersion;
	}
}
