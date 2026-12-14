using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Xml;
using SunEyeVision.PcUi.ImageView;
using Mvvm.Commands;
using SunEyeVision.ModuleControl;
using SunEyeVision.ModuleControl.Controls.FeatureMatch;
using SunEyeVision.Utility;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.XmlParser.ParamTab;

public class HPFeaturepatMatchDialogData : FeaturepatMatchDialogDataBase
{
	public int _PyramidScaleMode = 1;

	public float _RoughPyramidScale = 3f;

	public float _FinePyramidScale = 3f;

	public int _ThresholdMode = 1;

	public int _HighThreshold = 20;

	public int _chainFlag = 1;

	public int _minChainLen = 4;

	public byte[] otherMask2;

	public bool _IsUsePen = false;

	public byte[] maskForwardPaint;

	private byte[] MaskForwardPaintTemp;

	private List<IList> _ROILists;

	private Type _DrawROIType;

	private bool _IsStateForDrawROI;

	private IList _SelectedROIList;

	private ICommand _AddROICommand;

	private bool _MatchPointLock = false;

	protected bool IsMatching { get; set; }

	public int PyramidscaleModeSel
	{
		get
		{
			return (_PyramidScaleMode != 1) ? 1 : 0;
		}
		set
		{
			int num = ((value != 1) ? 1 : 0);
			if (_PyramidScaleMode != num)
			{
				_PyramidScaleMode = num;
				NotifyPropertyChanged("PyramidscaleMode");
				NotifyPropertyChanged("PyramidscaleEnable");
			}
		}
	}

	public bool PyramidscaleEnable
	{
		get
		{
			if (_PyramidScaleMode == 1)
			{
				return false;
			}
			return true;
		}
	}

	public virtual float RoughPyramidscale
	{
		get
		{
			return (float)Math.Round(_RoughPyramidScale, 1);
		}
		set
		{
			float num = (float)Math.Round(value, 1);
			if ((float)Math.Round(_RoughPyramidScale, 1) != num && num >= 1f && num <= 20f)
			{
				_RoughPyramidScale = num;
				float num2 = (float)Math.Floor(_RoughPyramidScale);
				if (num2 < _FinePyramidScale)
				{
					_FinePyramidScale = num2;
				}
				NotifyPropertyChanged("FinePyramidscale");
				NotifyPropertyChanged("RoughPyramidscale");
				if (_PyramidScaleMode == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public float FinePyramidscale
	{
		get
		{
			return (float)Math.Round(_FinePyramidScale, 1);
		}
		set
		{
			float num = (float)Math.Round(value, 1);
			if ((float)Math.Round(_FinePyramidScale, 1) != num && num >= 1f)
			{
				_FinePyramidScale = num;
				NotifyPropertyChanged("FinePyramidscale");
				if (_PyramidScaleMode == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public int ThresholdModeSel
	{
		get
		{
			return (_ThresholdMode != 1) ? 1 : 0;
		}
		set
		{
			int num = ((value != 1) ? 1 : 0);
			if (_ThresholdMode != num)
			{
				_ThresholdMode = num;
				NotifyPropertyChanged("ThresholdMode");
				NotifyPropertyChanged("ThresholdEnable");
				NotifyPropertyChanged("HighThreshold");
				NotifyPropertyChanged("LowThreshold");
			}
		}
	}

	public bool ThresholdEnable
	{
		get
		{
			if (_ThresholdMode == 1)
			{
				return false;
			}
			return true;
		}
	}

	public int HighThreshold
	{
		get
		{
			return _HighThreshold;
		}
		set
		{
			if (_HighThreshold != value && value >= 1 && value <= 255)
			{
				_HighThreshold = value;
				NotifyPropertyChanged("HighThreshold");
				if (_ThresholdMode == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public int ChainFlag
	{
		get
		{
			return _chainFlag;
		}
		set
		{
			SetProperty<int>(ref _chainFlag, value, "ChainFlag");
		}
	}

	public int MinChainLen
	{
		get
		{
			return _minChainLen;
		}
		set
		{
			if (_minChainLen != value)
			{
				_minChainLen = value;
				NotifyPropertyChanged("MinChainLen");
				if (_chainFlag == 0 && !IsMatching)
				{
					OnMatchCommand();
				}
			}
		}
	}

	public bool IsUsePen
	{
		get
		{
			return _IsUsePen;
		}
		set
		{
			if (_IsUsePen != value)
			{
				_IsUsePen = value;
				NotifyPropertyChanged("IsUsePen");
			}
		}
	}

	public object ROILists
	{
		get
		{
			if (_ROILists == null && base._ItemsData != null)
			{
				RebuildROILists();
			}
			return _ROILists;
		}
	}

	public Type DrawROIType
	{
		get
		{
			return _DrawROIType;
		}
		set
		{
			if (_DrawROIType != value)
			{
				_DrawROIType = value;
				NotifyPropertyChanged("DrawROIType");
			}
		}
	}

	public bool IsStateForDrawROI
	{
		get
		{
			return _IsStateForDrawROI;
		}
		set
		{
			if (_IsStateForDrawROI != value)
			{
				_IsStateForDrawROI = value;
				NotifyPropertyChanged("IsStateForDrawROI");
			}
		}
	}

	public IList SelectedROIList
	{
		get
		{
			return _SelectedROIList;
		}
		set
		{
			if (_SelectedROIList != value)
			{
				_SelectedROIList = value;
				NotifyPropertyChanged("SelectedROIList");
			}
		}
	}

	public ICommand AddROICommand => _AddROICommand ?? (_AddROICommand = (ICommand)new DelegateCommand<object>((Action<object>)AddROICommandExecute));

	public bool MatchPointLock
	{
		get
		{
			return _MatchPointLock;
		}
		set
		{
			if (_MatchPointLock != value)
			{
				_MatchPointLock = value;
				NotifyPropertyChanged("MatchPointLock");
			}
		}
	}

	public event Action MatchCommand;

	public HPFeaturepatMatchDialogData()
	{
		Init();
		base.version = FeaturepatMatchDialogDataBase.curVersion;
	}

	protected virtual void OnMatchCommand()
	{
		IsMatching = true;
		MatchCommand?.Invoke();
		IsMatching = false;
	}

	protected virtual void Init()
	{
		base.FeatureMatchName = "IMVSHPFeatureMatchModu";
	}

	public override FeaturepatMatchDialogDataBase DeepCopyModelData(bool excludeBigData = false, bool isSaveImage = false)
	{
		HPFeaturepatMatchDialogData tempData = GetTempData();
		if (CurImageDataA != null)
		{
			((FeaturepatMatchDialogDataBase)tempData).CurImageDataA = new ImageData();
			((FeaturepatMatchDialogDataBase)tempData).CurImageDataA.Height = CurImageDataA.Height;
			((FeaturepatMatchDialogDataBase)tempData).CurImageDataA.Width = CurImageDataA.Width;
			((FeaturepatMatchDialogDataBase)tempData).CurImageDataA.PixelFormat = CurImageDataA.PixelFormat;
			if (!excludeBigData)
			{
				DeepCopyModelBigData(tempData);
				if (otherMask2 != null)
				{
					int num = CurImageDataA.Height * CurImageDataA.Width;
					tempData.otherMask2 = new byte[num];
					Buffer.BlockCopy(otherMask2, 0, tempData.otherMask2, 0, num);
				}
			}
		}
		((FeaturepatMatchDialogDataBase)tempData).PatVersion = base.PatVersion;
		((FeaturepatMatchDialogDataBase)tempData).version = base.version;
		tempData.IsUsePen = IsUsePen;
		((FeaturepatMatchDialogDataBase)tempData).ItemsData = new ObservableCollection<IROI>();
		foreach (IROI itemsDatum in ItemsData)
		{
			IROI item = MemoryHelper.DeepCopyObject(itemsDatum) as IROI;
			((FeaturepatMatchDialogDataBase)tempData).ItemsData.Add(item);
		}
		tempData.HighThreshold = HighThreshold;
		((FeaturepatMatchDialogDataBase)tempData).FixPointX = FixPointX;
		((FeaturepatMatchDialogDataBase)tempData).FixPointY = FixPointY;
		tempData.RoughPyramidscale = RoughPyramidscale;
		tempData.PyramidscaleModeSel = PyramidscaleModeSel;
		tempData.ThresholdModeSel = ThresholdModeSel;
		tempData.MinChainLen = MinChainLen;
		tempData.ChainFlag = ChainFlag;
		CopyParam(tempData, this);
		if (isSaveImage)
		{
			((FeaturepatMatchDialogDataBase)tempData).CurImageDataA = null;
		}
		return (FeaturepatMatchDialogDataBase)(object)tempData;
	}

	protected virtual void CopyParam(HPFeaturepatMatchDialogData data, HPFeaturepatMatchDialogData curData)
	{
		data.FinePyramidscale = curData.FinePyramidscale;
	}

	protected virtual HPFeaturepatMatchDialogData GetTempData()
	{
		return new HPFeaturepatMatchDialogData();
	}

	public override int GetOutLinePoints()
	{
		int result = -1;
		try
		{
			if (CurImageDataA == null)
			{
				throw new Exception(AppLocalizationService.GetLang("Lang_NoImageErr"));
			}
			if (ItemsData == null || ItemsData.Count == 0)
			{
				throw new Exception(AppLocalizationService.GetLang("Lang_NoROIRegion"));
			}
			Type type = Assembly?.GetType("PatCreateCSharp.PatCreateManagerCSharp");
			PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			dynamic value = property.GetValue(null, null);
			result = CreatePatE(value);
			// 原厂此处调用 FeatureMatchHelper.RefreshModelImageData 刷新面板缩略图；
			// 该助手属于面板层（WPF 位图重采样），数据层不再回刷，训练页按需自行刷新。
		}
		catch (Exception ex)
		{
			// 记录完整堆栈而非仅 Message：Halcon 异常常被包装成「Error in the application」，
			// 只有 InnerException / 堆栈 / [HalconOp] 算子日志才能定位到具体算子与参数。
			LogHelper.objLog.Error($"Creat Model Err:{ex.Message} 完整异常={ex}");
		}
		return result;
	}

	protected virtual int CreatePatE(dynamic dynamicObject)
	{
		return dynamicObject.CreateDipolePatE(this);
	}

	protected override void BeforSaveBaseNode()
	{
		base.BeforSaveBaseNode();
		if (otherMask2 != null)
		{
			maskForwardPaint = NormalToCompressMask(otherMask2, 1);
			MaskForwardPaintTemp = otherMask2;
			otherMask2 = null;
		}
		else
		{
			maskForwardPaint = null;
		}
	}

	protected override void AfterSaveBaseNode()
	{
		base.AfterSaveBaseNode();
		otherMask2 = MaskForwardPaintTemp;
		MaskForwardPaintTemp = null;
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (maskForwardPaint != null)
		{
			otherMask2 = CompressToNormalMask(maskForwardPaint, 1);
		}
		return (BaseNode)(object)this;
	}

	private void RebuildROILists()
	{
		_ROILists = new List<IList>();
		_ROILists.Add(base._ItemsData);
		_ROILists.Add(SpecialRoiList);
	}

	protected override void DoItemsDataChanged()
	{
		RebuildROILists();
		NotifyPropertyChanged("ROILists");
	}

	protected virtual void AddROICommandExecute(object roi)
	{
		IsStateForDrawROI = false;
		if (roi is ICrossROI crossROI)
		{
			List<IROI> list = SpecialRoiList.Where((IROI p) => p is ICrossROI).ToList();
			foreach (IROI item in list)
			{
				if (item != roi)
				{
					SpecialRoiList.Remove(item);
				}
			}
			IsSetCrossByManual = true;
			FixPointX = crossROI.CenterPoint.X;
			FixPointY = crossROI.CenterPoint.Y;
		}
		else
		{
			AddRoiDelegate(roi as IROI);
		}
	}

	protected virtual void RoiParamChange(IROI obj)
	{
		AutoSetFixPoint();
	}

	public void AutoSetFixPoint()
	{
		if (_MatchPointLock)
		{
			return;
		}
		if (ItemsData.Count > 0)
		{
			if (IsSetCrossByManual && _MatchPointLock)
			{
				return;
			}
			PointCollection pointCollection = new PointCollection();
			foreach (IROI itemsDatum in ItemsData)
			{
				Point value = default;
				if (itemsDatum is SevCoverRoiParameter)
				{
					SevCoverRoiParameter hikCoverRoiParameter = itemsDatum as SevCoverRoiParameter;
					value.X = hikCoverRoiParameter.OriginPoint.X + hikCoverRoiParameter.Width / 2.0;
					value.Y = hikCoverRoiParameter.OriginPoint.Y + hikCoverRoiParameter.Height / 2.0;
				}
				if (itemsDatum is SevPolygonRoiParameter)
				{
					IPolygonROI polygonROI = itemsDatum as IPolygonROI;
					double num = polygonROI.PolygonPoints.Min((Point r) => r.X);
					double num2 = polygonROI.PolygonPoints.Min((Point r) => r.Y);
					double num3 = polygonROI.PolygonPoints.Max((Point r) => r.X);
					double num4 = polygonROI.PolygonPoints.Max((Point r) => r.Y);
					value.X = (num + num3) / 2.0;
					value.Y = (num2 + num4) / 2.0;
				}
				if (itemsDatum is SevCoverCircleRoiParameter)
				{
					SevCoverCircleRoiParameter hikCoverCircleRoiParameter = itemsDatum as SevCoverCircleRoiParameter;
					value.X = hikCoverCircleRoiParameter.CenterPoint.X;
					value.Y = hikCoverCircleRoiParameter.CenterPoint.Y;
				}
				FeatureMathSectorROIModel val;
				if ((val = (FeatureMathSectorROIModel)((itemsDatum is FeatureMathSectorROIModel) ? itemsDatum : null)) != null)
				{
					value = ((SectorROIModel)(object)val).CenterPoint;
				}
				pointCollection.Add(value);
			}
			FixPointX = pointCollection.Sum((Point r) => r.X) / (double)pointCollection.Count;
			FixPointY = pointCollection.Sum((Point r) => r.Y) / (double)pointCollection.Count;
		}
		else
		{
			IsSetCrossByManual = false;
			FixPointX = 0.0;
			FixPointY = 0.0;
		}
	}

	protected override void AddRoiDelegate(IROI roi)
	{
		roi.DataChangedCommand = (ICommand)new DelegateCommand<IROI>((Action<IROI>)RoiParamChange);
		(roi as RoiBaseParameter)?.NotifyPropertyChanged("DataChangedCommand");
		(roi as RoiParameter)?.NotifyPropertyChanged("DataChangedCommand");
	}
}
