using System;
using System.Collections.ObjectModel;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.Utility;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 特征模板训练数据（原厂 <c>VM.ModuleControl.FeaturepatMatchDialogData</c>）。
///
/// 建模主体是纯数据（图像 + ROI + 模型字节 + 边缘点），因此随
/// <see cref="FeaturepatMatchDialogDataBase"/> 一起下沉到 Core；
/// 原厂实现里通过反射调用 <c>PatCreateCSharp.PatCreateManagerCSharp.CreateDipolePatE</c>，
/// 本仓改为走 <see cref="FeatureMatchModelEngine"/>（宿主启动时注入 HALCON 实现）。
/// 原厂建模后还会调用 <c>FeatureMatchHelper.RefreshModelImageData</c> 刷新 98px 缩略图；
/// 该助手属于面板层的显示逻辑（WPF 位图重采样），训练窗预览直接取 <see cref="FeaturepatMatchDialogDataBase.CurImageData"/>，
/// 故此处不再回刷缩略图（差异已登记）。
/// </summary>
public class FeaturepatMatchDialogData : FeaturepatMatchDialogDataBase
{
	/// <summary>
	/// 模型版本升级入口（原厂由派生类型覆写，把旧版本模型重建成当前版本）。
	/// 基类空实现，覆写方负责实际迁移。
	/// </summary>
	public virtual void UpdateModuleModel(IUserData module, IParamsConfig param, string moduleTypeName)
	{
	}

	/// <summary>
	/// 是否与当前算法的模型版本一致（原厂读 <c>PatCreateCSharp</c> 的 <c>GetPatAlgorithmVersionE(0)</c>）。
	/// 本仓模型版本由自有引擎产出、不暴露算法版本号，按「不一致」返回，
	/// 使 <c>UpdateModuleModel</c> 走重新建模分支（模型字节仍在 UserData 中，重建失败会保留原值）。
	/// </summary>
	public virtual bool IsSameVersion()
	{
		return false;
	}

	/// <summary>
	/// 训练模板：校验训练图与 ROI 后调用注入的建模引擎（默认 <see cref="FeatureMatchPatternMode.PatE"/>）。
	/// 与原厂一致：非 0 返回码按错误码表抛出，不静默产出空模型。
	/// </summary>
	public void CreateModel()
	{
		if (CurImageData == null)
		{
			throw new Exception(AppLocalizationService.GetLang("Lang_NoImageErr"));
		}
		if (ItemsData == null || ItemsData.Count == 0)
		{
			throw new Exception(AppLocalizationService.GetLang("Lang_NoROIRegion"));
		}
		int result = FeatureMatchModelEngine.Current.CreatePattern(
			this, FeatureMatchPatternMode.PatE, new FeatureMatchTrainOptions());
		if (result != 0)
		{
			throw new Exception(
				$"{AppLocalizationService.GetLang("errCode:")}{result:X}{Environment.NewLine}" +
				$"{AppLocalizationService.GetLang("errInfo:")}{ErrorCodeInfo.GetErrorInfo(result)}");
		}
	}

	/// <summary>
	/// 复制模型（原厂 <c>CopyModel(bool)</c>）：训练页开场复制一份再编辑，避免直接改动模块里的模型。
	/// <paramref name="excludeBigData"/> 为 true 时只复制参数与 ROI，不带图像 / 模型字节。
	/// </summary>
	public FeaturepatMatchDialogData CopyModel(bool excludeBigData = false)
	{
		FeaturepatMatchDialogData copy = new FeaturepatMatchDialogData();
		if (CurImageData != null)
		{
			copy.CurImageData = new ImageData
			{
				Height = CurImageData.Height,
				Width = CurImageData.Width,
				PixelFormat = CurImageData.PixelFormat
			};
			if (!excludeBigData)
			{
				DeepCopyModelBigData(copy);
			}
		}
		copy.PatVersion = PatVersion;
		copy.version = version;
		copy.ItemsData = new ObservableCollection<IROI>();
		foreach (IROI item in ItemsData)
		{
			copy.ItemsData.Add(MemoryHelper.DeepCopyObject(item) as IROI);
		}
		copy.FixPointX = FixPointX;
		copy.FixPointY = FixPointY;
		return copy;
	}

	/// <summary>模型大对象深拷贝（原厂 FeatureMatchHelper.DeepCopyModelBigData 的数据部分）。</summary>
	private static void DeepCopyModelBigData(FeaturepatMatchDialogDataBase source, FeaturepatMatchDialogDataBase target)
	{
		if (source == null || target == null || source.CurImageDataA == null)
		{
			return;
		}
		int length = source.CurImageDataA.Height * source.CurImageDataA.Width;
		target.CurImageDataA.ImageBuffer = new byte[length];
		Buffer.BlockCopy(source.CurImageDataA.ImageBuffer, 0, target.CurImageDataA.ImageBuffer, 0, length);
		if (source.ModelImageData != null)
		{
			target.ModelImageData = new ImageData();
			int modelLength = source.ModelImageData.Height * source.ModelImageData.Width * 3;
			target.ModelImageData.ImageBuffer = new byte[modelLength];
			Buffer.BlockCopy(source.ModelImageData.ImageBuffer, 0, target.ModelImageData.ImageBuffer, 0, modelLength);
			target.ModelImageData.Height = source.ModelImageData.Height;
			target.ModelImageData.Width = source.ModelImageData.Width;
			target.ModelImageData.PixelFormat = source.ModelImageData.PixelFormat;
		}
		if (source.otherMask != null)
		{
			target.otherMask = new byte[length];
			Buffer.BlockCopy(source.otherMask, 0, target.otherMask, 0, length);
		}
		if (source.ModelData != null)
		{
			target.ModelData = new byte[source.ModelData.Length];
			Buffer.BlockCopy(source.ModelData, 0, target.ModelData, 0, source.ModelData.Length);
		}
		target.PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
		foreach (MVBPATMATCH_EDGEPOINT_OUT point in source.PointsData)
		{
			target.PointsData.Add(point);
		}
	}
}
