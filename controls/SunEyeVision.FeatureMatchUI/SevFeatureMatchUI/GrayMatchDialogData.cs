using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（非 VA）的模板数据（原厂 <c>GrayMatchDialogData : HPFeaturepatMatchDialogData</c>）。
///
/// 证据：artifacts/decompile/Location-GrayMatchControl/Apps.XmlParser.ParamTab/GrayMatchDialogData.cs
/// - 字段初值 numLevel=5（:9）；只有 NumLevel 一项建模设置，没有 VA 的金字塔自动标志与建模角度三项；
/// - Init 把 FeatureMatchName 写成 "IMVSGrayMatchModu"（:27-30，与 VA 版同值，原厂即如此）；
/// - CreatePatE → <c>CreateGrayPatE</c>（:42-45）；
/// - DeepCopyModelData 复制 NumLevel（:67-76）。
/// </summary>
public class GrayMatchDialogData : HPFeaturepatMatchDialogData
{
	public int numLevel = 5;

	/// <summary>金字塔层数（原厂 NumLevel，默认 5，范围 1–8）。</summary>
	public int NumLevel
	{
		get
		{
			return numLevel;
		}
		set
		{
			if (numLevel != value)
			{
				numLevel = value;
				NotifyPropertyChanged("NumLevel");
			}
		}
	}

	protected override void Init()
	{
		FeatureMatchName = "IMVSGrayMatchModu";
	}

	/// <summary>
	/// 原厂此处是 <c>data.NumLevel = data.NumLevel</c> 的空操作（反编译 :32-35），
	/// 复制方向写反；本方按 CopyParam 的本意（目标 ← 当前数据）实现，否则编辑模板后层数会丢失。
	/// </summary>
	protected override void CopyParam(HPFeaturepatMatchDialogData data, HPFeaturepatMatchDialogData curData)
	{
		GrayMatchDialogData target = data as GrayMatchDialogData;
		GrayMatchDialogData source = curData as GrayMatchDialogData;
		if (target == null || source == null)
		{
			throw new System.InvalidOperationException("灰度匹配模板数据的 CopyParam 需要 GrayMatchDialogData 两侧");
		}
		target.NumLevel = source.NumLevel;
	}

	protected override HPFeaturepatMatchDialogData GetTempData()
	{
		return new GrayMatchDialogData();
	}

	/// <summary>原厂训练入口：<c>dynamicObject.CreateGrayPatE(this)</c>。</summary>
	protected override int CreatePatE(dynamic dynamicObject)
	{
		return dynamicObject.CreateGrayPatE(this);
	}

	public override FeaturepatMatchDialogDataBase DeepCopyModelData(bool excludeBigData = false, bool isSaveImage = false)
	{
		FeaturepatMatchDialogDataBase copy = base.DeepCopyModelData(excludeBigData, isSaveImage);
		if (copy is GrayMatchDialogData gray)
		{
			gray.NumLevel = NumLevel;
		}
		return copy;
	}
}
