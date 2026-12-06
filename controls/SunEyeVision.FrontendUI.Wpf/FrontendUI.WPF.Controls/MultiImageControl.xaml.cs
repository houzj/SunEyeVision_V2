using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;
using System.Xml.Serialization;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.FrontendUI.Wpf.Helper;
using SunEyeVision.FrontendUI.Wpf.Utility;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public partial class MultiImageControl : BaseControl, IComponentConnector
{
	public enum ImageViewBoxSplit
	{
		Split1H = 1,
		Split1x2H,
		Split1x3H,
		Split1x4H,
		Split1x5H,
		Split1x6H,
		Split2x1V,
		Split2x2H,
		Split2x3H,
		Split3x1V,
		Split3x2V,
		Split4x1V,
		Split5x1V,
		Split6x1V
	}

	public class ImageInfo
	{
		private string _imageName;

		public string ImageName
		{
			get
			{
				return _imageName;
			}
			set
			{
				_imageName = value;
			}
		}
	}

	public const string CValueType = "image";

	private static Brush _crossBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFF3C00"));

	public ImageViewBoxSplit _numberOfScreens = ImageViewBoxSplit.Split1H;

	private ExpandableCollection<DataMultiImageItem> _multiImageSources = new ExpandableCollection<DataMultiImageItem>();

	public Dictionary<int, ImageControl2> DictPanel = null;

	private Grid OriginalGrid = null;

	private static int MaxNums = 6;

	private MultiImageSourcesEditorType _BindingPathMultiImageSources = new MultiImageSourcesEditorType();

	private string _MultiImageData;

	public static readonly DependencyProperty CrossBrushProperty = DependencyProperty.Register("CrossBrush", typeof(Brush), typeof(MultiImageControl), new PropertyMetadata(_crossBrush));

	private List<ImageInfo> _imageNameList = new List<ImageInfo>
	{
		new ImageInfo
		{
			ImageName = ResourceBinding.FindResoure("Lang_AllScreens")
		},
		new ImageInfo
		{
			ImageName = ResourceBinding.FindResoure("Lang_Screen") + 1
		}
	};

	private ImageInfo _curSelectedImageName;

	private int _curSelectedIndex = -1;

	public static readonly DependencyProperty MultiImageDataSourceProperty = DependencyProperty.Register("MultiImageDataSource", typeof(object), typeof(MultiImageControl), new PropertyMetadata(null, OnMultiImageDataSourceChanged));

	public static readonly DependencyProperty NumberOfScreensSourceProperty = DependencyProperty.Register("NumberOfScreensSource", typeof(object), typeof(MultiImageControl), new PropertyMetadata(null, OnNumberOfScreensSourceChanged));

	public ImageViewBoxSplit NumberOfScreens
	{
		get
		{
			return _numberOfScreens;
		}
		set
		{
			if (_numberOfScreens == value)
			{
				return;
			}
			_numberOfScreens = value;
			Dispatcher.Invoke(() =>
			{
				SetCurrentModel(_numberOfScreens);
				if (IsDesignMode)
				{
					InitMultiImage();
				}
				else if (string.IsNullOrEmpty(MultiImageData))
				{
					InitMultiImage();
				}
				else
				{
					InitMultiImageFromData();
				}
			});
			OnPropertyChanged("NumberOfScreens");
		}
	}

	[XmlIgnore]
	[Editor(typeof(MultiImageSourcesEditor), typeof(MultiImageSourcesEditorType))]
	public MultiImageSourcesEditorType BindingPathMultiImageSources
	{
		get
		{
			_BindingPathMultiImageSources.MultiImageSources = MultiImageSources;
			return _BindingPathMultiImageSources;
		}
		set
		{
			_BindingPathMultiImageSources = value;
		}
	}

	public ExpandableCollection<DataMultiImageItem> MultiImageSources
	{
		get
		{
			return _multiImageSources;
		}
		set
		{
			if (_multiImageSources == value)
			{
				return;
			}
			_multiImageSources = value;
			if (_multiImageSources != null)
			{
				List<ImageInfo> list = new List<ImageInfo>
				{
					new ImageInfo
					{
						ImageName = ResourceBinding.FindResoure("Lang_AllScreens")
					}
				};
				list.AddRange(_multiImageSources.Select((DataMultiImageItem s) => new ImageInfo
				{
					ImageName = s.ImageName
				}));
				ImageNameList = new List<ImageInfo>(list);
				list = null;
			}
			OnPropertyChanged("MultiImageSources");
		}
	}

	public string MultiImageData
	{
		get
		{
			return _MultiImageData;
		}
		set
		{
			if (!(_MultiImageData == value))
			{
				_MultiImageData = value;
				if (!IsDesignMode)
				{
					InitMultiImageFromData();
				}
			}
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
			OnPropertyChanged("CrossBrush");
		}
	}

	public List<ImageInfo> ImageNameList
	{
		get
		{
			return _imageNameList;
		}
		set
		{
			if (_imageNameList != value)
			{
				_imageNameList = value;
				if (_imageNameList != null && _imageNameList.Count > 0)
				{
					CurSelectedImageName = _imageNameList[0];
				}
				OnPropertyChanged("ImageNameList");
			}
		}
	}

	public ImageInfo CurSelectedImageName
	{
		get
		{
			return _curSelectedImageName;
		}
		set
		{
			if (_curSelectedImageName != value && value != null)
			{
				_curSelectedImageName = value;
				OnPropertyChanged("CurSelectedImageName");
				ScreenSwitching(_curSelectedImageName);
			}
		}
	}

	public int CurSelectedIndex
	{
		get
		{
			return _curSelectedIndex;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(_curSelectedImageName.ImageName) && value < ImageNameList.Count)
			{
				CurSelectedImageName = ImageNameList[value];
			}
			if (_curSelectedIndex != value)
			{
				_curSelectedIndex = value;
				OnPropertyChanged("CurSelectedIndex");
			}
		}
	}

	public object MultiImageDataSource
	{
		get
		{
			return GetValue(MultiImageDataSourceProperty);
		}
		set
		{
			SetValue(MultiImageDataSourceProperty, value);
		}
	}

	public object NumberOfScreensSource
	{
		get
		{
			return GetValue(NumberOfScreensSourceProperty);
		}
		set
		{
			SetValue(NumberOfScreensSourceProperty, value);
		}
	}

	public MultiImageControl()
	{
		InitializeComponent();
		ValueType = "image";
		InitGrid(multiImageGrid, MaxNums);
		SetCurrentModel(_numberOfScreens);
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (DictPanel != null && DictPanel.Count > 0)
		{
			for (int i = 0; i < MaxNums; i++)
			{
				ImageControl2 imageControl;
				if ((imageControl = DictPanel[i]) != null)
				{
					imageControl.Dispose(disposing: true);
				}
			}
		}
		if (MultiImageSources != null)
		{
			MultiImageSources.PropertyChanged -= MultiImageSources_PropertyChanged;
			MultiImageSources.CollectionChanged -= MultiImageSources_CollectionChanged;
			MultiImageSources.Dispose();
			MultiImageSources = null;
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (string.IsNullOrEmpty(MultiImageData))
		{
			try
			{
				InitMultiImage();
			}
			catch (Exception ex)
			{
				MultiImageSources = new ExpandableCollection<DataMultiImageItem>();
				LogHelper.frontedLog.Error((object)ex);
			}
			if (MultiImageSources == null)
			{
				MultiImageSources = new ExpandableCollection<DataMultiImageItem>();
			}
			MultiImageSources.PropertyChanged -= MultiImageSources_PropertyChanged;
			MultiImageSources.PropertyChanged += MultiImageSources_PropertyChanged;
			MultiImageSources.CollectionChanged -= MultiImageSources_CollectionChanged;
			MultiImageSources.CollectionChanged += MultiImageSources_CollectionChanged;
		}
		multiImageNameCmb.SelectedIndex = 0;
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
		if (IsNeedLoadOrUnLoad)
		{
			_curSelectedImageName = new ImageInfo
			{
				ImageName = ResourceBinding.FindResoure("Lang_AllScreens")
			};
			RecoverShowSingelPage();
		}
	}

	private void MultiImageSources_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (IsDesignMode)
		{
			MultiImageData = MultiImageSources.ToXml(omitXmlDeclaration: true).String2Base64();
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("MultiImageData", string.Empty, MultiImageData);
			}
		}
	}

	private void MultiImageSources_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (IsDesignMode)
		{
			MultiImageData = MultiImageSources.ToXml(omitXmlDeclaration: true).String2Base64();
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("MultiImageData", string.Empty, MultiImageData);
			}
		}
	}

	private void ElementDisplayChanged(object sender, EventArgs e)
	{
	}

	private void SevImageView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (sender == null || !(sender is ImageControl2) || !(sender is ImageControl2 { Tag: not null } imageControl))
		{
			return;
		}
		bool flag = int.TryParse(imageControl.Tag.ToString(), out var result);
		if (imageControl.Parent is Window)
		{
			if (flag && result <= multiImageGrid.Children.Count)
			{
				Window window = imageControl.Parent as Window;
				window.Content = null;
				multiImageGrid.Children.Insert(result, imageControl);
				window.MouseDoubleClick -= FullScreenWindow_MouseDoubleClick;
				window.Close();
			}
		}
		else
		{
			Window window2 = new Window
			{
				Tag = imageControl.Tag,
				Content = imageControl.ImageView,
				WindowState = WindowState.Normal,
				WindowStyle = WindowStyle.None,
				ResizeMode = ResizeMode.NoResize,
				Topmost = true,
				Left = 0.0,
				Top = 0.0,
				Width = SystemParameters.PrimaryScreenWidth,
				Height = SystemParameters.PrimaryScreenHeight
			};
			window2.MouseDoubleClick += FullScreenWindow_MouseDoubleClick;
			window2.ShowDialog();
		}
	}

	private void FullScreenWindow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (int.TryParse((sender as Window).Tag?.ToString(), out var result) && result <= multiImageGrid.Children.Count)
		{
			Grid grid = (sender as Window).Content as Grid;
			(sender as Window).MouseDoubleClick -= FullScreenWindow_MouseDoubleClick;
			(sender as Window).Close();
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[8] { "Margin", "Size", "Background", "BorderBrush", "FitSize", "CrossBrush", "NumberOfScreens", "BindingPathMultiImageSources" };
	}

	private void InitImageControl()
	{
		int num = 0;
		foreach (DataMultiImageItem multiImageSource in MultiImageSources)
		{
			if (DictPanel == null || DictPanel.Count < num)
			{
				break;
			}
			ImageControl2 imageControl = DictPanel[num];
			imageControl.BindingPath = multiImageSource.ImageSourceInfo;
			imageControl.ImageSourceInfo = multiImageSource.ImageSourceInfo;
			imageControl.ShapeObjectPath = multiImageSource.ShapeObjectPath;
			imageControl.LayerOverlayInfo1 = multiImageSource.LayerOverlayInfo1;
			imageControl.LayerOverlayInfo2 = multiImageSource.LayerOverlayInfo2;
			imageControl.LayerOverlayInfo3 = multiImageSource.LayerOverlayInfo3;
			num++;
		}
	}

	private void InitMultiImageFromData()
	{
		try
		{
			MultiImageSources = XElement.Parse(MultiImageData.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataMultiImageItem>>();
			InitMultiImageSources(MultiImageSources);
			InitImageControl();
			MultiImageSources.PropertyChanged -= MultiImageSources_PropertyChanged;
			MultiImageSources.PropertyChanged += MultiImageSources_PropertyChanged;
			MultiImageSources.CollectionChanged -= MultiImageSources_CollectionChanged;
			MultiImageSources.CollectionChanged += MultiImageSources_CollectionChanged;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	public void InitGrid(Grid grid, int nums)
	{
		OriginalGrid = grid;
		MaxNums = nums;
		DictPanel = new Dictionary<int, ImageControl2>();
		for (int i = 0; i < MaxNums; i++)
		{
			ImageControl2 value = new ImageControl2
			{
				Tag = i,
				_imageIndex = i
			};
			DictPanel.Add(i, value);
		}
	}

	public void SetCurrentModel(ImageViewBoxSplit imageViewBoxSplit)
	{
		switch (imageViewBoxSplit)
		{
		case ImageViewBoxSplit.Split1H:
			SetModelByColumnAndRow(1, 1);
			break;
		case ImageViewBoxSplit.Split1x2H:
			SetModelByColumnAndRow(1, 2);
			break;
		case ImageViewBoxSplit.Split2x1V:
			SetModelByColumnAndRow(2, 1);
			break;
		case ImageViewBoxSplit.Split2x2H:
			SetModelByColumnAndRow(2, 2);
			break;
		case ImageViewBoxSplit.Split2x3H:
			SetModelByColumnAndRow(2, 3);
			break;
		case ImageViewBoxSplit.Split3x2V:
			SetModelByColumnAndRow(3, 2);
			break;
		case ImageViewBoxSplit.Split1x3H:
			SetModelByColumnAndRow(1, 3);
			break;
		case ImageViewBoxSplit.Split1x4H:
			SetModelByColumnAndRow(1, 4);
			break;
		case ImageViewBoxSplit.Split1x5H:
			SetModelByColumnAndRow(1, 5);
			break;
		case ImageViewBoxSplit.Split1x6H:
			SetModelByColumnAndRow(1, 6);
			break;
		case ImageViewBoxSplit.Split3x1V:
			SetModelByColumnAndRow(3, 1);
			break;
		case ImageViewBoxSplit.Split4x1V:
			SetModelByColumnAndRow(4, 1);
			break;
		case ImageViewBoxSplit.Split5x1V:
			SetModelByColumnAndRow(5, 1);
			break;
		case ImageViewBoxSplit.Split6x1V:
			SetModelByColumnAndRow(6, 1);
			break;
		}
	}

	private static ImageViewBoxSplit SplitStringToEnumConvert(string input)
	{
		ImageViewBoxSplit result = ImageViewBoxSplit.Split1H;
		switch (input)
		{
		case "1":
		case "Split1H":
			result = ImageViewBoxSplit.Split1H;
			break;
		case "1x2":
		case "Split1x2H":
			result = ImageViewBoxSplit.Split1x2H;
			break;
		case "2x1":
		case "Split2x1V":
			result = ImageViewBoxSplit.Split2x1V;
			break;
		case "2x2":
		case "Split2x2H":
			result = ImageViewBoxSplit.Split2x2H;
			break;
		case "2x3":
		case "Split2x3H":
			result = ImageViewBoxSplit.Split2x3H;
			break;
		case "3x2":
		case "Split3x2V":
			result = ImageViewBoxSplit.Split3x2V;
			break;
		case "Split1x3H":
			result = ImageViewBoxSplit.Split1x3H;
			break;
		case "Split1x4H":
			result = ImageViewBoxSplit.Split1x4H;
			break;
		case "Split1x5H":
			result = ImageViewBoxSplit.Split1x5H;
			break;
		case "Split1x6H":
			result = ImageViewBoxSplit.Split1x6H;
			break;
		case "Split3x1V":
			result = ImageViewBoxSplit.Split3x1V;
			break;
		case "Split4x1V":
			result = ImageViewBoxSplit.Split4x1V;
			break;
		case "Split5x1V":
			result = ImageViewBoxSplit.Split5x1V;
			break;
		case "Split6x1V":
			result = ImageViewBoxSplit.Split6x1V;
			break;
		}
		return result;
	}

	public void SetModelByColumnAndRow(int row, int column)
	{
		if (OriginalGrid == null)
		{
			return;
		}
		Clear();
		CreateColumnAndRow(OriginalGrid, row, column);
		if (DictPanel == null || DictPanel.Count < row * column)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < row; i++)
		{
			for (int j = 0; j < column; j++)
			{
				ImageControl2 element = DictPanel[num];
				Grid.SetColumn(element, j);
				Grid.SetRow(element, i);
				OriginalGrid.Children.Add(element);
				num++;
			}
		}
	}

	private static void CreateColumnAndRow(Grid grid, int row, int column)
	{
		if (grid != null)
		{
			for (int i = 0; i < row; i++)
			{
				grid.RowDefinitions.Add(new RowDefinition());
			}
			for (int j = 0; j < column; j++)
			{
				grid.ColumnDefinitions.Add(new ColumnDefinition());
			}
		}
	}

	private void InitMultiImage()
	{
		try
		{
			if (OriginalGrid != null)
			{
				if (MultiImageSources == null)
				{
					MultiImageSources = new ExpandableCollection<DataMultiImageItem>();
				}
				else if (MultiImageSources.Count > 0)
				{
					MultiImageSources.Clear();
				}
				for (int i = 0; i < OriginalGrid.Children.Count; i++)
				{
					string imageName = ResourceBinding.FindResoure("Lang_Screen") + (i + 1);
					MultiImageSources.Add(new DataMultiImageItem
					{
						ImageName = imageName
					});
				}
				InitImageControl();
				InitMultiImageSources(MultiImageSources);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void InitMultiImageSources(ExpandableCollection<DataMultiImageItem> MultiImageSources)
	{
		foreach (DataMultiImageItem MultiImageSource in MultiImageSources)
		{
			MultiImageSource.Parent = MultiImageSources;
			MultiImageSource.DictPanel = DictPanel;
		}
		for (int i = 0; i < OriginalGrid.Children.Count; i++)
		{
			Binding binding = new Binding
			{
				Path = new PropertyPath("ShowCross"),
				Mode = BindingMode.OneWay
			};
			Binding binding2 = new Binding
			{
				Path = new PropertyPath("CrossThickness"),
				Mode = BindingMode.OneWay
			};
			Binding binding3 = new Binding
			{
				Path = new PropertyPath("HorizontalOffset"),
				Mode = BindingMode.OneWay
			};
			Binding binding4 = new Binding
			{
				Path = new PropertyPath("VerticalOffset"),
				Mode = BindingMode.OneWay
			};
			Binding binding5 = new Binding
			{
				Path = new PropertyPath("ImageName"),
				Mode = BindingMode.OneWay
			};
			ImageControl2 imageControl = OriginalGrid.Children[i] as ImageControl2;
			imageControl.SetBinding(ImageControl2.ShowCrossProperty, binding);
			imageControl.SetBinding(ImageControl2.CrossThicknessProperty, binding2);
			imageControl.SetBinding(ImageControl2.HorizontalOffsetProperty, binding3);
			imageControl.SetBinding(ImageControl2.VerticalOffsetProperty, binding4);
			imageControl.SetBinding(ImageControl2.ImageControlNameProperty, binding5);
			imageControl.DataContext = MultiImageSources[i];
			imageControl.SetBinding(ImageControl2.CrossBrushProperty, new Binding("CrossBrush")
			{
				Source = this
			});
		}
	}

	private void Clear()
	{
		if (OriginalGrid != null)
		{
			OriginalGrid.RowDefinitions.Clear();
			OriginalGrid.ColumnDefinitions.Clear();
			OriginalGrid.Children.Clear();
		}
	}

	private void RecoverShowSingelPage()
	{
		if (showSingelPage.Visibility == Visibility.Visible && showSingelPage.Content != null && int.TryParse(showSingelPage.Tag.ToString(), out var result))
		{
			ImageControl2 element = showSingelPage.Content as ImageControl2;
			showSingelPage.Content = null;
			showSingelPage.Tag = null;
			showSingelPage.Visibility = Visibility.Hidden;
			OriginalGrid.Children.Insert(result, element);
		}
	}

	private void ScreenSwitching(ImageInfo _curSelectedImageName)
	{
		try
		{
			if (showSingelPage == null || _curSelectedImageName == null || string.IsNullOrWhiteSpace(_curSelectedImageName.ImageName))
			{
				return;
			}
			int result;
			if (!_curSelectedImageName.ImageName.Equals(ResourceBinding.FindResoure("Lang_AllScreens")))
			{
				RecoverShowSingelPage();
				int num = -1;
				for (int i = 0; i < MultiImageSources.Count; i++)
				{
					if (MultiImageSources[i].ImageName.Equals(_curSelectedImageName.ImageName))
					{
						num = i;
						break;
					}
				}
				if (num > -1)
				{
					UIElement uIElement = OriginalGrid.Children[num];
					if (uIElement != null && uIElement is ImageControl2)
					{
						OriginalGrid.Children.Remove(uIElement);
						showSingelPage.Content = uIElement;
						showSingelPage.Tag = (uIElement as ImageControl2)._imageIndex;
						showSingelPage.Visibility = Visibility.Visible;
					}
				}
			}
			else if (showSingelPage.Visibility == Visibility.Visible && showSingelPage.Content != null && int.TryParse(showSingelPage.Tag.ToString(), out result))
			{
				ImageControl2 element = showSingelPage.Content as ImageControl2;
				showSingelPage.Content = null;
				showSingelPage.Tag = null;
				showSingelPage.Visibility = Visibility.Hidden;
				OriginalGrid.Children.Insert(result, element);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private static void OnMultiImageDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiImageControl multiImageControl = (MultiImageControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			multiImageControl.MultiImageData = newValue.ToString();
		}
		else
		{
			multiImageControl.MultiImageData = null;
		}
	}

	private static void OnNumberOfScreensSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiImageControl multiImageControl = (MultiImageControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			multiImageControl.NumberOfScreens = SplitStringToEnumConvert(newValue.ToString());
		}
		else
		{
			multiImageControl._numberOfScreens = ImageViewBoxSplit.Split1H;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
