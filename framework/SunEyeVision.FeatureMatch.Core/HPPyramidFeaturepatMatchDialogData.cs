using SunEyeVision.ModuleControl;

namespace SunEyeVision.XmlParser.ParamTab;

public class HPPyramidFeaturepatMatchDialogData : HPFeaturepatMatchDialogData
{
	public int _IncludeImageFlag = 0;

	public int _pyramidScaleFlag = 0; // 0=手动指定层数(默认,层数1可预知), 1=auto(层数由HALCON算,不可预知)

	public int _pyramidScaleLevel = 1;

	public int _pyramidScaleRLevel = 1;

	public float _edgeThresholdFlag = 1f; // 1=auto(Halcon默认), 0=手动指定对比度

	public int _edgeThreshold = 15;

	// Halcon create_shape_model 必要建模参数（角度范围/极向），随模板保存
	public double _modelAngleStartDeg = -180;
	public double _modelAngleEndDeg = 180;
	public int _matchingPolarity = 1; // 0=ignore_global_polarity, 1=use_polarity

	private int _highThreshold;

	private int _lowThreshold;

	public int IncludeImageFlag
	{
		get
		{
			return _IncludeImageFlag;
		}
		set
		{
			SetProperty<int>(ref _pyramidScaleFlag, value, "IncludeImageFlag");
		}
	}

	public int PyramidScaleFlag
	{
		get
		{
			return _pyramidScaleFlag;
		}
		set
		{
			SetProperty<int>(ref _pyramidScaleFlag, value, "PyramidScaleFlag");
		}
	}

	public int PyramidScaleLevel
	{
		get
		{
			return _pyramidScaleLevel;
		}
		set
		{
			if (_pyramidScaleLevel != value)
			{
				_pyramidScaleLevel = value;
				NotifyPropertyChanged("PyramidScaleLevel");
				if (_pyramidScaleFlag == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public int PyramidScaleRLevel
	{
		get
		{
			return _pyramidScaleRLevel;
		}
		set
		{
			if (_pyramidScaleRLevel != value)
			{
				_pyramidScaleRLevel = value;
				NotifyPropertyChanged("PyramidScaleRLevel");
				if (_pyramidScaleFlag == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public float EdgeThresholdFlag
	{
		get
		{
			return _edgeThresholdFlag;
		}
		set
		{
			SetProperty<float>(ref _edgeThresholdFlag, value, "EdgeThresholdFlag");
		}
	}

	public int EdgeThreshold
	{
		get
		{
			return _edgeThreshold;
		}
		set
		{
			if (_edgeThreshold != value)
			{
				_edgeThreshold = value;
				NotifyPropertyChanged("EdgeThreshold");
				if (_edgeThresholdFlag == 0f && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	/// <summary>建模角度起点（度）→ HALCON create_shape_model angleStart。</summary>
	public double ModelAngleStartDeg
	{
		get { return _modelAngleStartDeg; }
		set { SetProperty<double>(ref _modelAngleStartDeg, value, "ModelAngleStartDeg"); }
	}

	/// <summary>建模角度终点（度）→ extent = (终点-起点)×π/180（跨度）。</summary>
	public double ModelAngleEndDeg
	{
		get { return _modelAngleEndDeg; }
		set { SetProperty<double>(ref _modelAngleEndDeg, value, "ModelAngleEndDeg"); }
	}

	/// <summary>匹配极性：0=ignore_global_polarity / 1=use_polarity（建模期 metric）。</summary>
	public int MatchingPolarity
	{
		get { return _matchingPolarity; }
		set { SetProperty<int>(ref _matchingPolarity, value, "MatchingPolarity"); }
	}

	/// <summary>
	/// 金字塔模式的高阈值：有意隐藏基类同名属性（基类按 1..255 截断，金字塔模式不做截断，
	/// 由金字塔建模参数自行校验），故用 new 显式声明隐藏，不是遗漏。
	/// </summary>
	public new int HighThreshold
	{
		get
		{
			return _highThreshold;
		}
		set
		{
			SetProperty<int>(ref _highThreshold, value, "HighThreshold");
		}
	}

	public int LowThreshold
	{
		get
		{
			return _lowThreshold;
		}
		set
		{
			SetProperty<int>(ref _lowThreshold, value, "LowThreshold");
		}
	}

	protected override void Init()
	{
		FeatureMatchName = "IMVSContourMatchModu";
	}

	protected override void CopyParam(HPFeaturepatMatchDialogData data, HPFeaturepatMatchDialogData curData)
	{
		if (data is HPPyramidFeaturepatMatchDialogData hPPyramidFeaturepatMatchDialogData && curData is HPPyramidFeaturepatMatchDialogData hPPyramidFeaturepatMatchDialogData2)
		{
			hPPyramidFeaturepatMatchDialogData.IncludeImageFlag = hPPyramidFeaturepatMatchDialogData2.IncludeImageFlag;
			hPPyramidFeaturepatMatchDialogData.PyramidScaleFlag = hPPyramidFeaturepatMatchDialogData2.PyramidScaleFlag;
			hPPyramidFeaturepatMatchDialogData.PyramidScaleLevel = hPPyramidFeaturepatMatchDialogData2.PyramidScaleLevel;
			hPPyramidFeaturepatMatchDialogData.PyramidScaleRLevel = hPPyramidFeaturepatMatchDialogData2.PyramidScaleRLevel;
			hPPyramidFeaturepatMatchDialogData.EdgeThresholdFlag = hPPyramidFeaturepatMatchDialogData2.EdgeThresholdFlag;
			hPPyramidFeaturepatMatchDialogData.EdgeThreshold = hPPyramidFeaturepatMatchDialogData2.EdgeThreshold;
			hPPyramidFeaturepatMatchDialogData.ModelAngleStartDeg = hPPyramidFeaturepatMatchDialogData2.ModelAngleStartDeg;
			hPPyramidFeaturepatMatchDialogData.ModelAngleEndDeg = hPPyramidFeaturepatMatchDialogData2.ModelAngleEndDeg;
			hPPyramidFeaturepatMatchDialogData.MatchingPolarity = hPPyramidFeaturepatMatchDialogData2.MatchingPolarity;
			((HPFeaturepatMatchDialogData)hPPyramidFeaturepatMatchDialogData).ChainFlag = ((HPFeaturepatMatchDialogData)hPPyramidFeaturepatMatchDialogData2).ChainFlag;
			((HPFeaturepatMatchDialogData)hPPyramidFeaturepatMatchDialogData).MinChainLen = ((HPFeaturepatMatchDialogData)hPPyramidFeaturepatMatchDialogData2).MinChainLen;
			hPPyramidFeaturepatMatchDialogData.HighThreshold = hPPyramidFeaturepatMatchDialogData2.HighThreshold;
			hPPyramidFeaturepatMatchDialogData.LowThreshold = hPPyramidFeaturepatMatchDialogData2.LowThreshold;
		}
	}

	protected override HPFeaturepatMatchDialogData GetTempData()
	{
		return (HPFeaturepatMatchDialogData)(object)new HPPyramidFeaturepatMatchDialogData();
	}

	protected override int CreatePatE(dynamic dynamicObject)
	{
		return dynamicObject.CreateDipolePyramid(this);
	}
}
