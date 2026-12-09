using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Xml.Serialization;
using SunEyeVision.Data;
using SunEyeVision.Data.ShapeDefine;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.FrontendUI.WPF.Convert;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.PcUi.Controls;
using SunEyeVision.PcUi.ImageView;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.BaseControls;
using SunEyeVision.BaseControls.Base.ImageView.Shape;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.RenderInterface;
using SunEyeVision.Controls.Wpf.DataForUI;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class ImageControl2 : BaseControl, IComponentConnector
{
	public int _imageIndex;

	public const string CValueType = "image";

	private uint _executeCount;

	private object _imagedata = null;

	private bool _isImageArrived = false;

	private List<object> _tempShapeStore = new List<object>();

	private List<object> _toShowShapeStore = new List<object>();

	private readonly object _Lock = new object();

	public static readonly DependencyProperty ShowCrossProperty = DependencyProperty.Register("ShowCross", typeof(bool), typeof(ImageControl2), new PropertyMetadata(false));

	public static readonly DependencyProperty CrossBrushProperty = DependencyProperty.Register("CrossBrush", typeof(Brush), typeof(ImageControl2), new PropertyMetadata((object)null));

	public static readonly DependencyProperty CrossThicknessProperty = DependencyProperty.Register("CrossThickness", typeof(double), typeof(ImageControl2), new PropertyMetadata(0.0));

	public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.Register("HorizontalOffset", typeof(double), typeof(ImageControl2), new PropertyMetadata(0.0));

	public static readonly DependencyProperty VerticalOffsetProperty = DependencyProperty.Register("VerticalOffset", typeof(double), typeof(ImageControl2), new PropertyMetadata(0.0));

	public static readonly DependencyProperty ImageControlNameProperty = DependencyProperty.Register("ImageControlName", typeof(string), typeof(ImageControl2), new PropertyMetadata((object)null));

	private object imageDataSource;

	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ISevDisplayObject), typeof(ImageControl2), new PropertyMetadata(null, OnImageSourceChanged));

	private string imageSourceInfo;

	public static readonly DependencyProperty DragAndTransformEanbleProperty = DependencyProperty.Register("DragAndTransformEanble", typeof(bool), typeof(ImageControl2), new PropertyMetadata(true));

	private ObservableCollection<object> oshapeList = new ObservableCollection<object>();

	private string shapeObjectPath;

	private string tempShapeObjectPath;

	private IList shapeList;

	private IList shapeSourceList;

	private string _shapeBindingPath = string.Empty;

	private ShapeEditorType _ShapeBindingPathString = new ShapeEditorType();

	private DelegateCommand<IList> shapesConfigCommand = null;

	private const int IMAGE_DEFAULT_WIDTH = 920;

	private const int IMAGE_DEFAULT_HEIGHT = 517;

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

	private ConcurrentDictionary<string, object> tempCheckImages = new ConcurrentDictionary<string, object>();

	private uint executeCount;

	private uint bufferExecuteCount;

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

	public bool ShowCross
	{
		get
		{
			return (bool)GetValue(ShowCrossProperty);
		}
		set
		{
			SetValue(ShowCrossProperty, value);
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

	[TypeConverter(typeof(CrossWidthConverter))]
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

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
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
			imageSourceInfo = value;
			if (!string.IsNullOrEmpty(imageSourceInfo))
			{
				try
				{
					ImageSource = SevSolution.Instance?[imageSourceInfo] as SunEyeVision.XmlParser.Object;
					if (ImageSource == null)
					{
						LogHelper.frontedLog.Error((object)("Get ImageSource NG. SevSolution.Instance?[\"" + imageSourceInfo + "\"] == null "));
					}
					else
					{
						LogHelper.frontedLog.Info((object)("Get ImageSource OK. SevSolution.Instance?[\"" + imageSourceInfo + "\"] OK."));
					}
					return;
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.ErrorFormat("SevSolution.Instance?[{0}]_NG" + imageSourceInfo, Array.Empty<object>());
					LogHelper.frontedLog.Error((object)ex);
					ImageSource = null;
					return;
				}
			}
			ImageSource = null;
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

	public ObservableCollection<object> OShapeList => oshapeList;

	[Browsable(false)]
	public string ShapeObjectPath
	{
		get
		{
			return shapeObjectPath;
		}
		set
		{
			string text = shapeObjectPath;
			if (value != shapeObjectPath)
			{
				shapeObjectPath = value;
				SetValueToXaml("ShapeObjectPath", shapeObjectPath);
			}
			if (text != null)
			{
				RemoveShapeList();
			}
			if (value != null)
			{
				UpdateShapeList();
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				return new List<object>();
			}
		}
	}

	[Browsable(false)]
	public IList ShapeSourceList
	{
		get
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return null;
			}
			string[] array = BindingPath?.Split('.');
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
			if (ls.Count > 0)
			{
				List<Holder> leafNode = GetLeafNode(shapeSourceList);
				leafNode.Where((Holder p) => ls.Contains(p.HolderTarget)).ToList().ForEach((Holder p) =>
				{
					p.OutputEnabled = true;
				});
			}
			return shapeSourceList;
		}
	}

	[Browsable(false)]
	public string ShapeBindingPath
	{
		get
		{
			return _shapeBindingPath;
		}
		set
		{
			_shapeBindingPath = value;
		}
	}

	[XmlIgnore]
	[Editor(typeof(ShapeBindingPathEditor), typeof(string))]
	public virtual ShapeEditorType ShapeBindingPathString
	{
		get
		{
			return _ShapeBindingPathString;
		}
		set
		{
			_ShapeBindingPathString = value;
			if (!string.IsNullOrWhiteSpace(_ShapeBindingPathString.BindingPathString))
			{
			}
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				return new List<object>();
			}
		}
	}

	public ICommand ShapesConfigCommand => (ICommand)(shapesConfigCommand ?? (shapesConfigCommand = new DelegateCommand<IList>((Action<IList>)ShapesConfigCommandExecute)));

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo1
	{
		get
		{
			return layerOverlayInfo1;
		}
		set
		{
			if (!(layerOverlayInfo1 != value))
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(BindingPath) && !string.IsNullOrWhiteSpace(value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
				return;
			}
			if (checkImageList.Any((Image a) => a.Uid == value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string[] array = BindingPath?.Split('.');
			string[] array2 = value?.Split('.');
			if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string text = layerOverlayInfo1;
			if (!string.IsNullOrWhiteSpace(text))
			{
				RemoveCheckImage(text, 0);
			}
			layerOverlayInfo1 = value;
			if (!string.IsNullOrWhiteSpace(value))
			{
				AddCheckImage(value, 0);
				UpdateLayerOverlayImageSource(layerOverlayInfo1);
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo2
	{
		get
		{
			return layerOverlayInfo2;
		}
		set
		{
			if (!(layerOverlayInfo2 != value))
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(BindingPath) && !string.IsNullOrWhiteSpace(value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
				return;
			}
			if (checkImageList.Any((Image a) => a.Uid == value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string[] array = BindingPath?.Split('.');
			string[] array2 = value?.Split('.');
			if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string text = layerOverlayInfo2;
			if (!string.IsNullOrWhiteSpace(text))
			{
				RemoveCheckImage(text, 1);
			}
			layerOverlayInfo2 = value;
			if (!string.IsNullOrWhiteSpace(value))
			{
				AddCheckImage(value, 1);
				UpdateLayerOverlayImageSource(layerOverlayInfo2);
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public string LayerOverlayInfo3
	{
		get
		{
			return layerOverlayInfo3;
		}
		set
		{
			if (!(layerOverlayInfo3 != value))
			{
				return;
			}
			if (string.IsNullOrWhiteSpace(BindingPath) && !string.IsNullOrWhiteSpace(value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
				return;
			}
			if (checkImageList.Any((Image a) => a.Uid == value))
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string[] array = BindingPath?.Split('.');
			string[] array2 = value?.Split('.');
			if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
				return;
			}
			string text = layerOverlayInfo3;
			if (!string.IsNullOrWhiteSpace(text))
			{
				RemoveCheckImage(text, 2);
			}
			layerOverlayInfo3 = value;
			if (!string.IsNullOrWhiteSpace(value))
			{
				AddCheckImage(value, 2);
				UpdateLayerOverlayImageSource(layerOverlayInfo3);
			}
		}
	}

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

	public uint SpareExecuteCount { get; set; }

	public ImageControl2()
	{
		InitializeComponent();
		ValueType = "image";
		ImageViewBox imageView = ImageView;
		imageView.OnSetImageEnd = (ImageViewBox.SetImageEnd)Delegate.Combine(imageView.OnSetImageEnd, new ImageViewBox.SetImageEnd(ImageView_OnSetImageEnd));
		Loaded += (object s, RoutedEventArgs e) =>
		{
			CheckImageLayer();
		};
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveImageSource();
		RemoveShapeList();
		RemoveLayerOverlayImageSource();
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[17]
		{
			"Margin", "BindingPath", "BindingPathString", "Size", "Background", "BorderBrush", "GraphicsBinding", "FitSize", "ShowCross", "CrossThickness",
			"CrossBrush", "HorizontalOffset", "VerticalOffset", "ShapeBindingPathString", "LayerOverlayInfo1", "LayerOverlayInfo2", "LayerOverlayInfo3"
		};
	}

	internal void RemoveShapeList()
	{
		IList source = ShapeList;
		foreach (SunEyeVision.XmlParser.Object item in source.OfType<SunEyeVision.XmlParser.Object>())
		{
			if (item != null)
			{
				item.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
			}
		}
	}

	internal void UpdateShapeList()
	{
		IList source = ShapeList;
		foreach (SunEyeVision.XmlParser.Object item in source.OfType<SunEyeVision.XmlParser.Object>())
		{
			if (item != null)
			{
				item.SetOutputFilter();
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(item, "ValueChanged", P_ValueChanged);
				WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(item, "ValueChanged", P_ValueChanged);
			}
		}
	}

	public void UpdateImageSource()
	{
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
				LogHelper.frontedLog.Info((object)$"ImageControl2 Binding Process [{OwnerProcessID}]");
				WeakEventManager<ISevProcedure, EventArgs>.RemoveHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
				WeakEventManager<ISevProcedure, EventArgs>.AddHandler(vmProcedure, "AsyncWorkStatusCallBack", OnPreduceResultCallBackArrived);
			}
		}
		if (ImageSource != null)
		{
			(ImageSource as SunEyeVision.XmlParser.Object)?.SetOutputFilter();
			WeakEventManager<ISevDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
			WeakEventManager<ISevDisplayObject, EventArgs>.AddHandler(ImageSource, "ValueChanged", P_ValueChanged);
			LogHelper.frontedLog.Info((object)("Register ImageSource OK. SunEyeVision.XmlParser.Object[" + (ImageSource as SunEyeVision.XmlParser.Object)?.FullName + "]"));
		}
	}

	public void RemoveImageSource()
	{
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
			}
		}
		if (ImageSource != null)
		{
			(ImageSource as SunEyeVision.XmlParser.Object)?.RemoveOutputFilter();
			WeakEventManager<ISevDisplayObject, EventArgs>.RemoveHandler(ImageSource, "ValueChanged", P_ValueChanged);
		}
	}

	private void ResetTempSources()
	{
		_isImageArrived = false;
		_imagedata = null;
		_tempShapeStore.Clear();
		tempCheckImages.Clear();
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

	public void ClearShapesE()
	{
		OShapeList.Clear();
	}

	private static void OnImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageControl2 imageControl = (ImageControl2)d;
		ISevDisplayObject vmDisplayObject = e.OldValue as ISevDisplayObject;
		ISevDisplayObject vmDisplayObject2 = e.NewValue as ISevDisplayObject;
		if (vmDisplayObject != null)
		{
			imageControl.RemoveImageSource();
		}
		imageControl.imageSourceInfo = null;
		if (vmDisplayObject2 != null)
		{
			imageControl.imageSourceInfo = (vmDisplayObject2 as ISevFullPath).FullPath;
			imageControl.UpdateImageSource();
		}
	}

	private void ShapesConfigCommandExecute(IList list)
	{
		List<Holder> leafNode = GetLeafNode(list);
		ShapeObjectPath = string.Join(";", from p in (from p in leafNode
				where p.OutputEnabled
				select p.HolderTarget).OfType<ISevFullPath>()
			select p.FullPath);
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
			if (item.EnumEntrysA.Count == 0)
			{
				holders.Add(item);
			}
			else
			{
				GetLeafNode(item.EnumEntrysA, holders);
			}
		}
		return holders;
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
		UpdateLayerOverlayImageSource(LayerOverlayInfo1);
		UpdateLayerOverlayImageSource(LayerOverlayInfo2);
		UpdateLayerOverlayImageSource(LayerOverlayInfo3);
	}

	private void RemoveLayerOverlayImageSource()
	{
		RemoveLayerOverlayImageSource(LayerOverlayInfo1);
		RemoveLayerOverlayImageSource(LayerOverlayInfo2);
		RemoveLayerOverlayImageSource(LayerOverlayInfo3);
	}

	private void UpdateLayerOverlayImageSource(string Name)
	{
		if (!string.IsNullOrEmpty(Name) && SevSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
		{
			obj.SetOutputFilter();
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.AddHandler(obj, "ValueChanged", P_ValueChanged);
		}
	}

	private void RemoveLayerOverlayImageSource(string Name)
	{
		if (!string.IsNullOrEmpty(Name) && SevSolution.Instance?[Name] is SunEyeVision.XmlParser.Object obj)
		{
			obj.RemoveOutputFilter();
			WeakEventManager<SunEyeVision.XmlParser.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", P_ValueChanged);
		}
	}

	private void DisplayObject_OnLayerOverlay(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		string text = (sender as ISevFullPath)?.FullPath;
		if (!string.IsNullOrWhiteSpace(text) && e is ValueEventArgs e2)
		{
			if (_executeCount != e2.ExecuteCount)
			{
				_executeCount = e2.ExecuteCount;
				ResetTempSources();
			}
			if ((e2.ValueType == "image" || e2.ValueType == "pixelinfoimage") && !tempCheckImages.ContainsKey(text))
			{
				tempCheckImages.TryAdd(text, e2.Value);
			}
		}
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

	private void BtnToolRegionScale_Click(object sender, RoutedEventArgs e)
	{
		ImageView.Init();
	}

	private void BtnToolFullScreen_Click(object sender, RoutedEventArgs e)
	{
		FullScreen fullScreen = new FullScreen();
		fullScreen.DataContext = imageControlGrid.DataContext;
		imageControlGrid.Children.Remove(ImageView);
		imageControlGrid.Children.Remove(rectangleVertical);
		imageControlGrid.Children.Remove(rectangleHorizontal);
		imageControlGrid.Children.Remove(tb);
		imageControlGrid.Children.Remove(btnToolBox);
		imageControlGrid.Children.Remove(popupTools);
		fullScreen.SetChild(ImageView);
		fullScreen.SetChild(rectangleVertical);
		fullScreen.SetChild(rectangleHorizontal);
		fullScreen.SetChild(tb);
		fullScreen.ShowDialog();
		fullScreen.RemoveChild();
		fullScreen.DataContext = null;
		imageControlGrid.Children.Add(ImageView);
		imageControlGrid.Children.Add(rectangleVertical);
		imageControlGrid.Children.Add(rectangleHorizontal);
		imageControlGrid.Children.Add(tb);
		imageControlGrid.Children.Add(btnToolBox);
		imageControlGrid.Children.Add(popupTools);
	}

	private void Tb_MouseEnter(object sender, MouseEventArgs e)
	{
		if (!((tb.Parent as Grid)?.Parent is FullScreen))
		{
			popupTools.IsOpen = false;
			popupTools.IsOpen = true;
		}
	}

	private void BtnToolLock_Click(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton)
		{
			DragAndTransformEanble = toggleButton.IsChecked != true;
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
					Dispatcher.Invoke(() =>
					{
						ImageDataSource = image;
					}, DispatcherPriority.Background);
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)("渲染异常：" + ex.Message + ex.StackTrace));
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
			UpdateShapesWithCallBackData();
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)("渲染异常：" + ex.Message + ex.StackTrace));
		}
		finally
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
	}

	private void UpdateShapesWithCallBackData(ConcurrentDictionary<object, object> shapeStore = null, ConcurrentDictionary<string, ImageData> imageStore = null)
	{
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			finally
			{
				textShapeList = null;
			}
		}
		UpdateCheckImages(imageStore);
	}

	public void UpdateCheckImages(ConcurrentDictionary<string, ImageData> imageStore = null)
	{
		ConcurrentDictionary<string, ImageData> concurrentDictionary = imageStore ?? displayImageStore;
		byte transparency = 0;
		int num = (int)ImageView.GetImageViewWidth();
		int num2 = (int)ImageView.GetImageViewHeight();
		if (num == 0)
		{
			num = 920;
		}
		if (num2 == 0)
		{
			num2 = 517;
		}
		foreach (Image checkImage in checkImageList)
		{
			ImageData imageData = null;
			if (LayerOverlayInfo1 == checkImage.Uid)
			{
				if (concurrentDictionary.Keys.Contains(LayerOverlayInfo1))
				{
					imageData = concurrentDictionary[LayerOverlayInfo1];
				}
			}
			else if (LayerOverlayInfo2 == checkImage.Uid)
			{
				if (concurrentDictionary.Keys.Contains(LayerOverlayInfo2))
				{
					imageData = concurrentDictionary[LayerOverlayInfo2];
				}
			}
			else if (LayerOverlayInfo3 == checkImage.Uid && concurrentDictionary.Keys.Contains(LayerOverlayInfo3))
			{
				imageData = concurrentDictionary[LayerOverlayInfo3];
			}
			if (imageData != null)
			{
				TransparencyData transparencyData = imageTransparencyList.FirstOrDefault((TransparencyData p) => p.key == checkImage.Uid);
				if (transparencyData != null)
				{
					transparency = transparencyData.ImageTransparency;
				}
				_byte2Image.Clear();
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
				if (shapeType == "polygon")
				{
					int num = 0;
					{
						foreach (object shape in shapes)
						{
							SunEyeVision.Data.ShapeDefine.Polygon polygon = shape as SunEyeVision.Data.ShapeDefine.Polygon;
							SunEyeVision.Data.ShapeDefine.Polygon polygon2 = new SunEyeVision.Data.ShapeDefine.Polygon();
							polygon2.Opacity = polygon.Opacity;
							polygon2.Color = polygon.Color;
							polygon2.FillColor = polygon.FillColor;
							polygon2.StrokeThickness = polygon.StrokeThickness;
							polygon2.Tips = polygon.Tips;
							if (polygon.PointNum <= 2 || polygon.PointXArray == null || polygon.PointYArray == null)
							{
								continue;
							}
							for (int num2 = 0; num2 < polygon.PointNum; num2++)
							{
								if (num < polygon.PointXArray.Length && num < polygon.PointYArray.Length)
								{
									double x = double.Parse(polygon.PointXArray.GetValue(num).ToString());
									double y = double.Parse(polygon.PointYArray.GetValue(num).ToString());
									polygon2.PolygonPoints.Add(new System.Windows.Point(x, y));
									num++;
								}
							}
							OShapeList.Add(polygon2);
						}
						return;
					}
				}
				DrawShapeHelper.DrawShapes(shapes, OShapeList, ImageView, displayobj.IsLowQuality);
			}
			else
			{
				if (shapes == null || shapes.Count <= 0)
				{
					return;
				}
				ArrowPath arrowPath = Path.GetArrowPath(shapes);
				OShapeList.Add(arrowPath);
				{
					foreach (object shape2 in shapes)
					{
						OShapeList.Add(shape2);
					}
					return;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}
}
