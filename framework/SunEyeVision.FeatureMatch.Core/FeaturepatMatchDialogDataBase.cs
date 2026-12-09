using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Xml;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Xml;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.ModuleControl;

public class FeaturepatMatchDialogDataBase : CompressMaskData, INotifyPropertyChanged
{
	public string FeatureMatchName = string.Empty;

	public static string curVersion = "V3.0.0 build0927";

	public string version;

	public int PatVersion;

	[CloneExclude]
	public ImageData CurImageData;

	[CloneExclude]
	public ImageData ModelImageData;

	public byte[] otherMask;

	[CloneExclude]
	public byte[] ModelData;

	private byte[] MaskTemp;

	public string PolygonROIPoints;

	public ObservableCollection<IROI> _ItemsData = new ObservableCollection<IROI>();

	public bool _isUpdate = false;

	private ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT> _PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();

	private ObservableCollection<object> shapeList = new ObservableCollection<object>();

	public double _FixPointX = 0.0;

	public double _FixPointY = 0.0;

	public SDKFeatureMatchData SDKImportData;

	private Assembly assembly = null;

	private bool needSaveModelData = false;

	private BaseNode CloneCompareObj = null;

	public string CurImageDataKeyStr { get; set; }

	public NameValueItem ItemOwner { get; set; }

	public ImageData CurImageDataA
	{
		get
		{
			lock (this)
			{
				if (CurImageData != null && CurImageData.ImageBuffer == null && !string.IsNullOrEmpty(CurImageDataKeyStr))
				{
					CurImageData.ImageBuffer = ItemOwner.InnerGetByteUserDataValue(CurImageDataKeyStr);
					CurImageDataKeyStr = null;
					ItemOwner = null;
				}
				return CurImageData;
			}
		}
		set
		{
			CurImageData = value;
		}
	}

	public ObservableCollection<IROI> ItemsData
	{
		get
		{
			return _ItemsData;
		}
		set
		{
			if (_ItemsData != value)
			{
				_ItemsData = value;
				NotifyPropertyChanged("ItemsData");
				DoItemsDataChanged();
			}
		}
	}

	public bool IsUpdate
	{
		get
		{
			return _isUpdate;
		}
		set
		{
			if (_isUpdate != value)
			{
				_isUpdate = value;
				NotifyPropertyChanged("IsUpdate");
			}
		}
	}

	public ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT> PointsData
	{
		get
		{
			return _PointsData;
		}
		set
		{
			if (_PointsData != value)
			{
				_PointsData = value;
			}
			NotifyPropertyChanged("PointsData");
			NotifyPropertyChanged("EditOutlinePointsEnable");
		}
	}

	public ObservableCollection<object> ShapeList => shapeList;

	public bool EditOutlinePointsEnable => PointsData != null && PointsData.Count > 0;

	public bool IsSetCrossByManual { get; set; } = false;

	public double FixPointX
	{
		get
		{
			return _FixPointX;
		}
		set
		{
			if (_FixPointX != value)
			{
				_FixPointX = value;
				NotifyPropertyChanged("FixPointX");
				if (SpecialRoiList.Count > 0 && SpecialRoiList.First() is CrossROIModel crossROIModel)
				{
					crossROIModel.CenterX = _FixPointX;
				}
			}
		}
	}

	public double FixPointY
	{
		get
		{
			return _FixPointY;
		}
		set
		{
			if (_FixPointY != value)
			{
				_FixPointY = value;
				NotifyPropertyChanged("FixPointY");
				if (SpecialRoiList.Count > 0 && SpecialRoiList.First() is CrossROIModel crossROIModel)
				{
					crossROIModel.CenterY = _FixPointY;
				}
			}
		}
	}

	public Assembly Assembly
	{
		get
		{
			if (assembly == null)
			{
				string currentPath = CurrentPathHelper.Instance.GetCurrentPath();
				currentPath += "Module(sp)\\x64\\.CommonControl\\PatCreateCSharp.dll";
				try
				{
					assembly = Assembly.UnsafeLoadFrom(currentPath);
				}
				catch (Exception arg)
				{
					LogHelper.objLog.Error($"Get assembly error:{arg},assembly path={currentPath}");
				}
			}
			return assembly;
		}
	}

	public bool NeedSaveModelData
	{
		get
		{
			return needSaveModelData;
		}
		set
		{
			if (needSaveModelData != value)
			{
				needSaveModelData = value;
				NotifyPropertyChanged("NeedSaveModelData");
			}
		}
	}

	public ObservableCollection<IROI> SpecialRoiList { get; set; } = new ObservableCollection<IROI>
	{
		new CrossROIModel
		{
			CenterPoint = default
		}
	};

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected void SetProperty<T>(ref T prop, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			NotifyPropertyChanged(propertyName);
		}
	}

	protected virtual void AddRoiDelegate(IROI roi)
	{
	}

	public void ReFreshData()
	{
		foreach (IROI itemsDatum in _ItemsData)
		{
			AddRoiDelegate(itemsDatum);
		}
	}

	protected virtual void DoItemsDataChanged()
	{
	}

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (compressMask != null)
		{
			otherMask = CompressToNormalMask(compressMask, 1);
		}
		(SpecialRoiList[0] as CrossROIModel).CenterPoint = new Point(FixPointX, FixPointY);
		return this;
	}

	protected override void BeforSaveBaseNode()
	{
		if (otherMask != null)
		{
			compressMask = NormalToCompressMask(otherMask, 1);
			MaskTemp = otherMask;
			otherMask = null;
		}
		else
		{
			compressMask = null;
		}
		List<IROI> list = ItemsData.Where((IROI p) => p is IPolygonROI)?.ToList();
		if (list != null && list.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IROI item in list)
		{
			ObservableCollection<Point> polygonPoints = (item as IPolygonROI).PolygonPoints;
			foreach (Point item2 in polygonPoints)
			{
				stringBuilder.Append(item2.X).Append(',').Append(item2.Y)
					.Append(';');
			}
			stringBuilder.Append('-');
		}
		if (stringBuilder.Length > 12)
		{
			PolygonROIPoints = stringBuilder.ToString();
		}
	}

	protected override void AfterSaveBaseNode()
	{
		otherMask = MaskTemp;
		MaskTemp = null;
	}

	public virtual void DoClear()
	{
		ItemsData.Clear();
		otherMask = null;
	}

	public virtual FeaturepatMatchDialogDataBase DeepCopyModelData(bool excludeBigData = false, bool isSaveImage = false)
	{
		return null;
	}

	public virtual int GetOutLinePoints()
	{
		return -1;
	}

	/// <summary>
	/// 模型大对象深拷贝（原厂 <c>FeatureMatchHelper.DeepCopyModelBigData</c> 的数据部分）：
	/// 训练图、模型缩略图、掩膜、模型字节、边缘点。不带任何 UI 逻辑，供各模板数据共用。
	/// </summary>
	public void DeepCopyModelBigData(FeaturepatMatchDialogDataBase target)
	{
		if (target == null || CurImageDataA == null)
		{
			return;
		}
		int length = CurImageDataA.Height * CurImageDataA.Width;
		target.CurImageDataA.ImageBuffer = new byte[length];
		Buffer.BlockCopy(CurImageDataA.ImageBuffer, 0, target.CurImageDataA.ImageBuffer, 0, length);
		if (ModelImageData != null)
		{
			target.ModelImageData = new ImageData();
			int modelLength = ModelImageData.Height * ModelImageData.Width * 3;
			target.ModelImageData.ImageBuffer = new byte[modelLength];
			Buffer.BlockCopy(ModelImageData.ImageBuffer, 0, target.ModelImageData.ImageBuffer, 0, modelLength);
			target.ModelImageData.Height = ModelImageData.Height;
			target.ModelImageData.Width = ModelImageData.Width;
			target.ModelImageData.PixelFormat = ModelImageData.PixelFormat;
		}
		if (otherMask != null)
		{
			target.otherMask = new byte[length];
			Buffer.BlockCopy(otherMask, 0, target.otherMask, 0, length);
		}
		if (ModelData != null)
		{
			target.ModelData = new byte[ModelData.Length];
			Buffer.BlockCopy(ModelData, 0, target.ModelData, 0, ModelData.Length);
		}
		target.PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
		foreach (MVBPATMATCH_EDGEPOINT_OUT point in PointsData)
		{
			target.PointsData.Add(point);
		}
	}

	public void SetCompareSit()
	{
		try
		{
			CloneCompareObj = Clone<BaseNode>(isCloneExclude: true);
		}
		catch
		{
		}
	}

	public bool CheckChanged()
	{
		if (CloneCompareObj == null)
		{
			return false;
		}
		bool flag = CompareValues(CloneCompareObj, isCloneExclude: true);
		if (!flag)
		{
		}
		return flag;
	}

	public void ClearCompareSit()
	{
		CloneCompareObj = null;
	}
}
