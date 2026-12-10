using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.BaseData;
using SunEyeVision.Data;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PcUi.Controls;
using SunEyeVision.PropertyGrid.CustomAttribute;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.BaseControls;
using SunEyeVision.BaseControls.Base.ImageView.Shape;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Wpf;
using SunEyeVision.Controls.Wpf.DataForUI;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("图像", "基础", IndexGroup = 1)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ImageSourceInfo", DisplayNameA = "ImageSourceInfo", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ShapeObjectPath", DisplayNameA = "ShapeObjectPath", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "LayerOverlayInfo1", DisplayNameA = "LayerOverlayInfo1", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "LayerOverlayInfo2", DisplayNameA = "LayerOverlayInfo2", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "LayerOverlayInfo3", DisplayNameA = "LayerOverlayInfo3", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "KeepLastResult", DisplayNameA = "KeepLastResult", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowStatusBar", DisplayNameA = "ShowStatusBar", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowToolsBar", DisplayNameA = "ShowToolsBar", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowCross", DisplayNameA = "ShowCross", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowHistoricalImageList", DisplayNameA = "Lang_HistoricalImagesList", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "HistoricalImagesNumber", DisplayNameA = "Lang_HistoricalImagesNumber", SortNumberA = 4)]
public partial class ImageControl : BaseControl, IComponentConnector
{
	public int _imageIndex;

	public const string CValueType = "image";

	private uint executeCount;

	private uint bufferExecuteCount;

	private List<CrossData> crossDatas = null;

	private bool _ShowCross = false;

	private object needRenderSignal = null;

	private ConcurrentDictionary<string, ImageData> displayImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> displayShapeStore = new ConcurrentDictionary<object, object>();

	private ConcurrentDictionary<string, ImageData> bufferImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> bufferShapeStore = new ConcurrentDictionary<object, object>();

	private ConcurrentDictionary<string, ImageData> spareImageStore = new ConcurrentDictionary<string, ImageData>();

	private ConcurrentDictionary<object, object> spareShapeStore = new ConcurrentDictionary<object, object>();

	private uint OwnerProcessID = 0u;

	private bool isRendering = false;

	private uint FixedExcuteCount;

	private bool NeedFixed = false;

	private bool NeedFixedSpare = false;

	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ISevDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnImageSourceChanged));

	private object imageDataSource;

	private uint curExecuteCount;

	private string imageSourceInfo;

	public static readonly DependencyProperty KeepLastResultProperty = DependencyProperty.Register("KeepLastResult", typeof(bool), typeof(ImageControl), new PropertyMetadata(true, OnKeepLastResultChanged));

	private bool _KeepLastResult = true;

	public static readonly DependencyProperty ShowStatusBarProperty = DependencyProperty.Register("ShowStatusBar", typeof(bool), typeof(ImageControl), new PropertyMetadata(true, OnShowToolsBarValueChaned));

	public static readonly DependencyProperty ShowToolsBarProperty = DependencyProperty.Register("ShowToolsBar", typeof(bool), typeof(ImageControl), new PropertyMetadata(true));

	public static readonly DependencyProperty ImageControlNameProperty = DependencyProperty.Register("ImageControlName", typeof(string), typeof(ImageControl), new PropertyMetadata(null, ImageControlNamePropertyChangedCallback));

	public static readonly DependencyProperty IsSubControlProperty = DependencyProperty.Register("IsSubControl", typeof(bool), typeof(ImageControl), new PropertyMetadata(false));

	public static readonly DependencyProperty CrossBrushProperty = DependencyProperty.Register("CrossBrush", typeof(Brush), typeof(ImageControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty CrossThicknessProperty = DependencyProperty.Register("CrossThickness", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.Register("HorizontalOffset", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty VerticalOffsetProperty = DependencyProperty.Register("VerticalOffset", typeof(double), typeof(ImageControl), new PropertyMetadata(0.0));

	public static readonly DependencyProperty DragAndTransformEanbleProperty = DependencyProperty.Register("DragAndTransformEanble", typeof(bool), typeof(ImageControl), new PropertyMetadata(true));

	private ObservableCollection<object> oshapeList = new ObservableCollection<object>();

	public static readonly DependencyProperty ShapeObjectPathSourceProperty = DependencyProperty.Register("ShapeObjectPathSource", typeof(object), typeof(ImageControl), new PropertyMetadata(null, OnShapeObjectPathSourceChanged));

	private string shapeObjectPath;

	private string tempShapeObjectPath;

	private IList shapeList;

	private IList shapeSourceList;

	private DelegateCommand<IList> shapesConfigCommand = null;

	private int _ImageListPanelCurSelectedIndex = -1;

	private bool _ShowHistoricalImageList = false;

	public static readonly DependencyProperty ShowHistoricalImageListProperty = DependencyProperty.Register("ShowHistoricalImageList", typeof(bool), typeof(ImageControl), new PropertyMetadata(false, OnShowHistoricalImageListPropertyChanged));

	private int _HistoricalImagesNumber = 10;

	public static readonly DependencyProperty HistoricalImagesNumberProperty = DependencyProperty.Register("HistoricalImagesNumber", typeof(int), typeof(ImageControl), new PropertyMetadata(10, OnHistoricalImagesNumberPropertyChanged));

	public static readonly DependencyProperty HistoricalImageListProperty = DependencyProperty.Register("HistoricalImageList", typeof(ObservableCollection<ImageListBase>), typeof(ImageControl), new PropertyMetadata(null));

	private object _HistroyListLock = new object();

	private const int IMAGE_DEFAULT_WIDTH = 920;

	private const int IMAGE_DEFAULT_HEIGHT = 517;

	public static readonly DependencyProperty LayerOverlayInfo1SourceProperty = DependencyProperty.Register("LayerOverlayInfo1Source", typeof(ISevDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo1SourceChanged));

	public static readonly DependencyProperty LayerOverlayInfo2SourceProperty = DependencyProperty.Register("LayerOverlayInfo2Source", typeof(ISevDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo2SourceChanged));

	public static readonly DependencyProperty LayerOverlayInfo3SourceProperty = DependencyProperty.Register("LayerOverlayInfo3Source", typeof(ISevDisplayObject), typeof(ImageControl), new PropertyMetadata(null, OnLayerOverlayInfo3SourceChanged));

	private string layerOverlayInfo1;

	private string layerOverlayInfo2;

	private string layerOverlayInfo3;

	public ObservableCollection<Image> checkImageList = new ObservableCollection<Image>();

	public ObservableCollection<TransparencyData> imageTransparencyList = new ObservableCollection<TransparencyData>
	{
		new TransparencyData
		{
			ImageTransparency = 191,
			ZIndex = 100,
			IsUsed = false
		},
		new TransparencyData
		{
			ImageTransparency = 127,
			ZIndex = 101,
			IsUsed = false
		},
		new TransparencyData
		{
			ImageTransparency = 63,
			ZIndex = 102,
			IsUsed = false
		}
	};

	private Byte2ImageSource _byte2Image = new Byte2ImageSource();

	public uint ExecuteCount
	{
		get
		{
			return executeCount;
		}
		set
		{
			if (executeCount != value)
			{
				executeCount = value;
			}
		}
	}

	public uint BufferExecuteCount
	{
		get
		{
			return bufferExecuteCount;
		}
		set
		{
			if (bufferExecuteCount != value)
			{
				bufferExecuteCount = value;
			}
		}
	}

	public List<CrossData> CrossDatas
	{
		get
		{
			if (crossDatas == null)
			{
				crossDatas = new List<CrossData>
				{
					new CrossData
					{
						index = 1
					},
					new CrossData
					{
						index = 2
					}
				};
			}
			return crossDatas;
		}
	}

	public bool ShowCross
	{
		get
		{
			return _ShowCross;
		}
		set
		{
			if (_ShowCross != value)
			{
				_ShowCross = value;
				SetCross();
				OnPropertyChanged("ShowCross");
			}
		}
	}

	public uint SpareExecuteCount { get; set; }

	public ISevDisplayObject ImageSource
	{
		get
		{
			return (ISevDisplayObject)GetValue(ImageSourceProperty);
		}
		set
		{
			SetValue(ImageSourceProperty, value);
		}
	}

	public object ImageDataSource
	{
		get
		{
			return imageDataSource;
		}
		set
		{
			if (imageDataSource != value)
			{
				imageDataSource = value;
				OnPropertyChanged("ImageDataSource");
			}
		}
	}

	[CustomEditor(typeof(BindingPathEditor))]
	public string ImageSourceInfo
	{
		get
		{
			return imageSourceInfo;
		}
		set
		{
			if (!(imageSourceInfo != value))
			{
				return;
			}
			if (IsDesignMode)
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					if (!string.IsNullOrWhiteSpace(ShapeObjectPath))
					{
						ShapeObjectPath = string.Empty;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo1))
					{
						LayerOverlayInfo1 = null;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo2))
					{
						LayerOverlayInfo2 = null;
					}
					if (!string.IsNullOrWhiteSpace(LayerOverlayInfo3))
					{
						LayerOverlayInfo3 = null;
					}
				}
				else
				{
					string value2 = string.Empty;
					int num = value.IndexOf('.');
					if (num > -1)
					{
						value2 = value.Substring(0, num);
					}
					if (!string.IsNullOrWhiteSpace(value2))
					{
						if (!string.IsNullOrWhiteSpace(ShapeObjectPath) && !ShapeObjectPath.StartsWith(value2))
						{
							ShapeObjectPath = string.Empty;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo1) && !LayerOverlayInfo1.StartsWith(value2))
						{
							LayerOverlayInfo1 = null;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo2) && !LayerOverlayInfo2.StartsWith(value2))
						{
							LayerOverlayInfo2 = null;
						}
						if (!string.IsNullOrWhiteSpace(LayerOverlayInfo3) && !LayerOverlayInfo3.StartsWith(value2))
						{
							LayerOverlayInfo3 = null;
						}
					}
				}
			}
			imageSourceInfo = value;
			if (!string.IsNullOrEmpty(imageSourceInfo))
			{
				try
				{
					ImageSource = SevSolution.Instance?[imageSourceInfo] as SunEyeVision.XmlParser.Object;
					if (ImageSource == null)
					{
						LogHelper.frontedLog.Error("Get ImageSource NG. SevSolution.Instance?[\"" + imageSourceInfo + "\"] == null ");
					}
					else
					{
						LogHelper.frontedLog.Info("Get ImageSource OK. SevSolution.Instance?[\"" + imageSourceInfo + "\"] OK.");
					}
				}
				catch (Exception message)
				{
					LogHelper.frontedLog.ErrorFormat("SevSolution.Instance?[{0}]_NG" + imageSourceInfo);
					LogHelper.frontedLog.Error(message);
					ImageSource = null;
				}
			}
			else
			{
				ImageSource = null;
			}
			if (IsDesignMode)
			{
				SetValueToXaml("ImageSourceInfo", imageSourceInfo);
				OnPropertyChanged("ImageSourceInfo");
			}
		}
	}

	public bool KeepLastResult
	{
		get
		{
			return (bool)GetValue(KeepLastResultProperty);
		}
		set
		{
			SetValue(KeepLastResultProperty, value);
		}
	}

	public bool ShowStatusBar
	{
		get
		{
			return (bool)GetValue(ShowStatusBarProperty);
		}
		set
		{
			SetValue(ShowStatusBarProperty, value);
		}
	}

	public bool ShowToolsBar
	{
		get
		{
			return (bool)GetValue(ShowToolsBarProperty);
		}
		set
		{
			SetValue(ShowToolsBarProperty, value);
		}
	}

	public string ImageControlName
	{
		get
		{
			return (string)GetValue(ImageControlNameProperty);
		}
		set
		{
			SetValue(ImageControlNameProperty, value);
		}
	}

	public bool IsSubControl
	{
		get
		{
			return (bool)GetValue(IsSubControlProperty);
		}
		set
		{
			SetValue(IsSubControlProperty, value);
		}
	}

	public Brush CrossBrush
	{
		get
		{
			return (Brush)GetValue(CrossBrushProperty);
		}
		set
		{
			SetValue(CrossBrushProperty, value);
		}
	}

	[MinMaxValidationRule(0.6, 999.0)]
	public double CrossThickness
	{
		get
		{
			return (double)GetValue(CrossThicknessProperty);
		}
		set
		{
			SetValue(CrossThicknessProperty, value);
		}
	}

	[MinMaxValidationRule(-10000.0, 10000.0)]
	public double HorizontalOffset
	{
		get
		{
			return (double)GetValue(HorizontalOffsetProperty);
		}
		set
		{
			SetValue(HorizontalOffsetProperty, value);
		}
	}

	[MinMaxValidationRule(-10000.0, 10000.0)]
	public double VerticalOffset
	{
		get
		{
			return (double)GetValue(VerticalOffsetProperty);
		}
		set
		{
			SetValue(VerticalOffsetProperty, value);
		}
	}

	public bool DragAndTransformEanble
	{
		get
		{
			return (bool)GetValue(DragAndTransformEanbleProperty);
		}
		set
		{
			SetValue(DragAndTransformEanbleProperty, value);
		}
	}

	public ObservableCollection<object> OShapeList
	{
		get
		{
			return oshapeList;
		}
		set
		{
			if (oshapeList != value)
			{
				oshapeList = value;
				OnPropertyChanged("OShapeList");
			}
		}
	}

	public object ShapeObjectPathSource
	{
		get
		{
			return GetValue(ShapeObjectPathSourceProperty);
		}
		set
		{
			SetValue(ShapeObjectPathSourceProperty, value);
		}
	}

	[CustomEditor(typeof(ShapeBindingPathEditor))]
	public string ShapeObjectPath
	{
		get
		{
			return shapeObjectPath;
		}
		set
		{
			string text = shapeObjectPath;
			if (!(value == text))
			{
				shapeObjectPath = value;
				ShapeObjectPathSource = value;
				SetValueToXaml("ShapeObjectPath", shapeObjectPath);
				OnPropertyChanged("ShapeObjectPath");
			}
		}
	}

	[Browsable(false)]
	public IList ShapeList
	{
		get
		{
			try
			{
				bool flag = false;
				if (tempShapeObjectPath != ShapeObjectPath)
				{
					tempShapeObjectPath = ShapeObjectPath;
					flag = true;
				}
				string[] array = ShapeObjectPath?.Split(';');
				if (array == null || array.Count() == 0)
				{
					return new List<object>();
				}
				if (shapeList == null || shapeList.Count == 0 || flag)
				{
					shapeList = array.Select((string p) => SevSolution.Instance[p]).ToList() ?? new List<object>();
				}
				return shapeList;
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				return new List<object>();
			}
		}
	}

	[Browsable(false)]
	public IList ShapeSourceList
	{
		get
		{
			if (string.IsNullOrWhiteSpace(ImageSourceInfo))
			{
				return null;
			}
			string[] array = ImageSourceInfo?.Split('.');
			if (array == null || array.Count() < 3)
			{
				return null;
			}
			string text = "";
			if (array.Length == 3)
			{
				text = array[0];
			}
			else
			{
				int num = array.Length - 3;
				for (int i = 0; i < num; i++)
				{
					text = text + array[i] + ".";
				}
				text = text.TrimEnd('.');
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			ISevModuleSet obj = SevSolution.Instance?[text] as ISevModuleSet;
			shapeSourceList = ((obj != null) ? obj.GetInternalObjectTree((SevModule p) => true, "Output", (SunEyeVision.XmlParser.Object p) => Enum.TryParse<ObjectShapeTypeEnum>(p.TypeA, out var _), isIncludeInside: false, isNeedNull: false, isIncludeSelf: true) : null);
			IList ls = ShapeList;
			if (ls != null && ls.Count > 0)
			{
				GetLeafNode(shapeSourceList)?.Where((Holder p) => ls.Contains(p.HolderTarget)).ToList().ForEach((Holder p) =>
				{
					p.OutputEnabled = true;
				});
			}
			return shapeSourceList;
		}
	}

	[Browsable(false)]
	public IList TextShapeList
	{
		get
		{
			try
			{
				IEnumerable<string> enumerable = ShapeObjectPath?.Split(';').Where((string w) => w.Contains("[Display].Show Text"));
				return ((enumerable != null) ? enumerable.Select((string p) => SevSolution.Instance[p]).ToList() : null) ?? new List<object>();
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				return new List<object>();
			}
		}
	}

	public ICommand ShapesConfigCommand => (ICommand)(shapesConfigCommand ?? (shapesConfigCommand = new DelegateCommand<IList>((Action<IList>)ShapesConfigCommandExecute)));

	public bool BReceiveData
	{
		get
		{
			if (ImageListPanelCurSelectedIndex >= 0)
			{
				return false;
			}
			return true;
		}
	}

	public int ImageListPanelCurSelectedIndex
	{
		get
		{
			return _ImageListPanelCurSelectedIndex;
		}
		set
		{
			if (_ImageListPanelCurSelectedIndex != value)
			{
				_ImageListPanelCurSelectedIndex = value;
				OnPropertyChanged("ImageListPanelCurSelectedIndex");
			}
		}
	}

	public bool ShowHistoricalImageList
	{
		get
		{
			return (bool)GetValue(ShowHistoricalImageListProperty);
		}
		set
		{
			SetValue(ShowHistoricalImageListProperty, value);
		}
	}

	[MinMaxValidationRule(0.0, 20.0)]
	public int HistoricalImagesNumber
	{
		get
		{
			return (int)GetValue(HistoricalImagesNumberProperty);
		}
		set
		{
			SetValue(HistoricalImagesNumberProperty, value);
		}
	}

	public ObservableCollection<ImageListBase> HistoricalImageList
	{
		get
		{
			return (ObservableCollection<ImageListBase>)GetValue(HistoricalImageListProperty);
		}
		set
		{
			SetValue(HistoricalImageListProperty, value);
		}
	}

	public ISevDisplayObject LayerOverlayInfo1Source
	{
		get
		{
			return (ISevDisplayObject)GetValue(LayerOverlayInfo1SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo1SourceProperty, value);
		}
	}

	public ISevDisplayObject LayerOverlayInfo2Source
	{
		get
		{
			return (ISevDisplayObject)GetValue(LayerOverlayInfo2SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo2SourceProperty, value);
		}
	}

	public ISevDisplayObject LayerOverlayInfo3Source
	{
		get
		{
			return (ISevDisplayObject)GetValue(LayerOverlayInfo3SourceProperty);
		}
		set
		{
			SetValue(LayerOverlayInfo3SourceProperty, value);
		}
	}

	[CustomEditor(typeof(BindingPathEditor))]
	public string LayerOverlayInfo1
	{
		get
		{
			return layerOverlayInfo1;
		}
		set
		{
			if (layerOverlayInfo1 != value)
			{
				layerOverlayInfo1 = value;
				SetValueToXaml("LayerOverlayInfo1", layerOverlayInfo1);
				if (!string.IsNullOrEmpty(layerOverlayInfo1))
				{
					LayerOverlayInfo1Source = SevSolution.Instance?[layerOverlayInfo1] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo1Source = null;
				}
				OnPropertyChanged("LayerOverlayInfo1");
			}
		}
	}

	[CustomEditor(typeof(BindingPathEditor))]
	public string LayerOverlayInfo2
	{
		get
		{
			return layerOverlayInfo2;
		}
		set
		{
			if (layerOverlayInfo2 != value)
			{
				layerOverlayInfo2 = value;
				SetValueToXaml("LayerOverlayInfo2", layerOverlayInfo2);
				if (!string.IsNullOrEmpty(layerOverlayInfo2))
				{
					LayerOverlayInfo2Source = SevSolution.Instance?[layerOverlayInfo2] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo2Source = null;
				}
				OnPropertyChanged("LayerOverlayInfo2");
			}
		}
	}

	[CustomEditor(typeof(BindingPathEditor))]
	public string LayerOverlayInfo3
	{
		get
		{
			return layerOverlayInfo3;
		}
		set
		{
			if (layerOverlayInfo3 != value)
			{
				layerOverlayInfo3 = value;
				SetValueToXaml("LayerOverlayInfo3", layerOverlayInfo3);
				if (!string.IsNullOrEmpty(layerOverlayInfo3))
				{
					LayerOverlayInfo3Source = SevSolution.Instance?[layerOverlayInfo3] as SunEyeVision.XmlParser.Object;
				}
				else
				{
					LayerOverlayInfo3Source = null;
				}
				OnPropertyChanged("LayerOverlayInfo3");
			}
		}
	}

	private void SetCross()
	{
		CrossDatas[0].IsVisible = true;
		foreach (CrossData crossData in CrossDatas)
		{
			if (!OShapeList.Contains(crossData))
			{
				crossData.ImageWidth = ImageView.ImageSourceWidth;
				crossData.ImageHeight = ImageView.ImageSourceWidth;
				crossData.Init();
				OShapeList.Add(crossData);
			}
		}
	}

	public void P_ValueChanged(object sender, EventArgs e)
	{
		if (sender == null || !(e is ValueEventArgs e2))
		{
			return;
		}
		if ((NeedFixed && e2.ExecuteCount != FixedExcuteCount) || e2.ExecuteCount == SpareExecuteCount)
		{
			if (e2.ExecuteCount != SpareExecuteCount)
			{
				SpareExecuteCount = e2.ExecuteCount;
				spareImageStore.Clear();
				spareShapeStore.Clear();
			}
			SetRenderDataToStore(sender, e2, spareImageStore, spareShapeStore);
			return;
		}
		if (e2.ExecuteCount != BufferExecuteCount)
		{
			BufferExecuteCount = e2.ExecuteCount;
			bufferImageStore.Clear();
			bufferShapeStore.Clear();
		}
		if (SpareExecuteCount == BufferExecuteCount)
		{
			LogHelper.Error("错误，同一批数据进了两个不同的缓存.BufferExecuteCount = " + BufferExecuteCount);
		}
		SetRenderDataToStore(sender, e2, bufferImageStore, bufferShapeStore);
	}

	private void SetRenderDataToStore(object sender, ValueEventArgs valueEventArgs, ConcurrentDictionary<string, ImageData> imageStore, ConcurrentDictionary<object, object> shapeStore)
	{
		if (!BReceiveData)
		{
			return;
		}
		if (valueEventArgs.ValueType == "image" || valueEventArgs.ValueType == "pixelinfoimage")
		{
			if (sender is SunEyeVision.XmlParser.Object obj)
			{
				SetImageToStore(imageStore, obj, valueEventArgs);
			}
		}
		else if (shapeStore.ContainsKey(sender))
		{
			shapeStore[sender] = valueEventArgs;
		}
		else
		{
			shapeStore.TryAdd(sender, valueEventArgs);
		}
	}

	private IImageData SetImageDataBuffer(IImageData tempImageData)
	{
		PixelFormat npixelFormats = Byte2ImageSource.StringToPixelFormat(tempImageData.PixelFormat);
		tempImageData.Buffer = _byte2Image.GetImageBufferByFileName(tempImageData.MemoryAddress, tempImageData.Width, tempImageData.Height, npixelFormats, isDirect: false);
		return tempImageData;
	}

	private void SetImageToStore(ConcurrentDictionary<string, ImageData> store, SunEyeVision.XmlParser.Object obj, ValueEventArgs valueEventArgs)
	{
		if (SevSolution.Instance?[imageSourceInfo] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey("SelectedImage"))
			{
				store["SelectedImage"] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd("SelectedImage", valueEventArgs.Value as ImageData);
			}
		}
		else if (SevSolution.Instance?[LayerOverlayInfo1] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo1))
			{
				store[LayerOverlayInfo1] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo1, valueEventArgs.Value as ImageData);
			}
		}
		else if (SevSolution.Instance?[LayerOverlayInfo2] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo2))
			{
				store[LayerOverlayInfo2] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo2, valueEventArgs.Value as ImageData);
			}
		}
		else if (SevSolution.Instance?[LayerOverlayInfo3] as SunEyeVision.XmlParser.Object == obj)
		{
			if (store.ContainsKey(LayerOverlayInfo3))
			{
				store[LayerOverlayInfo3] = valueEventArgs.Value as ImageData;
			}
			else
			{
				store.TryAdd(LayerOverlayInfo3, valueEventArgs.Value as ImageData);
			}
		}
	}

	public void OnPreduceResultCallBackArrived(object sender, EventArgs e)
	{
		if (!(e is ValueEventArgs e2))
		{
			return;
		}
		try
		{
			if (!(e2.Value is ImvsSdkDefine.IMVS_MODULE_WORK_STAUS iMVS_MODULE_WORK_STAUS))
			{
				return;
			}
			if (iMVS_MODULE_WORK_STAUS.nWorkStatus == 0)
			{
				if ((NeedFixed || NeedFixedSpare || isRendering) && e2.ExecuteCount != FixedExcuteCount)
				{
					needRenderSignal = e2;
					return;
				}
				if (e2.ExecuteCount != ExecuteCount)
				{
					LogHelper.Debug($"不应该进这个分支.args.ExecuteCount = {e2.ExecuteCount}, ExecuteCount = {ExecuteCount}");
					ExecuteCount = e2.ExecuteCount;
				}
				bool isSpare = e2.ExecuteCount == SpareExecuteCount;
				UpdateRender(e2.ExecuteCount, isSpare);
			}
			else if (iMVS_MODULE_WORK_STAUS.nWorkStatus == 1)
			{
				ExecuteCount = iMVS_MODULE_WORK_STAUS.nExecuteCount;
			}
		}
		catch (Exception)
		{
			LogHelper.Debug("Set isReadyToRender True in Exception.");
		}
	}

	private void UpdateRender(uint executeCount, bool isSpare = false)
	{
		if (ImageDataSource == null)
		{
			isRendering = false;
		}
		FixedExcuteCount = executeCount;
		if (isSpare)
		{
			NeedFixedSpare = true;
		}
		else
		{
			NeedFixed = true;
		}
		Task.Run(() =>
		{
			try
			{
				while (SunEyeVision.XmlParser.Object.GetDataSendFinishState(OwnerProcessID, executeCount))
				{
					Thread.Sleep(3);
				}
				ExchangeBuffer(isSpare);
				if (isSpare)
				{
					NeedFixedSpare = false;
				}
				else
				{
					NeedFixed = false;
				}
				if (displayImageStore.TryGetValue("SelectedImage", out var image) && image != ImageDataSource)
				{
					isRendering = true;
					if (_ShowHistoricalImageList && _HistoricalImagesNumber > 0)
					{
						uint excuteCountFromFileName = _byte2Image.GetExcuteCountFromFileName(((IImageData)image).MemoryAddress);
						if (excuteCountFromFileName != executeCount)
						{
							isRendering = false;
							return;
						}
						image = SetImageDataBuffer(image) as ImageData;
						excuteCountFromFileName = _byte2Image.GetExcuteCountFromFileName(((IImageData)image).MemoryAddress);
						if (excuteCountFromFileName != executeCount)
						{
							isRendering = false;
							return;
						}
					}
					Dispatcher.Invoke(() =>
					{
						if (BReceiveData)
						{
							curExecuteCount = executeCount;
							ImageDataSource = image;
						}
						else
						{
							AfterSetImageEnd();
						}
					}, DispatcherPriority.Background);
				}
				if (!_KeepLastResult && !isRendering && image == null && image == null && image != ImageDataSource)
				{
					isRendering = true;
					Dispatcher.Invoke(() =>
					{
						if (BReceiveData)
						{
							curExecuteCount = executeCount;
							ImageDataSource = image;
						}
						else
						{
							AfterSetImageEnd();
						}
					}, DispatcherPriority.Background);
				}
			}
			catch (Exception ex)
			{
				isRendering = false;
				LogHelper.frontedLog.Error("渲染异常：" + ex.Message + ex.StackTrace);
			}
		});
	}

	private void ExchangeBuffer(bool isSpare = false)
	{
		if (isSpare)
		{
			ConcurrentDictionary<string, ImageData> concurrentDictionary = displayImageStore;
			ConcurrentDictionary<object, object> concurrentDictionary2 = displayShapeStore;
			displayImageStore = spareImageStore;
			displayShapeStore = spareShapeStore;
			spareImageStore = concurrentDictionary;
			spareShapeStore = concurrentDictionary2;
		}
		else
		{
			ConcurrentDictionary<string, ImageData> concurrentDictionary3 = displayImageStore;
			ConcurrentDictionary<object, object> concurrentDictionary4 = displayShapeStore;
			displayImageStore = bufferImageStore;
			displayShapeStore = bufferShapeStore;
			bufferImageStore = concurrentDictionary3;
			bufferShapeStore = concurrentDictionary4;
		}
	}

	private void ImageView_OnSetImageEnd(object sender, string msg)
	{
		try
		{
			bool result = true;
			if (bool.TryParse(msg, out result) && !result)
			{
				return;
			}
			UpdateShapesWithCallBackData();
			if (!BReceiveData || !_ShowHistoricalImageList || _HistoricalImagesNumber <= 0)
			{
				return;
			}
			IImageData imageData = ImageView.ImageDataSource;
			IList source = ImageView.ShapeList;
			if (imageData == null || imageData.Buffer == null || imageData.Buffer.Length == 0)
			{
				return;
			}
			ImageListBase imageListBase = new ImageListBase();
			imageListBase.ExecuteCount = curExecuteCount;
			imageListBase.ImageSource = imageData as ImageData;
			imageListBase.OShapeListObject = new ObservableCollection<object>(source.OfType<object>());
			ImageListBase item = imageListBase;
			if (HistoricalImageList != null)
			{
				HistoricalImageList.Add(item);
				if (HistoricalImageList.Count > HistoricalImagesNumber)
				{
					HistoricalImageList.RemoveAt(0);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error("渲染异常：" + ex.Message + ex.StackTrace);
		}
		finally
		{
			AfterSetImageEnd();
		}
	}

	private void AfterSetImageEnd()
	{
		displayImageStore.Clear();
		displayShapeStore.Clear();
		isRendering = false;
		if (needRenderSignal is ValueEventArgs e)
		{
			if (e.ExecuteCount == SpareExecuteCount)
			{
				UpdateRender(e.ExecuteCount, isSpare: true);
			}
			else if (e.ExecuteCount == BufferExecuteCount)
			{
				UpdateRender(e.ExecuteCount);
			}
			else if (SunEyeVision.XmlParser.Object.GetDataSendFinishState(OwnerProcessID, executeCount))
			{
				UpdateRender(e.ExecuteCount);
			}
		}
		needRenderSignal = null;
	}

	private void UpdateShapesWithCallBackData(ConcurrentDictionary<object, object> shapeStore = null, ConcurrentDictionary<string, ImageData> imageStore = null)
	{
		if (!BReceiveData)
		{
			return;
		}
		ConcurrentDictionary<object, object> store = shapeStore ?? displayShapeStore;
		ImageView.ClearExternShapes();
		OShapeList.Clear();
		bool textUpdated = false;
		DrawShapesByStore(store, ref textUpdated);
		displayShapeStore.Clear();
		store = null;
		if (!textUpdated)
		{
			IList textShapeList = TextShapeList;
			try
			{
				if (textShapeList.Count > 0)
				{
					foreach (SunEyeVision.XmlParser.Object item in textShapeList.OfType<SunEyeVision.XmlParser.Object>())
					{
						if (item != null && item.IsDisplay)
						{
							List<object> shapes = item.GetValue(uint.MaxValue) as List<object>;
							DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView);
							item.ClearValueStore();
							shapes = null;
						}
					}
					textShapeList = null;
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			finally
			{
				textShapeList = null;
			}
		}
		AddCrossLine();
		UpdateCheckImages(imageStore);
	}

	private void AddCrossLine()
	{
		if (!ShowCross || CrossDatas == null)
		{
			return;
		}
		foreach (CrossData crossData in CrossDatas)
		{
			if (crossData.IsVisible && !OShapeList.Contains(crossData))
			{
				crossData.ImageWidth = ImageView.ImageSourceWidth;
				crossData.ImageHeight = ImageView.ImageSourceHeight;
				if (crossData.needInit)
				{
					crossData.Init();
					crossData.CenterPoint = new System.Windows.Point((double)crossData.ImageWidth * 0.5, (double)crossData.ImageHeight * 0.5);
				}
				OShapeList.Add(crossData);
			}
		}
	}

	private void ImageView_OnFreshExtendContent(object sender, object Tag)
	{
		UpdateCheckImages();
	}

	public void UpdateCheckImages(ConcurrentDictionary<string, ImageData> imageStore = null)
	{
		ConcurrentDictionary<string, ImageData> concurrentDictionary = imageStore ?? displayImageStore;
		byte transparency = 0;
		int num = (int)ImageView.GetImageViewWidth();
		int num2 = (int)ImageView.GetImageViewHeight();
		foreach (Image checkImage in checkImageList)
		{
			ImageData imageData = null;
			if (LayerOverlayInfo1 == checkImage.Uid)
			{
				imageData = ((!concurrentDictionary.Keys.Contains(LayerOverlayInfo1)) ? ((LayerOverlayInfo1Source as SunEyeVision.XmlParser.Object)?.GetValue(ExecuteCount) as ImageData) : concurrentDictionary[LayerOverlayInfo1]);
			}
			else if (LayerOverlayInfo2 == checkImage.Uid)
			{
				imageData = ((!concurrentDictionary.Keys.Contains(LayerOverlayInfo2)) ? ((LayerOverlayInfo2Source as SunEyeVision.XmlParser.Object)?.GetValue(ExecuteCount) as ImageData) : concurrentDictionary[LayerOverlayInfo2]);
			}
			else if (LayerOverlayInfo3 == checkImage.Uid)
			{
				imageData = ((!concurrentDictionary.Keys.Contains(LayerOverlayInfo3)) ? ((LayerOverlayInfo3Source as SunEyeVision.XmlParser.Object)?.GetValue(ExecuteCount) as ImageData) : concurrentDictionary[LayerOverlayInfo3]);
			}
			if (imageData != null)
			{
				TransparencyData transparencyData = imageTransparencyList.FirstOrDefault((TransparencyData p) => p.key == checkImage.Uid);
				if (transparencyData != null)
				{
					transparency = transparencyData.ImageTransparency;
				}
				_byte2Image.Clear();
				if (num == 0)
				{
					num = ((imageData == null || imageData.Width == 0) ? 920 : imageData.Width);
				}
				if (num2 == 0)
				{
					num2 = ((imageData == null || imageData.Height == 0) ? 517 : imageData.Height);
				}
				checkImage.Source = _byte2Image.BuiltBgraImageSource(imageData, num, num2, transparency);
			}
		}
		concurrentDictionary = null;
	}

	private void DrawShapesByStore(ConcurrentDictionary<object, object> store, ref bool textUpdated)
	{
		List<KeyValuePair<object, object>> list = store.ToList();
		foreach (KeyValuePair<object, object> item in list)
		{
			SunEyeVision.XmlParser.Object obj = item.Key as SunEyeVision.XmlParser.Object;
			if (item.Value is ValueEventArgs e)
			{
				List<object> list2 = e.Value as List<object>;
				if (list2 == null && e.Value is ImageData)
				{
					list2 = new List<object> { e.Value };
				}
				DrawCurModuleUIResult(obj, e.ValueType, list2);
				if (obj.NameA == "Show Text")
				{
					textUpdated = true;
				}
			}
		}
	}

	public void DrawCurModuleUIResult(SunEyeVision.XmlParser.Object displayobj, string shapeType, List<object> shapes)
	{
		try
		{
			if (!OShapeList.Any((object p) => p is IMultiPoint))
			{
				MultiPoint multiPoint = new MultiPoint();
				OShapeList.Add(multiPoint);
				multiPoint.OutlinePoints = new ObservableCollection<IOutlinePoint>();
				multiPoint.MicroPoints = new ObservableCollection<IMicroPoint>();
				multiPoint.Rectangles = new ObservableCollection<IRectangle>();
			}
			if (!(shapeType == "path"))
			{
				if (shapeType == "polyline")
				{
					Polyline polyline = Polyline.GetPolyline(shapes);
					DrawShapeHelper.DrawShapes(new List<object> { polyline }, OShapeList, ImageView);
					DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView);
				}
				else
				{
					DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView, displayobj.IsLowQuality);
				}
			}
			else
			{
				ArrowPath arrowPath = Path.GetArrowPath(shapes);
				DrawShapeHelper.DrawShapes(new List<object> { arrowPath }, OShapeList, ImageView);
				DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView);
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		ISevDisplayObject vmDisplayObject = e.OldValue as ISevDisplayObject;
		ISevDisplayObject vmDisplayObject2 = e.NewValue as ISevDisplayObject;
		if (vmDisplayObject != null)
		{
			imageControl.RemoveImageSource();
		}
		imageControl.imageSourceInfo = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.imageSourceInfo = (vmDisplayObject2 as ISevFullPath)?.FullPath;
			imageControl.UpdateImageSource();
		}
	}

	private static void OnKeepLastResultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if (e.NewValue != null)
		{
			bool.TryParse(e.NewValue.ToString(), out imageControl._KeepLastResult);
		}
	}

	private static void OnShowToolsBarValueChaned(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if ((bool)e.NewValue)
		{
			imageControl.ImageView.IsDisplayPixelAuto = true;
		}
		else
		{
			imageControl.ImageView.IsDisplayPixelAuto = false;
		}
	}

	private static void ImageControlNamePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ImageControl imageControl)
		{
			imageControl.IsSubControl = !string.IsNullOrWhiteSpace(e.NewValue?.ToString());
		}
	}

	private static void OnShapeObjectPathSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			imageControl.RemoveShapeList();
		}
		if (newValue != null)
		{
			imageControl.shapeObjectPath = newValue.ToString();
			imageControl.OnPropertyChanged("ShapeObjectPath");
			imageControl.UpdateShapeList();
		}
		else
		{
			imageControl.shapeObjectPath = null;
		}
	}

	private void ShapesConfigCommandExecute(IList list)
	{
		List<Holder> leafNode = GetLeafNode(list);
		ShapeObjectPath = string.Join(";", (leafNode != null) ? (from p in (from p in leafNode
				where p.OutputEnabled
				select p.HolderTarget).OfType<ISevFullPath>()
			select p.FullPath) : null);
	}

	private List<Holder> GetLeafNode(IList list, List<Holder> holders = null)
	{
		if (holders == null)
		{
			holders = new List<Holder>();
		}
		if (list == null)
		{
			return holders;
		}
		foreach (Holder item in list.OfType<Holder>())
		{
			if (item != null)
			{
				if (item.EnumEntrysA.Count == 0)
				{
					holders.Add(item);
				}
				else
				{
					GetLeafNode(item.EnumEntrysA, holders);
				}
			}
		}
		return holders;
	}

	private static void OnShowHistoricalImageListPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if (e.NewValue is bool showHistoricalImageList)
		{
			imageControl._ShowHistoricalImageList = showHistoricalImageList;
		}
	}

	private static void OnHistoricalImagesNumberPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		if (e.NewValue is int historicalImagesNumber)
		{
			imageControl._HistoricalImagesNumber = historicalImagesNumber;
		}
	}

	public ImageControl()
	{
		InitializeComponent();
		HistoricalImageList = new ObservableCollection<ImageListBase>();
		ImageViewBox imageView = ImageView;
		imageView.OnSetImageEnd = (ImageViewBox.SetImageEnd)Delegate.Combine(imageView.OnSetImageEnd, new ImageViewBox.SetImageEnd(ImageView_OnSetImageEnd));
		ImageViewBox imageView2 = ImageView;
		imageView2.OnFreshExtendContent = (ImageViewBox.FreshExtendContent)Delegate.Combine(imageView2.OnFreshExtendContent, new ImageViewBox.FreshExtendContent(ImageView_OnFreshExtendContent));
		Loaded += (object s, RoutedEventArgs e) =>
		{
			CheckImageLayer();
		};
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		SetAutoStrechADefaultValue();
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveImageSource();
		RemoveShapeList();
		RemoveLayerOverlayImageSource();
		RemoveImageListPanel();
		_byte2Image.Clear();
	}

	private void RemoveImageListPanel()
	{
		imageListPanel?.ImageListPanelDispose();
		HistoricalImageList?.Clear();
		imageListPanel = null;
		HistoricalImageList = null;
	}

	protected override void PreInit()
	{
		base.PreInit();
	}

	internal void RemoveShapeList()
	{
		if (IsDesignMode)
		{
			return;
		}
		IList ls = ShapeList;
		if (ls == null)
		{
			return;
		}
		Task.Run(() =>
		{
			foreach (SunEyeVision.XmlParser.Object item in ls.OfType<SunEyeVision.XmlParser.Object>())
			{
				if (item != null)
				{
					item.RemoveOutputFilter();
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
					LogHelper.frontedLog.Info("[ImageControl] UnRegister ShapeObject OK. SunEyeVision.XmlParser.Object[" + ((ISevFullPath)item)?.FullPath + "]");
				}
			}
		});
	}

	internal void UpdateShapeList()
	{
		if (IsDesignMode)
		{
			return;
		}
		IList ls = ShapeList;
		if (ls == null)
		{
			return;
		}
		Task.Run(() =>
		{
			foreach (SunEyeVision.XmlParser.Object item in ls.OfType<SunEyeVision.XmlParser.Object>())
			{
				if (item != null)
				{
					item.SetOutputFilter();
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
					WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item, "ValueChanged", P_ValueChanged);
					LogHelper.frontedLog.Info("[ImageControl] Register ShapeObject OK. SunEyeVision.XmlParser.Object[" + ((ISevFullPath)item)?.FullPath + "]");
				}
			}
		});
	}

	public void UpdateImageSource()
	{
		if (IsDesignMode)
		{
			return;
		}
		string text = ImageSourceInfo;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split('.');
			if (array == null || array.Length < 3)
			{
				return;
			}
			string sub = array[0];
			if (SevSolution.Instance?[sub] is ISevProcedure vmProcedure)
			{
				OwnerProcessID = (vmProcedure as ISevModule).ID;
				WeakEventManager<ISevProcedure, EventArgs>.RemoveHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
				WeakEventManager<ISevProcedure, EventArgs>.AddHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
				LogHelper.frontedLog.Info($"[ImageControl] Register Process [{OwnerProcessID}]");
			}
		}
		if (ImageSource != null)
		{
			SunEyeVision.XmlParser.Object obj = ImageSource as SunEyeVision.XmlParser.Object;
			Task.Run(() =>
			{
				obj?.SetOutputFilter();
			});
			WeakEventManager<ISevDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
			WeakEventManager<ISevDisplayObject, EventArgs>.AddHandler(ImageSource, "ValueChanged", P_ValueChanged);
			LogHelper.frontedLog.Info("[ImageControl] Register ImageSource OK. SunEyeVision.XmlParser.Object[" + (ImageSource as ISevFullPath)?.FullPath + "]");
		}
	}

	public void RemoveImageSource()
	{
		if (IsDesignMode)
		{
			return;
		}
		string text = ImageSourceInfo;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split('.');
			if (array == null || array.Length < 3)
			{
				return;
			}
			string sub = array[0];
			if (SevSolution.Instance?[sub] is ISevProcedure source)
			{
				WeakEventManager<ISevProcedure, EventArgs>.RemoveHandler(source, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
				LogHelper.frontedLog.Info($"[ImageControl] UnRegister Process [{OwnerProcessID}]");
			}
		}
		if (ImageSource != null)
		{
			SunEyeVision.XmlParser.Object obj = ImageSource as SunEyeVision.XmlParser.Object;
			Task.Run(() =>
			{
				obj?.RemoveOutputFilter();
			});
			WeakEventManager<ISevDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
			LogHelper.frontedLog.Info("[ImageControl] UnRegister ImageSource OK. SunEyeVision.XmlParser.Object[" + (ImageSource as ISevFullPath)?.FullPath + "]");
		}
	}

	private void CheckImageLayer()
	{
		foreach (Image checkImage in checkImageList)
		{
			if (!ImageView.CheckImageLayer(checkImage))
			{
				ImageView.AddImageLayer(checkImage);
			}
		}
	}

	public override void CleanBindingInfo()
	{
		base.CleanBindingInfo();
		if (IsDesignMode)
		{
			if (ImageSourceInfo != null)
			{
				ImageSourceInfo = null;
				SetValueToXaml("ImageSourceInfo", null);
			}
			if (ShapeObjectPath != null)
			{
				ShapeObjectPath = null;
				SetValueToXaml("ShapeObjectPath", null);
			}
			if (LayerOverlayInfo1 != null)
			{
				LayerOverlayInfo1 = null;
				SetValueToXaml("LayerOverlayInfo1", null);
			}
			if (LayerOverlayInfo2 != null)
			{
				LayerOverlayInfo2 = null;
				SetValueToXaml("LayerOverlayInfo2", null);
			}
			if (LayerOverlayInfo3 != null)
			{
				LayerOverlayInfo3 = null;
				SetValueToXaml("LayerOverlayInfo3", null);
			}
		}
	}

	private static void OnLayerOverlayInfo1SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		ISevDisplayObject vmDisplayObject = e.OldValue as ISevDisplayObject;
		ISevDisplayObject vmDisplayObject2 = e.NewValue as ISevDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 0);
			}
		}
		imageControl.layerOverlayInfo1 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo1 = (vmDisplayObject2 as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo1))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo1, 0);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo1);
			}
		}
	}

	private static void OnLayerOverlayInfo2SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		ISevDisplayObject vmDisplayObject = e.OldValue as ISevDisplayObject;
		ISevDisplayObject vmDisplayObject2 = e.NewValue as ISevDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 1);
			}
		}
		imageControl.layerOverlayInfo2 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo2 = (vmDisplayObject2 as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo2))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo2, 1);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo2);
			}
		}
	}

	private static void OnLayerOverlayInfo3SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl imageControl = (ImageControl)d;
		ISevDisplayObject vmDisplayObject = e.OldValue as ISevDisplayObject;
		ISevDisplayObject vmDisplayObject2 = e.NewValue as ISevDisplayObject;
		if (vmDisplayObject != null)
		{
			string text = (vmDisplayObject as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(text))
			{
				imageControl.RemoveLayerOverlayImageSource(text);
				imageControl.RemoveCheckImage(text, 2);
			}
		}
		imageControl.layerOverlayInfo3 = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.layerOverlayInfo3 = (vmDisplayObject2 as ISevFullPath)?.FullPath;
			if (!string.IsNullOrWhiteSpace(imageControl.layerOverlayInfo3))
			{
				imageControl.AddCheckImage(imageControl.layerOverlayInfo3, 2);
				imageControl.UpdateLayerOverlayImageSource(imageControl.layerOverlayInfo3);
			}
		}
	}

	private bool LayerOverlayInfoCheck(string value, string propertyName)
	{
		if (IsDesignMode)
		{
			if (string.IsNullOrWhiteSpace(ImageSourceInfo) && !string.IsNullOrWhiteSpace(value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
				return false;
			}
			if (checkImageList.Any((Image a) => a.Uid == value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
				return false;
			}
			string[] array = ImageSourceInfo?.Split('.');
			string[] array2 = value?.Split('.');
			if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
				return false;
			}
		}
		return true;
	}

	internal override bool ValidationPropertyValue(string propertyName, string propertyValue)
	{
		if (propertyName == "LayerOverlayInfo1" || propertyName == "LayerOverlayInfo2" || propertyName == "LayerOverlayInfo3")
		{
			return LayerOverlayInfoCheck(propertyValue, propertyName);
		}
		return true;
	}

	public void AddCheckImage(string strCheckImageName, int inputIndex)
	{
		int num = 0;
		byte b = 0;
		int count = checkImageList.Count;
		if (count < 3)
		{
			TransparencyData transparencyData = imageTransparencyList[inputIndex];
			num = transparencyData.ZIndex;
			b = transparencyData.ImageTransparency;
			transparencyData.IsUsed = true;
			transparencyData.key = strCheckImageName;
			Image image = new Image();
			image.Uid = strCheckImageName;
			image.MouseLeftButtonDown += checkImage_PreviewMouseLeftButtonDown;
			image.MouseLeftButtonUp += checkImage_PreviewMouseLeftButtonUp;
			image.MouseEnter += checkImage_MouseEnter;
			image.MouseMove += checkImage_MouseMove;
			image.MouseWheel += checkImage_MouseWheel;
			image.IsHitTestVisible = false;
			image.Focusable = true;
			image.SetValue(RenderOptions.BitmapScalingModeProperty, BitmapScalingMode.NearestNeighbor);
			ImageView.AddImageLayer(image);
			Panel.SetZIndex(image, num);
			checkImageList.Add(image);
		}
	}

	public void RemoveCheckImage(string strCheckImageName, int inputIndex)
	{
		Image image = checkImageList.FirstOrDefault((Image p) => p.Uid == strCheckImageName);
		if (image != null)
		{
			image.MouseLeftButtonDown -= checkImage_PreviewMouseLeftButtonDown;
			image.MouseLeftButtonUp -= checkImage_PreviewMouseLeftButtonUp;
			image.MouseEnter -= checkImage_MouseEnter;
			image.MouseMove -= checkImage_MouseMove;
			image.MouseWheel -= checkImage_MouseWheel;
			checkImageList.Remove(image);
			ImageView.RemoveImageLayer(image);
			TransparencyData transparencyData = imageTransparencyList[inputIndex];
			if (transparencyData != null)
			{
				transparencyData.key = null;
				transparencyData.IsUsed = false;
			}
			image = null;
		}
	}

	public void UpdateCheckImages(string iVmFullPath, ImageData imageData)
	{
		byte transparency = 0;
		int num = (int)ImageView.GetImageViewWidth();
		int num2 = (int)ImageView.GetImageViewHeight();
		if (num == 0 || num2 == 0)
		{
			return;
		}
		Image image = checkImageList.FirstOrDefault((Image f) => f.Uid == iVmFullPath);
		if (image != null && imageData != null)
		{
			TransparencyData transparencyData = imageTransparencyList.FirstOrDefault((TransparencyData p) => p.key == image.Uid);
			if (transparencyData != null)
			{
				transparency = transparencyData.ImageTransparency;
			}
			_byte2Image.Clear();
			image.Source = _byte2Image.BuiltBgraImageSource(imageData, num, num2, transparency);
		}
	}

	public void ClearImageLayer()
	{
		foreach (Image checkImage in checkImageList)
		{
			ImageView.RemoveImageLayer(checkImage);
		}
		checkImageList.Clear();
		foreach (TransparencyData imageTransparency in imageTransparencyList)
		{
			imageTransparency.key = null;
			imageTransparency.IsUsed = false;
		}
	}

	private void UpdateLayerOverlayImageSource()
	{
		if (!IsDesignMode)
		{
			UpdateLayerOverlayImageSource(LayerOverlayInfo1);
			UpdateLayerOverlayImageSource(LayerOverlayInfo2);
			UpdateLayerOverlayImageSource(LayerOverlayInfo3);
		}
	}

	private void RemoveLayerOverlayImageSource()
	{
		if (!IsDesignMode)
		{
			RemoveLayerOverlayImageSource(LayerOverlayInfo1);
			RemoveLayerOverlayImageSource(LayerOverlayInfo2);
			RemoveLayerOverlayImageSource(LayerOverlayInfo3);
		}
	}

	private void UpdateLayerOverlayImageSource(string Name)
	{
		if (IsDesignMode || string.IsNullOrEmpty(Name))
		{
			return;
		}
		Task.Run(() =>
		{
			if (SevSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
			{
				obj.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj, "ValueChanged", P_ValueChanged);
				LogHelper.frontedLog.Info("[ImageControl] Register LayerOverlay ImageSource OK. SunEyeVision.XmlParser.Object[" + ((ISevFullPath)obj)?.FullPath + "]");
			}
		});
	}

	private void RemoveLayerOverlayImageSource(string Name)
	{
		if (IsDesignMode || string.IsNullOrEmpty(Name))
		{
			return;
		}
		Task.Run(() =>
		{
			if (SevSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
			{
				obj.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
				LogHelper.frontedLog.Info("[ImageControl] UnRegister ImageSource OK. SunEyeVision.XmlParser.Object[" + ((ISevFullPath)obj)?.FullPath + "]");
			}
		});
	}

	private void checkImage_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseMove(object sender, MouseEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void checkImage_MouseEnter(object sender, MouseEventArgs e)
	{
		ImageView.SourceImage.RaiseEvent(e);
	}

	private void BtnToolZoomOut_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Enlarge();
	}

	private void BtnToolZoomIn_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Shrink();
	}

	private void BtnToolRegionScale_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Init();
	}

	private void BtnToolFullScreen_Click(object sender, RoutedEventArgs e)
	{
		FullScreen instance = FullScreen.Instance;
		instance.DataContext = imageControlGrid.DataContext;
		imageControlGrid.Children.Remove(ImageView);
		imageControlGrid.Children.Remove(rectangleVertical);
		imageControlGrid.Children.Remove(rectangleHorizontal);
		if (IsSubControl)
		{
			imageControlGrid.Children.Remove(tbControlName);
			imageControlGrid.Children.Remove(btnToolBox);
			imageControlGrid.Children.Remove(popupTools);
		}
		else
		{
			imageControlGrid.Children.Remove(uniformGridTools);
		}
		instance.SetChild(ImageView);
		instance.SetChild(rectangleVertical);
		instance.SetChild(rectangleHorizontal);
		instance.ShowDialog();
		instance.RemoveChild();
		instance.DataContext = null;
		imageControlGrid.Children.Add(ImageView);
		imageControlGrid.Children.Add(rectangleVertical);
		imageControlGrid.Children.Add(rectangleHorizontal);
		if (IsSubControl)
		{
			imageControlGrid.Children.Add(tbControlName);
			imageControlGrid.Children.Add(btnToolBox);
			imageControlGrid.Children.Add(popupTools);
		}
		else
		{
			imageControlGrid.Children.Add(uniformGridTools);
		}
	}

	private void BtnToolLock_Click(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton)
		{
			DragAndTransformEanble = toggleButton.IsChecked != true;
		}
	}

	private void Tb_MouseEnter(object sender, MouseEventArgs e)
	{
		if (!((tbControlName.Parent as Grid)?.Parent is FullScreen))
		{
			popupTools.IsOpen = false;
			popupTools.IsOpen = true;
		}
	}

}
