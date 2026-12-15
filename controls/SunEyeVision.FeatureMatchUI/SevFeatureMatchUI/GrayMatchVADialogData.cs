using System;
using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（VA）的模板数据（原厂 <c>GrayMatchVADialogData : HPFeaturepatMatchDialogData</c>）。
///
/// 证据：ToolPackages/Location-GrayMatchModuVAControl/IMVSGrayMatchModuVAControl.decompiled.cs
/// - 字段初值 :80-88（pyramidNumLevelFlag=1、pyramidNumLevel=5、modelAngleStep=2、
///   modelAngleStart=-45、modelAngleEnd=45）；
/// - 四个 UI 属性 setter 在值变化且非匹配中时触发重新训练 :90-173；
/// - Init 把 FeatureMatchName 写成 "IMVSGrayMatchModu"（原厂即如此，不是 VA 名字）:175-178；
/// - CreatePatE → <c>CreateGrayPatEVA</c> :194-197。
/// </summary>
public class GrayMatchVADialogData : HPFeaturepatMatchDialogData
{
	public int pyramidNumLevelFlag = 1;

	public int pyramidNumLevel = 5;

	public int modelAngleStep = 2;

	/// <summary>
	/// 角度步长是否自动：1 自动（create_ncc_model 传 HALCON "auto"）/ 0 手动（用 ModelAngleStep）。
	/// 本方新增：HALCON angleStep 原生支持 auto，按模板尺寸自动选最优角度分辨率。
	/// </summary>
	public int angleStepFlag;

	public int modelAngleStart = -45;

	public int modelAngleEnd = 45;

	/// <summary>金字塔层数是否自动：1 自动 / 0 手动（原厂 <c>PyramidNumLevelFlag</c>）。</summary>
	public int PyramidNumLevelFlag
	{
		get
		{
			return pyramidNumLevelFlag;
		}
		set
		{
			if (pyramidNumLevelFlag != value && !IsMatching)
			{
				pyramidNumLevelFlag = value;
				NotifyPropertyChanged("PyramidNumLevelFlag");
				OnMatchCommand();
			}
		}
	}

	/// <summary>手动金字塔层数（0 手动模式下生效）。</summary>
	public int PyramidNumLevel
	{
		get
		{
			return pyramidNumLevel;
		}
		set
		{
			if (pyramidNumLevel != value && !IsMatching)
			{
				pyramidNumLevel = value;
				NotifyPropertyChanged("PyramidNumLevel");
				OnMatchCommand();
			}
		}
	}

	/// <summary>建模角度步长（度）。</summary>
	public int ModelAngleStep
	{
		get
		{
			return modelAngleStep;
		}
		set
		{
			if (modelAngleStep != value && !IsMatching)
			{
				modelAngleStep = value;
				NotifyPropertyChanged("ModelAngleStep");
				OnMatchCommand();
			}
		}
	}

	/// <summary>角度步长自动/手动：1 自动 / 0 手动（自动时 ModelAngleStep 不可编辑）。</summary>
	public int AngleStepFlag
	{
		get
		{
			return angleStepFlag;
		}
		set
		{
			if (angleStepFlag != value && !IsMatching)
			{
				angleStepFlag = value;
				NotifyPropertyChanged("AngleStepFlag");
				OnMatchCommand();
			}
		}
	}

	/// <summary>建模起始角度（度）。</summary>
	public int ModelAngleStart
	{
		get
		{
			return modelAngleStart;
		}
		set
		{
			if (modelAngleStart != value && !IsMatching)
			{
				modelAngleStart = value;
				NotifyPropertyChanged("ModelAngleStart");
				OnMatchCommand();
			}
		}
	}

	/// <summary>建模终止角度（度）。</summary>
	public int ModelAngleEnd
	{
		get
		{
			return modelAngleEnd;
		}
		set
		{
			if (modelAngleEnd != value && !IsMatching)
			{
				modelAngleEnd = value;
				NotifyPropertyChanged("ModelAngleEnd");
				OnMatchCommand();
			}
		}
	}

	protected override void Init()
	{
		// 原厂此处写的是基类模块名（IMVSGrayMatchModu），不是 VA 名字；照抄以免训练链按名分派错。
		FeatureMatchName = "IMVSGrayMatchModu";
	}

	protected override HPFeaturepatMatchDialogData GetTempData()
	{
		return new GrayMatchVADialogData();
	}

	protected override void CopyParam(HPFeaturepatMatchDialogData data, HPFeaturepatMatchDialogData curData)
	{
		GrayMatchVADialogData target = data as GrayMatchVADialogData;
		GrayMatchVADialogData source = curData as GrayMatchVADialogData;
		if (target == null || source == null)
		{
			throw new InvalidOperationException("灰度匹配模板数据的 CopyParam 需要 GrayMatchVADialogData 两侧");
		}
		target.PyramidNumLevelFlag = source.PyramidNumLevelFlag;
		target.PyramidNumLevel = source.PyramidNumLevel;
		target.AngleStepFlag = source.AngleStepFlag;
		target.ModelAngleStep = source.ModelAngleStep;
		target.ModelAngleStart = source.ModelAngleStart;
		target.ModelAngleEnd = source.ModelAngleEnd;
	}

	/// <summary>原厂训练入口：<c>dynamicObject.CreateGrayPatEVA(this)</c>。</summary>
	protected override int CreatePatE(dynamic dynamicObject)
	{
		return dynamicObject.CreateGrayPatEVA(this);
	}
}
