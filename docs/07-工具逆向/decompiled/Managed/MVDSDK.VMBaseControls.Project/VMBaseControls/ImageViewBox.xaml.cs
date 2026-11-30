using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Apps.BaseData;
using Apps.Data;
using Apps.Data.Common;
using Apps.Localization;
using Apps.UIHelper.Extern;
using Microsoft.Win32;
using Mvvm.Commands;
using VM.Controls;
using VMBaseControls.Base.ImageView;
using VMControls.RenderInterface;

namespace VMBaseControls;

public partial class ImageViewBox : Control, INotifyPropertyChanged, IImageViewBox, IComponentConnector, IStyleConnector
{
	public delegate void ControlAlert(object sender, string msg);

	public delegate void SetImageEnd(object sender, string msg);

	public const double PixelOffSet = 0.5;

	public static readonly DependencyProperty ROIHitTestVisibleProperty = DependencyProperty.Register("ROIHitTestVisible", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(true));

	public static readonly DependencyProperty ROIVisibleProperty = DependencyProperty.Register("ROIVisible", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(true, OnROIVisibleChanged));

	public static readonly DependencyProperty ROIListProperty = DependencyProperty.Register("ROIList", typeof(ObservableCollection<IROI>), typeof(ImageViewBox), new PropertyMetadata(null, OnRoiListChanged));

	public static readonly DependencyProperty IsStateForDrawROIProperty = DependencyProperty.Register("IsStateForDrawROI", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(false, OnIsStateForDrawROIChanged));

	public static readonly DependencyProperty DrawROITypeProperty = DependencyProperty.Register("DrawROIType", typeof(Type), typeof(ImageViewBox), new PropertyMetadata(null, OnDrawROITypeChanged));

	public static readonly DependencyProperty ShapeListProperty = DependencyProperty.Register("ShapeList", typeof(IList), typeof(ImageViewBox), new PropertyMetadata(null));

	public static readonly DependencyProperty GriddingGeometryProperty = DependencyProperty.Register("GriddingGeometry", typeof(GeometryGroup), typeof(ImageViewBox), new PropertyMetadata(null));

	public static readonly DependencyProperty GriddingVisibilityProperty = DependencyProperty.Register("GriddingVisibility", typeof(Visibility), typeof(ImageViewBox), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty IsDisplayPixelAutoProperty = DependencyProperty.Register("IsDisplayPixelAuto", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(true));

	public static readonly DependencyProperty PixelXProperty = DependencyProperty.Register("PixelX", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty PixelYProperty = DependencyProperty.Register("PixelY", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty PixelRProperty = DependencyProperty.Register("PixelR", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty PixelGProperty = DependencyProperty.Register("PixelG", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty PixelBProperty = DependencyProperty.Register("PixelB", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty PixelInfoProperty = DependencyProperty.Register("PixelInfo", typeof(string), typeof(ImageViewBox), new PropertyMetadata(null));

	public static readonly DependencyProperty PixelInfoLabelProperty = DependencyProperty.Register("PixelInfoLabel", typeof(string), typeof(ImageViewBox), new PropertyMetadata(null));

	public static readonly DependencyProperty ImageNameProperty = DependencyProperty.Register("ImageName", typeof(string), typeof(ImageViewBox), new PropertyMetadata(null));

	public static readonly DependencyProperty ImageSourceWidthProperty = DependencyProperty.Register("ImageSourceWidth", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0, OnImageSourceWidthChanged));

	public static readonly DependencyProperty ImageSourceHeightProperty = DependencyProperty.Register("ImageSourceHeight", typeof(int), typeof(ImageViewBox), new PropertyMetadata(0));

	public static readonly DependencyProperty ImageScaleProperty = DependencyProperty.Register("ImageScale", typeof(double), typeof(ImageViewBox), new PropertyMetadata(1.0, OnImageScaleChanged));

	public static readonly DependencyProperty ImageOffSetXProperty = DependencyProperty.Register("ImageOffSetX", typeof(double), typeof(ImageViewBox), new PropertyMetadata(0.0));

	public static readonly DependencyProperty ImageOffSetYProperty = DependencyProperty.Register("ImageOffSetY", typeof(double), typeof(ImageViewBox), new PropertyMetadata(0.0));

	public static readonly DependencyProperty ImageDataSourceProperty = DependencyProperty.Register("ImageDataSource", typeof(IImageData), typeof(ImageViewBox), new PropertyMetadata(null, ImageSourceChanged));

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(ImageSource), typeof(ImageViewBox), new PropertyMetadata(null, SourceChanged));

	public static readonly DependencyProperty ImageResizableProperty = DependencyProperty.Register("ImageResizable", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(true));

	private Grid mainGrid;

	private Canvas mapcanvas;

	private Viewbox viewbox;

	private TransformGroup TG;

	private System.Windows.Controls.Image sImage;

	private System.Windows.Controls.Image pointsImage;

	private Canvas above;

	private Canvas ExtenAbove;

	private ROIItemsPage mROIView;

	private Grid ImageLayers;

	private ScaleTransform srf;

	private ImageBrush background;

	private double gridWidth;

	private Byte2ImageSource _byte2Image = new Byte2ImageSource();

	private int curImageX = -1;

	private int curImageY = -1;

	private System.Windows.Point curPoint;

	private System.Windows.Point offset = new System.Windows.Point(0.0, 0.0);

	private const double MinScale = 0.3;

	private const double step = 0.5;

	private bool _enableZoomIn = true;

	private bool _enableZoomOut = true;

	private bool isDragging;

	private System.Windows.Point mouseOffset;

	private double theTop;

	private double theLeft;

	private int _OffSetXPixel;

	private int _OffSetYPixel;

	private int _ClipXPixel;

	private int _ClipYPixel;

	private Thickness imageMargin;

	private bool needFlash;

	private ICommand _SaveOriginalImageCommand;

	private ICommand _SaveRenderImageCommand;

	private double _imageViewWidth;

	private double _imageViewHeight;

	private System.Windows.Point MouseRightButtonDownPoint;

	private ICommand _DeleteRoiCommand;

	private ICommand _CopyRoiCommand;

	public List<IROI> PastList = new List<IROI>();

	private ICommand _PasteRoiCommand;

	private bool _IsMulRolModule;

	private ICommand _RoiEnableCommand;

	public static readonly DependencyProperty IsMenuVisibleProperty = DependencyProperty.Register("IsMenuVisible", typeof(bool), typeof(ImageViewBox), new PropertyMetadata(true));

	public static readonly DependencyProperty RoiTagProperty = DependencyProperty.Register("RoiTag", typeof(ROIUseType), typeof(ImageViewBox), new PropertyMetadata(ROIUseType.Other));

	private bool needRefreshShapes;

	public ControlAlert OnControlAlert { get; set; }

	public SetImageEnd OnSetImageEnd { get; set; }

	public static double ImageDesignWidth => 500.0;

	public object Viewbox => viewbox;

	public object MapCanvas => mapcanvas;

	public object SourceImage => sImage;

	public object ScaleTransform => srf;

	public double OnePixelWidth
	{
		get
		{
			if (sImage.Source != null)
			{
				return viewbox.ActualWidth * ImageScale / (double)ImageSourceWidth;
			}
			return 0.0;
		}
	}

	public bool ROIHitTestVisible
	{
		get
		{
			return (bool)GetValue(ROIHitTestVisibleProperty);
		}
		set
		{
			SetValue(ROIHitTestVisibleProperty, value);
		}
	}

	public bool ROIVisible
	{
		get
		{
			return (bool)GetValue(ROIVisibleProperty);
		}
		set
		{
			SetValue(ROIVisibleProperty, value);
		}
	}

	public ObservableCollection<IROI> ROIList
	{
		get
		{
			return (ObservableCollection<IROI>)GetValue(ROIListProperty);
		}
		set
		{
			SetValue(ROIListProperty, value);
		}
	}

	public bool IsStateForDrawROI
	{
		get
		{
			return (bool)GetValue(IsStateForDrawROIProperty);
		}
		set
		{
			SetValue(IsStateForDrawROIProperty, value);
		}
	}

	public Type DrawROIType
	{
		get
		{
			return (Type)GetValue(DrawROITypeProperty);
		}
		set
		{
			SetValue(DrawROITypeProperty, value);
		}
	}

	public IList ShapeList
	{
		get
		{
			return (IList)GetValue(ShapeListProperty);
		}
		set
		{
			SetValue(ShapeListProperty, value);
		}
	}

	public GeometryGroup GriddingGeometry
	{
		get
		{
			return (GeometryGroup)GetValue(GriddingGeometryProperty);
		}
		set
		{
			SetValue(GriddingGeometryProperty, value);
		}
	}

	public Visibility GriddingVisibility
	{
		get
		{
			return (Visibility)GetValue(GriddingVisibilityProperty);
		}
		set
		{
			SetValue(GriddingVisibilityProperty, value);
		}
	}

	public bool IsDisplayPixelAuto
	{
		get
		{
			return (bool)GetValue(IsDisplayPixelAutoProperty);
		}
		set
		{
			SetValue(IsDisplayPixelAutoProperty, value);
		}
	}

	public int PixelX
	{
		get
		{
			return (int)GetValue(PixelXProperty);
		}
		set
		{
			SetValue(PixelXProperty, value);
		}
	}

	public int PixelY
	{
		get
		{
			return (int)GetValue(PixelYProperty);
		}
		set
		{
			SetValue(PixelYProperty, value);
		}
	}

	public int PixelR
	{
		get
		{
			return (int)GetValue(PixelRProperty);
		}
		set
		{
			SetValue(PixelRProperty, value);
		}
	}

	public int PixelG
	{
		get
		{
			return (int)GetValue(PixelGProperty);
		}
		set
		{
			SetValue(PixelGProperty, value);
		}
	}

	public int PixelB
	{
		get
		{
			return (int)GetValue(PixelBProperty);
		}
		set
		{
			SetValue(PixelBProperty, value);
		}
	}

	public string PixelInfo
	{
		get
		{
			return (string)GetValue(PixelInfoProperty);
		}
		set
		{
			SetValue(PixelInfoProperty, value);
		}
	}

	public string PixelInfoLabel
	{
		get
		{
			return (string)GetValue(PixelInfoLabelProperty);
		}
		set
		{
			SetValue(PixelInfoLabelProperty, value);
		}
	}

	public string ImageName
	{
		get
		{
			return (string)GetValue(ImageNameProperty);
		}
		set
		{
			SetValue(ImageNameProperty, value);
		}
	}

	public int ImageSourceWidth
	{
		get
		{
			return (int)GetValue(ImageSourceWidthProperty);
		}
		set
		{
			SetValue(ImageSourceWidthProperty, value);
		}
	}

	public int ImageSourceHeight
	{
		get
		{
			return (int)GetValue(ImageSourceHeightProperty);
		}
		set
		{
			SetValue(ImageSourceHeightProperty, value);
		}
	}

	public double ImageScale
	{
		get
		{
			return (double)GetValue(ImageScaleProperty);
		}
		set
		{
			SetValue(ImageScaleProperty, value);
		}
	}

	public double ImageOffSetX
	{
		get
		{
			return (double)GetValue(ImageOffSetXProperty);
		}
		set
		{
			SetValue(ImageOffSetXProperty, value);
		}
	}

	public double ImageOffSetY
	{
		get
		{
			return (double)GetValue(ImageOffSetYProperty);
		}
		set
		{
			SetValue(ImageOffSetYProperty, value);
		}
	}

	public IImageData ImageDataSource
	{
		get
		{
			return (IImageData)GetValue(ImageDataSourceProperty);
		}
		set
		{
			SetValue(ImageDataSourceProperty, value);
		}
	}

	public ImageSource Source
	{
		get
		{
			return (ImageSource)GetValue(SourceProperty);
		}
		set
		{
			SetValue(SourceProperty, value);
		}
	}

	public bool ImageResizable
	{
		get
		{
			return (bool)GetValue(ImageResizableProperty);
		}
		set
		{
			SetValue(ImageResizableProperty, value);
		}
	}

	public double ControlToImageRadio => GetRatio();

	public static bool IsDirectDownSampling { get; set; } = false;

	public bool EnableZoomIn
	{
		get
		{
			return _enableZoomIn;
		}
		set
		{
			if (value != _enableZoomIn)
			{
				_enableZoomIn = value;
				OnPropertyChanged("EnableZoomIn");
			}
		}
	}

	public bool EnableZoomOut
	{
		get
		{
			return _enableZoomOut;
		}
		set
		{
			if (value != _enableZoomOut)
			{
				_enableZoomOut = value;
				OnPropertyChanged("EnableZoomOut");
			}
		}
	}

	private bool IsDrawingOfROI { get; set; }

	public int OffSetXPixel
	{
		get
		{
			return _OffSetXPixel;
		}
		set
		{
			if (_OffSetXPixel != value)
			{
				_OffSetXPixel = value;
				OnPropertyChanged("OffSetXPixel");
			}
		}
	}

	public int OffSetYPixel
	{
		get
		{
			return _OffSetYPixel;
		}
		set
		{
			if (_OffSetYPixel != value)
			{
				_OffSetYPixel = value;
				OnPropertyChanged("OffSetYPixel");
			}
		}
	}

	public int ClipXPixel
	{
		get
		{
			return _ClipXPixel;
		}
		set
		{
			if (_ClipXPixel != value)
			{
				_ClipXPixel = value;
				OnPropertyChanged("ClipXPixel");
			}
		}
	}

	public int ClipYPixel
	{
		get
		{
			return _ClipYPixel;
		}
		set
		{
			if (_ClipYPixel != value)
			{
				_ClipYPixel = value;
				OnPropertyChanged("ClipYPixel");
			}
		}
	}

	public Thickness ImageMargin
	{
		get
		{
			return imageMargin;
		}
		set
		{
			if (imageMargin != value)
			{
				imageMargin = value;
				OnPropertyChanged("ImageMargin");
			}
		}
	}

	public double ThicknessScale => ViewBoxScale * ImageScale;

	public double ViewBoxScale
	{
		get
		{
			if (viewbox == null)
			{
				return 1.0;
			}
			return viewbox.ActualWidth / ImageDesignWidth;
		}
	}

	public ICommand SaveOriginalImageCommand
	{
		get
		{
			if (_SaveOriginalImageCommand == null)
			{
				_SaveOriginalImageCommand = new DelegateCommand(SaveOriginalImage);
			}
			return _SaveOriginalImageCommand;
		}
	}

	public ICommand SaveRenderImageCommand
	{
		get
		{
			if (_SaveRenderImageCommand == null)
			{
				_SaveRenderImageCommand = new DelegateCommand(SaveRenderImage);
			}
			return _SaveRenderImageCommand;
		}
	}

	public bool IsSaveRenderImageVisible { get; set; }

	public ICommand DeleteRoiCommand
	{
		get
		{
			if (_DeleteRoiCommand == null)
			{
				_DeleteRoiCommand = new DelegateCommand<IROI>(DeleteRoi, (IROI p) => ROIHitTestVisible);
			}
			return _DeleteRoiCommand;
		}
	}

	public IROI SelectedRoi => ROIList?.FirstOrDefault((IROI p) => p.IsSelected);

	public ICommand CopyRoiCommand
	{
		get
		{
			if (_CopyRoiCommand == null)
			{
				_CopyRoiCommand = new DelegateCommand<IROI>(CopyRoi, (IROI p) => ROIHitTestVisible);
			}
			return _CopyRoiCommand;
		}
	}

	public ICommand PasteRoiCommand
	{
		get
		{
			if (_PasteRoiCommand == null)
			{
				_PasteRoiCommand = new DelegateCommand(PasteRoiRoi, () => PastList.Count > 0 && ROIHitTestVisible);
			}
			return _PasteRoiCommand;
		}
	}

	public bool IsMulRolModule
	{
		get
		{
			return _IsMulRolModule;
		}
		set
		{
			if (_IsMulRolModule != value)
			{
				_IsMulRolModule = value;
				OnPropertyChanged("IsMulRolModule");
			}
		}
	}

	public ICommand RoiEnableCommand
	{
		get
		{
			if (_RoiEnableCommand == null)
			{
				_RoiEnableCommand = new DelegateCommand<string>(RoiEnableExecute);
			}
			return _RoiEnableCommand;
		}
	}

	public bool IsMenuVisible
	{
		get
		{
			return (bool)GetValue(IsMenuVisibleProperty);
		}
		set
		{
			SetValue(IsMenuVisibleProperty, value);
		}
	}

	public ROIUseType RoiTag
	{
		get
		{
			return (ROIUseType)GetValue(RoiTagProperty);
		}
		set
		{
			SetValue(RoiTagProperty, value);
		}
	}

	public bool NeedRefreshShapes
	{
		get
		{
			return needRefreshShapes;
		}
		set
		{
			if (needRefreshShapes != value)
			{
				needRefreshShapes = value;
				OnPropertyChanged("NeedRefreshShapes");
				if (needRefreshShapes)
				{
					needRefreshShapes = false;
					OnPropertyChanged("NeedRefreshShapes");
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event EventHandler<RoiEventArgs> RoiAddEvent;

	public event EventHandler<RoiEventArgs> RoiDeleteEvent;

	public event EventHandler<RoiEventArgs> RoiSelectedEvent;

	public event Action<IImageData, IImageData> ImageSourceChangeEvent;

	public event Action UpdateRoiEvent;

	public event ObjectEventHandler OnDrawROICompleted;

	public event Action<string> UpdateImageEvent;

	public event Action RoiVisibleChangedEvent;

	public void OnPropertyChanged(string strPropertyInfo)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(strPropertyInfo));
		}
	}

	private static void OnROIVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageViewBox obj = d as ImageViewBox;
		bool rOIHitTestVisible = (bool)e.NewValue;
		obj.ROIHitTestVisible = rOIHitTestVisible;
		obj.RoiVisibleChangedEvent?.Invoke();
	}

	private static void OnRoiListChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ImageViewBox).ManagerListener(e.OldValue, e.NewValue);
	}

	private static void OnIsStateForDrawROIChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageViewBox imageViewBox = d as ImageViewBox;
		if ((bool)e.NewValue && imageViewBox.DrawROIType == null)
		{
			imageViewBox.IsStateForDrawROI = false;
			throw new ArgumentNullException("DrawROIType is Null");
		}
	}

	private static void OnDrawROITypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void OnImageSourceWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ImageViewBox).OnPropertyChanged("ControlToImageRadio");
	}

	private static void OnImageScaleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ImageViewBox).OnPropertyChanged("ThicknessScale");
	}

	private static void ImageSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageViewBox imageViewBox = (ImageViewBox)d;
		IImageData arg = e.OldValue as IImageData;
		IImageData imageData = e.NewValue as IImageData;
		if (imageData != null)
		{
			if (imageViewBox.ImageSourceWidth > 0)
			{
				imageViewBox.OffSetXPixel = (int)Math.Floor((double)imageViewBox.OffSetXPixel * (double)imageViewBox.ImageDataSource.Width / (double)imageViewBox.ImageSourceWidth);
				imageViewBox.OffSetYPixel = (int)Math.Floor((double)imageViewBox.OffSetYPixel * (double)imageViewBox.ImageDataSource.Height / (double)imageViewBox.ImageSourceHeight);
				imageViewBox.ClipXPixel = (int)Math.Floor((double)imageViewBox.ClipXPixel * (double)imageViewBox.ImageDataSource.Width / (double)imageViewBox.ImageSourceWidth);
				imageViewBox.ClipYPixel = (int)Math.Floor((double)imageViewBox.ClipYPixel * (double)imageViewBox.ImageDataSource.Height / (double)imageViewBox.ImageSourceHeight);
			}
			imageViewBox.ImageSourceWidth = imageViewBox.ImageDataSource.Width;
			imageViewBox.ImageSourceHeight = imageViewBox.ImageDataSource.Height;
			imageViewBox.DoImageSourceChanged();
		}
		else
		{
			imageViewBox.Source = null;
		}
		imageViewBox.ImageSourceChangeEvent?.Invoke(arg, imageData);
		imageViewBox.OnSetImageEnd?.Invoke(imageViewBox, null);
	}

	public static void SourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ImageViewBox)d).needFlash = true;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		mainGrid = Template.FindName("mainGrid", this) as Grid;
		mapcanvas = Template.FindName("mapcanvas", this) as Canvas;
		viewbox = Template.FindName("viewbox", this) as Viewbox;
		TG = Template.FindName("TG", this) as TransformGroup;
		sImage = Template.FindName("sImage", this) as System.Windows.Controls.Image;
		pointsImage = Template.FindName("pointsImage", this) as System.Windows.Controls.Image;
		above = Template.FindName("above", this) as Canvas;
		ExtenAbove = Template.FindName("ExtenAbove", this) as Canvas;
		mROIView = Template.FindName("mROIView", this) as ROIItemsPage;
		ImageLayers = Template.FindName("ImageLayers", this) as Grid;
		srf = Template.FindName("srf", this) as ScaleTransform;
		background = Template.FindName("background", this) as ImageBrush;
		OnPropertyChanged("ViewBoxScale");
	}

	public ImageViewBox()
	{
		InitializeComponent();
		Loaded += ImageViewBox_Loaded;
	}

	private void ImageViewBox_Loaded(object sender, RoutedEventArgs e)
	{
		InitFun();
	}

	private void InitFun()
	{
		if (ROIList == null)
		{
			ROIList = new ObservableCollection<IROI>();
		}
	}

	private void SetAboveCanvas()
	{
		if (Source == null)
		{
			above.Opacity = 0.0;
			return;
		}
		System.Windows.Point point = viewbox.TranslatePoint(new System.Windows.Point(0.0, 0.0), mapcanvas);
		double num = viewbox.ActualWidth * ImageScale;
		double num2 = viewbox.ActualHeight * ImageScale;
		double num3 = num / (double)ImageSourceWidth;
		if (num3 > 50.0)
		{
			gridWidth = num3;
			GeometryGroup geometryGroup = new GeometryGroup();
			int num4 = (int)Math.Ceiling((0.0 - point.Y) / gridWidth);
			int num5 = (int)Math.Ceiling((above.ActualHeight - point.Y) / gridWidth);
			if (num4 < 0)
			{
				num4 = 0;
			}
			if ((double)num5 > num2 / gridWidth)
			{
				num5 = (int)Math.Ceiling(num2 / gridWidth);
			}
			for (int i = num4; i < num5; i++)
			{
				LineGeometry value = new LineGeometry(new System.Windows.Point(point.X, point.Y + gridWidth * (double)i), new System.Windows.Point(point.X + num, point.Y + gridWidth * (double)i));
				geometryGroup.Children.Add(value);
			}
			num4 = (int)Math.Ceiling((0.0 - point.X) / gridWidth);
			num5 = (int)Math.Ceiling((above.ActualWidth - point.X) / gridWidth);
			if (num4 < 0)
			{
				num4 = 0;
			}
			if ((double)num5 > num / gridWidth)
			{
				num5 = (int)Math.Ceiling(num / gridWidth);
			}
			for (int j = num4; j < num5; j++)
			{
				LineGeometry value2 = new LineGeometry(new System.Windows.Point(point.X + gridWidth * (double)j, point.Y), new System.Windows.Point(point.X + gridWidth * (double)j, point.Y + num2));
				geometryGroup.Children.Add(value2);
			}
			GriddingGeometry = geometryGroup;
			above.Opacity = 1.0;
		}
		else
		{
			above.Opacity = 0.0;
		}
	}

	private void DoImageSourceChanged()
	{
		SetImageSource();
	}

	public double GetRatio()
	{
		if (ImageSourceWidth == 0)
		{
			return 1.0;
		}
		return ImageDesignWidth / (double)ImageSourceWidth;
	}

	private bool UpdateImageSize(out System.Windows.Size imageSize)
	{
		imageSize = default;
		if (ImageDataSource == null || ImageDataSource.Width == 0 || ImageDataSource.Height == 0)
		{
			return false;
		}
		if (viewbox == null || double.IsNaN(viewbox.Width) || double.IsNaN(viewbox.Height) || viewbox.Width == 0.0 || viewbox.Height == 0.0)
		{
			return false;
		}
		double num = (double)ImageDataSource.Width / (double)ImageDataSource.Height;
		double num2 = viewbox.Width / viewbox.Height;
		if (num > num2)
		{
			double width = viewbox.Width;
			double height = width / num;
			imageSize = new System.Windows.Size(width, height);
		}
		else
		{
			double height2 = viewbox.Height;
			double width2 = num * height2;
			imageSize = new System.Windows.Size(width2, height2);
		}
		return true;
	}

	private void SetImageSource()
	{
		if (UpdateImageSize(out var imageSize))
		{
			if (double.IsNaN(imageSize.Width) || double.IsNaN(imageSize.Height))
			{
				return;
			}
			System.Windows.Size size = new System.Windows.Size(imageSize.Width * ImageScale, imageSize.Height * ImageScale);
			double num = (double)ImageDataSource.Width / size.Width;
			int num2 = (int)((double)OffSetXPixel / num);
			int num3 = (int)((double)OffSetYPixel / num);
			int num4 = (int)((double)ClipXPixel / num);
			int num5 = (int)((double)ClipYPixel / num);
			Thickness thickness = ImageMargin;
			double left = ImageDesignWidth * (double)num2 / size.Width;
			thickness.Left = left;
			double top = ImageDesignWidth * (double)ImageSourceHeight / (double)ImageSourceWidth * (double)num3 / size.Height;
			thickness.Top = top;
			double right = ImageDesignWidth * (double)num4 / size.Width;
			thickness.Right = right;
			double bottom = ImageDesignWidth * (double)ImageSourceHeight / (double)ImageSourceWidth * (double)num5 / size.Height;
			thickness.Bottom = bottom;
			ImageMargin = thickness;
			if (size.Width < 1.0 || size.Height < 1.0)
			{
				Source = null;
			}
			else
			{
				Source = _byte2Image.BuiltImageSourceA(ImageDataSource, (int)size.Width, (int)size.Height, OffSetXPixel, OffSetYPixel, ClipXPixel, ClipYPixel, IsDirectDownSampling);
			}
			_imageViewWidth = size.Width;
			_imageViewHeight = size.Height;
		}
		needFlash = true;
	}

	public void ChangeSize(System.Windows.Point centerPoint, double val)
	{
		if (ImageResizable && val != 1.0 && (!(val > 1.0) || EnableZoomOut) && (!(val < 1.0) || EnableZoomIn))
		{
			if (ImageScale * val < 0.3)
			{
				val = 0.3 / ImageScale;
			}
			if (Math.Abs(curPoint.X - centerPoint.X) > 0.001 || Math.Abs(curPoint.Y - centerPoint.Y) > 0.001)
			{
				offset = new System.Windows.Point(offset.X + (centerPoint.X - curPoint.X) * (ImageScale - 1.0), offset.Y + (centerPoint.Y - curPoint.Y) * (ImageScale - 1.0));
			}
			curPoint.X = centerPoint.X;
			curPoint.Y = centerPoint.Y;
			ImageScale *= val;
			ImageOffSetX = -1.0 * (centerPoint.X * ImageScale - centerPoint.X) + offset.X;
			ImageOffSetY = -1.0 * (centerPoint.Y * ImageScale - centerPoint.Y) + offset.Y;
			ClipImage();
			needFlash = true;
		}
	}

	public void Init()
	{
		ImageScale = 1.0;
		ImageOffSetX = 0.0;
		ImageOffSetY = 0.0;
		offset.X = 0.0;
		offset.Y = 0.0;
		gridWidth = 0.0;
		viewbox?.SetValue(Canvas.LeftProperty, 0.0);
		viewbox?.SetValue(Canvas.TopProperty, 0.0);
		InitClipImage();
		SetImageSource();
	}

	private void MouseMoveToChangePixel(System.Windows.Point imagePoint)
	{
		double ratio = GetRatio();
		imagePoint.X = Math.Floor(imagePoint.X / ratio);
		imagePoint.Y = Math.Floor(imagePoint.Y / ratio);
		if (imagePoint.X < 0.0 || imagePoint.X >= (double)ImageSourceWidth || imagePoint.Y < 0.0 || imagePoint.Y >= (double)ImageSourceHeight)
		{
			curImageX = -1;
			curImageY = -1;
		}
		else if ((double)curImageX != imagePoint.X || (double)curImageY != imagePoint.Y)
		{
			curImageX = (int)imagePoint.X;
			curImageY = (int)imagePoint.Y;
			CallChangePixel(curImageX, curImageY);
		}
	}

	public void CallChangePixel(int X, int Y)
	{
		if (IsDisplayPixelAuto)
		{
			ChangePixel(X, Y);
		}
	}

	private unsafe void ChangePixel(int X, int Y)
	{
		if (ImageDataSource == null)
		{
			return;
		}
		if (IsDirectDownSampling && Source != null)
		{
			PixelX = X;
			PixelY = Y;
			PixelG = 0;
			PixelR = 0;
			PixelB = 0;
			PixelInfoLabel = "";
			PixelInfo = "";
		}
		else
		{
			if (ImageDataSource.Buffer == null)
			{
				return;
			}
			byte r = 0;
			byte g = 0;
			byte b = 0;
			int num = 1;
			int num2 = 0;
			PixelFormat pixelFormat = PixelFormats.Default;
			byte* ptr = null;
			pixelFormat = Byte2ImageSource.StringToPixelFormat(ImageDataSource.PixelFormat);
			num = ImageDataSource.Width * pixelFormat.BitsPerPixel / 8;
			fixed (byte* buffer = ImageDataSource.Buffer)
			{
				ptr = buffer;
			}
			string pixelFormat2 = ImageDataSource.PixelFormat;
			if (!(pixelFormat2 == "Gray8"))
			{
				if (pixelFormat2 == "Rgb24")
				{
					num2 = Y * num + pixelFormat.BitsPerPixel * X / 8;
					r = ptr[num2];
					g = (ptr + num2)[1];
					b = (ptr + num2)[2];
				}
			}
			else
			{
				num2 = Y * num + X;
				b = (g = (r = ptr[num2]));
			}
			SetPixelInfo(X, Y, r, g, b);
		}
	}

	public void SetPixelInfo(int X, int Y, int R, int G, int B)
	{
		PixelX = X;
		PixelY = Y;
		PixelG = G;
		PixelR = R;
		PixelB = B;
		if (ImageDataSource is IImageDataExtern { NeedConvertColor: not false } imageDataExtern)
		{
			PixelInfoLabel = "|  " + imageDataExtern.PixelInfoLabel;
			if (!(ImageDataSource.PixelFormat == "Rgb24") || imageDataExtern.PixelExtraInfo.Keys.Count == 0 || ImageDataSource.Buffer == null)
			{
				return;
			}
			try
			{
				int num = (Y * ImageDataSource.Width + X) * 3;
				byte blue = ImageDataSource.Buffer[num];
				byte green = ImageDataSource.Buffer[num + 1];
				System.Drawing.Color color = System.Drawing.Color.FromArgb(ImageDataSource.Buffer[num + 2], green, blue);
				string key = _byte2Image.GetClassImageGrayVal(color).ToString();
				if (imageDataExtern.PixelExtraInfo.ContainsKey(key))
				{
					PixelInfo = imageDataExtern.PixelExtraInfo[key];
					return;
				}
				PixelInfoLabel = "";
				PixelInfo = "";
				return;
			}
			catch
			{
				return;
			}
		}
		PixelInfoLabel = "";
		PixelInfo = "";
	}

	private void mapcanvas_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		double num = viewbox.ActualWidth * ImageScale / (double)ImageSourceWidth;
		System.Windows.Point position = e.GetPosition(viewbox);
		double num2 = Math.Round((double)e.Delta / 120.0, MidpointRounding.AwayFromZero) * 0.5;
		double num3 = 1.0 + num2;
		if (!(num3 > 1.0) || !(num > 200.0))
		{
			ChangeSize(position, num3);
		}
	}

	private void sfr_Changed(object sender, EventArgs e)
	{
		SetImageSource();
		EnableZoomIn = ImageScale > 0.3;
		double num = viewbox.ActualWidth * ImageScale / (double)ImageSourceWidth;
		EnableZoomOut = num < 200.0;
	}

	public void Enlarge()
	{
		if (sImage.Source != null)
		{
			System.Windows.Point point = sImage.TranslatePoint(new System.Windows.Point(0.0, 0.0), mapcanvas);
			point.X = mapcanvas.ActualWidth / 2.0 - point.X;
			point.Y = mapcanvas.ActualHeight / 2.0 - point.Y;
			point.X /= ImageScale;
			point.Y /= ImageScale;
			if (ImageScale == 1.0)
			{
				curPoint = point;
			}
			ChangeSize(curPoint, 1.5);
		}
	}

	public void Shrink()
	{
		if (sImage.Source != null)
		{
			System.Windows.Point point = sImage.TranslatePoint(new System.Windows.Point(0.0, 0.0), mapcanvas);
			point.X = mapcanvas.ActualWidth / 2.0 - point.X;
			point.Y = mapcanvas.ActualHeight / 2.0 - point.Y;
			point.X /= ImageScale;
			point.Y /= ImageScale;
			if (ImageScale == 1.0)
			{
				curPoint = point;
			}
			ChangeSize(curPoint, 0.5);
		}
	}

	private void viewbox_MouseMove(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			if (e.LeftButton != MouseButtonState.Pressed)
			{
				isDragging = false;
			}
			System.Windows.Point position = e.GetPosition(mapcanvas);
			viewbox.SetValue(Canvas.TopProperty, position.Y - mouseOffset.Y + theTop);
			viewbox.SetValue(Canvas.LeftProperty, position.X - mouseOffset.X + theLeft);
			ClipImage();
			needFlash = true;
		}
		MouseMoveToChangePixel(e.GetPosition(ImageLayers));
	}

	private void ClipImage()
	{
		if (Source != null)
		{
			System.Windows.Point point = viewbox.TranslatePoint(new System.Windows.Point(0.0, 0.0), mapcanvas);
			if ((0u | (ClipImage(point.X, viewbox.ActualWidth, mapcanvas.ActualWidth, ImageSourceWidth, ref _OffSetXPixel, isRightBottom: false) ? 1u : 0u) | (ClipImage(point.Y, viewbox.ActualHeight, mapcanvas.ActualHeight, ImageSourceHeight, ref _OffSetYPixel, isRightBottom: false) ? 1u : 0u) | (ClipImage(point.X, viewbox.ActualWidth, mapcanvas.ActualWidth, ImageSourceWidth, ref _ClipXPixel, isRightBottom: true) ? 1u : 0u) | (ClipImage(point.Y, viewbox.ActualHeight, mapcanvas.ActualHeight, ImageSourceHeight, ref _ClipYPixel, isRightBottom: true) ? 1u : 0u)) != 0)
			{
				SetImageSource();
			}
		}
	}

	private bool ClipImage(double offset, double viewboxRange, double parentViewRange, int imageSourceRange, ref int clipPixel, bool isRightBottom)
	{
		double num = (isRightBottom ? (offset + viewboxRange * ImageScale - parentViewRange) : (0.0 - offset));
		double num2 = viewboxRange * ImageScale;
		int num3 = (int)Math.Floor(num * (double)imageSourceRange / num2);
		if (num3 > clipPixel)
		{
			clipPixel = ((num3 > imageSourceRange) ? imageSourceRange : num3);
			return true;
		}
		if (clipPixel > 0 && num3 < clipPixel)
		{
			clipPixel = ((num3 >= 0) ? num3 : 0);
			return true;
		}
		return false;
	}

	private void mouseLBDown(object sender, MouseButtonEventArgs e)
	{
		IsDrawingOfROI = false;
		if (!IsStateForDrawROI)
		{
			theTop = (double)viewbox.GetValue(Canvas.TopProperty);
			theLeft = (double)viewbox.GetValue(Canvas.LeftProperty);
			mouseOffset = e.GetPosition(mapcanvas);
			isDragging = true;
			(sender as FrameworkElement).CaptureMouse();
		}
		else if (!IsDrawingOfROI && ROIVisible)
		{
			Type type = ROITempConverter.GetControlTypeByInterfaceType(DrawROIType);
			while (type.GetMember("Draw", MemberTypes.Method, BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod).Count() == 0)
			{
				type = type.BaseType;
			}
			type.InvokeMember("Draw", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[2] { mROIView, DrawROIType });
			IsDrawingOfROI = true;
		}
	}

	private void MROIView_DrawSubstituteComplete(object sender, ObjectEventArgs e)
	{
		IsDrawingOfROI = false;
		if (e.Param != null)
		{
			IROI iROI = e.Param as IROI;
			iROI.UseType = RoiTag;
			AddROI(iROI);
			OnDrawROICompleted?.Invoke(this, e);
		}
	}

	private void mouseLBUp(object sender, MouseButtonEventArgs e)
	{
		if (isDragging)
		{
			isDragging = false;
		}
		(sender as FrameworkElement).ReleaseMouseCapture();
	}

	private void viewbox_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		OnPropertyChanged("ViewBoxScale");
		OnPropertyChanged("ThicknessScale");
	}

	private void sImage_MouseLeave(object sender, MouseEventArgs e)
	{
	}

	private void mainGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		ImageScale = 1.0;
		ImageOffSetX = 0.0;
		ImageOffSetY = 0.0;
		double width = e.NewSize.Width;
		double height = e.NewSize.Height;
		viewbox.Width = width;
		viewbox.Height = height;
		viewbox.SetValue(Canvas.LeftProperty, 0.0);
		viewbox.SetValue(Canvas.TopProperty, 0.0);
		InitClipImage();
		SetImageSource();
	}

	private void InitClipImage()
	{
		OffSetXPixel = 0;
		OffSetYPixel = 0;
		ClipXPixel = 0;
		ClipYPixel = 0;
		ImageMargin = new Thickness(0.0);
	}

	private void Viewbox_LayoutUpdated(object sender, EventArgs e)
	{
		if (needFlash)
		{
			needFlash = false;
			SetAboveCanvas();
			NeedRefreshShapes = true;
		}
	}

	public void SaveOriginalImage()
	{
		try
		{
			if (ImageDataSource != null)
			{
				IImageData imageDataSource = ImageDataSource;
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "JPG|*.jpg|JPEG|*.jpeg|PNG|*.png|BMP|*.bmp",
					Title = AppLocalizationService.GetLang("Lang_SaveAs")
				};
				saveFileDialog.FileName = DateTime.Now.ToString("yyyyMMddHHmmss");
				bool? flag = saveFileDialog.ShowDialog();
				bool flag2 = true;
				if (flag == true == flag2 && flag.HasValue && !string.IsNullOrEmpty(saveFileDialog.FileName))
				{
					ImageSaveOpenCvHelper.SaveRawImageSyn(saveFileDialog.FileName, imageDataSource);
				}
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	public void SaveRenderImage()
	{
		try
		{
			if (ImageDataSource != null)
			{
				IImageData imageDataSource = ImageDataSource;
				IEnumerable<object> obj = ShapeList as IEnumerable<object>;
				List<object> shapesSource = ((obj != null) ? obj.Where((object p) => !(p is IIsVisible) || (p is IIsVisible isVisible && isVisible.IsVisible)).ToList() : null);
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "JPG|*.jpg|JPEG|*.jpeg|PNG|*.png|BMP|*.bmp",
					Title = AppLocalizationService.GetLang("Lang_SaveAs")
				};
				saveFileDialog.FileName = DateTime.Now.ToString("yyyyMMddHHmmss");
				bool? flag = saveFileDialog.ShowDialog();
				bool flag2 = true;
				if (flag == true == flag2 && flag.HasValue && !string.IsNullOrEmpty(saveFileDialog.FileName))
				{
					ImageSaveOpenCvHelper.SaveRoiImageSyn(saveFileDialog.FileName, (ImageData)imageDataSource, shapesSource, null);
				}
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	public double GetImageViewWidth()
	{
		return _imageViewWidth;
	}

	public double GetImageViewHeight()
	{
		return _imageViewHeight;
	}

	public double GetViewBoxWidth()
	{
		return viewbox.ActualWidth;
	}

	public double GetViewBoxHeight()
	{
		return viewbox.ActualHeight;
	}

	public void AddImageLayer(System.Windows.Controls.Image layer)
	{
		if (ImageLayers != null && !ImageLayers.Children.Contains(layer))
		{
			ImageLayers.Children.Add(layer);
		}
	}

	public void RemoveImageLayer(System.Windows.Controls.Image layer)
	{
		if (ImageLayers.Children.Contains(layer))
		{
			ImageLayers.Children.Remove(layer);
		}
	}

	public bool CheckImageLayer(System.Windows.Controls.Image layer)
	{
		if (ImageLayers == null)
		{
			return false;
		}
		if (ImageLayers.Children.Contains(layer))
		{
			return true;
		}
		return false;
	}

	private void AddROI(IROI roi)
	{
		ROIList.Add(roi);
		RoiAddEvent?.Invoke(this, new RoiEventArgs(roi));
		roi.IsSelected = true;
	}

	private void sImage_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		MouseRightButtonDownPoint = e.GetPosition(sImage);
		Focus();
	}

	private void mROIView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		MouseRightButtonDownPoint = e.GetPosition(mROIView);
		Focus();
		VisualTreeHelper.HitTest(mROIView, null, (HitTestResult f) =>
		{
			FrameworkElement parent = f.VisualHit.GetParent<FrameworkElement>();
			if (parent != null && parent.IsHitTestVisible && parent.Visibility == Visibility.Visible && parent.DataContext is IROI iROI)
			{
				iROI.IsSelected = true;
				return HitTestResultBehavior.Stop;
			}
			return HitTestResultBehavior.Continue;
		}, new PointHitTestParameters(MouseRightButtonDownPoint));
	}

	private void SetRoiSelected(object sender, PropertyChangedEventArgs e)
	{
		if (!(sender is IROI iROI))
		{
			return;
		}
		RemoveListen(ROIList);
		foreach (IROI rOI in ROIList)
		{
			if (rOI == iROI)
			{
				rOI.IsSelected = true;
			}
			else
			{
				rOI.IsSelected = false;
			}
		}
		AddListen(ROIList);
		RoiSelectedEvent?.Invoke(this, new RoiEventArgs(iROI));
	}

	private void ManagerListener(object oldValue, object newValue)
	{
		if (oldValue != null)
		{
			RemoveListen(oldValue as IList);
			CollectionChangedEventManager.RemoveHandler(oldValue as INotifyCollectionChanged, RoiList_CollectionChanged);
		}
		if (newValue != null)
		{
			AddListen(newValue as IList);
			CollectionChangedEventManager.AddHandler(newValue as INotifyCollectionChanged, RoiList_CollectionChanged);
		}
	}

	private void RoiList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Reset:
			RemoveListen(e.OldItems);
			break;
		case NotifyCollectionChangedAction.Add:
			AddListen(e.NewItems);
			break;
		case NotifyCollectionChangedAction.Replace:
			RemoveListen(e.OldItems);
			break;
		case NotifyCollectionChangedAction.Remove:
			RemoveListen(e.OldItems);
			break;
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private void AddListen(IList oldItems)
	{
		if (oldItems == null)
		{
			return;
		}
		foreach (INotifyPropertyChanged oldItem in oldItems)
		{
			PropertyChangedEventManager.AddHandler(oldItem, SetRoiSelected, "IsSelected");
		}
	}

	private void RemoveListen(IList oldItems)
	{
		if (oldItems == null)
		{
			return;
		}
		foreach (INotifyPropertyChanged oldItem in oldItems)
		{
			PropertyChangedEventManager.RemoveHandler(oldItem, SetRoiSelected, "IsSelected");
		}
	}

	public void DeleteRoi(IROI roi)
	{
		if (roi == null)
		{
			roi = SelectedRoi;
		}
		if (roi != null && roi.UseType != ROIUseType.Single)
		{
			ROIList.Remove(roi);
			RoiDeleteEvent?.Invoke(this, new RoiEventArgs(roi));
		}
	}

	public void CopyRoi(IROI roi)
	{
		if (roi == null)
		{
			roi = SelectedRoi;
		}
		if (roi != null)
		{
			PastList.Clear();
			PastList.Add(roi);
		}
	}

	private void PasteRoiRoi()
	{
		if (IsMulRolModule)
		{
			IROI iROI = PastList.FirstOrDefault();
			if (iROI != null)
			{
				IROI iROI2 = iROI.Clone();
				System.Windows.Point center = new System.Windows.Point(MouseRightButtonDownPoint.X / ControlToImageRadio, MouseRightButtonDownPoint.Y / ControlToImageRadio);
				iROI2.PastROI(center);
				AddROI(iROI2);
			}
		}
	}

	public void PrepareRawRoi(Type roiType, ROIUseType useType = ROIUseType.Other)
	{
		if (roiType == null)
		{
			UnPrepareRawRoi();
			return;
		}
		RoiTag = useType;
		DrawROIType = roiType;
		IsStateForDrawROI = true;
	}

	public void UnPrepareRawRoi()
	{
		RoiTag = ROIUseType.Other;
		DrawROIType = null;
		IsStateForDrawROI = false;
	}

	public void UpdateRoi()
	{
		UpdateRoiEvent?.Invoke();
	}

	public void RoiEnableExecute(string b)
	{
		ROIHitTestVisible = Convert.ToBoolean(b);
	}

	public void SetPointsImage(ImageSource source)
	{
		Dispatcher.Invoke(() =>
		{
			if (pointsImage != null)
			{
				pointsImage.Source = source;
			}
		});
	}

	public void ClearExternShapes()
	{
		Dispatcher.Invoke(() =>
		{
			if (pointsImage != null)
			{
				pointsImage.Source = null;
			}
		});
	}

	public void SetBackground(string path)
	{
		if (File.Exists(path) && background != null)
		{
			BitmapImage bitmapImage = new BitmapImage(new Uri(path, UriKind.Absolute));
			if (bitmapImage.Width > 100.0 || bitmapImage.Height > 100.0)
			{
				HikMessageBox.Show("Lang_ImageTooLargeThan100", MessageIcons.Error, isTranslate: true);
				return;
			}
			background.ImageSource = bitmapImage;
			mapcanvas.Background = background;
			return;
		}
		if (!string.IsNullOrEmpty(path))
		{
			try
			{
				System.Drawing.Color color = ColorTranslator.FromHtml(path);
				mapcanvas.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));
				return;
			}
			catch (Exception)
			{
				HikMessageBox.Show("Lang_PathORColorError", MessageIcons.Error, isTranslate: true);
				return;
			}
		}
		HikMessageBox.Show("Lang_PathORColorError", MessageIcons.Error, isTranslate: true);
	}

	private void viewbox_MouseLeave(object sender, MouseEventArgs e)
	{
		PixelInfoLabel = "";
		PixelInfo = "";
	}
}
