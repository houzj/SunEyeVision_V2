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
using Apps.Log;
using DesignerModifyDataSource;
using FrontendUI.Design.Editors;
using FrontendUI.Design.Helper;
using FrontendUI.Design.Utility;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;
using VM.Utility;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("多图像", "基础", IndexGroup = 2)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "NumberOfScreens", DisplayNameA = "NumberOfScreens", CategorySortNumberA = 3, SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "BindingPathMultiImageSources", DisplayNameA = "BindingPathMultiImageSources", CategorySortNumberA = 1, SortNumberA = 1)]
public partial class MultiImageControl : BaseControl, IComponentConnector
{
	public enum ImageViewBoxSplit
	{
		[EnumDisplay("1X1", false)]
		Split1H = 1,
		[EnumDisplay("1X2", false)]
		Split1x2H,
		[EnumDisplay("1X3", false)]
		Split1x3H,
		[EnumDisplay("1X4", false)]
		Split1x4H,
		[EnumDisplay("1X5", false)]
		Split1x5H,
		[EnumDisplay("1X6", false)]
		Split1x6H,
		[EnumDisplay("2X1", false)]
		Split2x1V,
		[EnumDisplay("2X2", false)]
		Split2x2H,
		[EnumDisplay("2X3", false)]
		Split2x3H,
		[EnumDisplay("3X1", false)]
		Split3x1V,
		[EnumDisplay("3X2", false)]
		Split3x2V,
		[EnumDisplay("3X3", false)]
		Split3x3,
		[EnumDisplay("4X1", false)]
		Split4x1V,
		[EnumDisplay("5X1", false)]
		Split5x1V,
		[EnumDisplay("6X1", false)]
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

	public Dictionary<int, ImageControl> DictPanel = null;

	private Grid OriginalGrid = null;

	private int MaxNums = 9;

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
				if (IsDesignMode && !FrontendWindowData.Instance.IsInitDesigner)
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
	[CustomEditor(typeof(MultiImageSourcesEditor))]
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
				InitMultiImageFromData();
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
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		SetAutoStrechADefaultValue();
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (OriginalGrid != null)
		{
			OriginalGrid.RowDefinitions.Clear();
			OriginalGrid.ColumnDefinitions.Clear();
			OriginalGrid.Children.Clear();
			OriginalGrid = null;
		}
		if (DictPanel != null && DictPanel.Count > 0)
		{
			for (int i = 0; i < MaxNums; i++)
			{
				ImageControl imageControl;
				if ((imageControl = DictPanel[i]) != null)
				{
					imageControl.Dispose(disposing: true);
					imageControl = null;
				}
			}
			DictPanel.Clear();
			DictPanel = null;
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
			catch (Exception message)
			{
				MultiImageSources = new ExpandableCollection<DataMultiImageItem>();
				LogHelper.frontedLog.Error(message);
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
		if (IsDesignMode && XamlObject != null)
		{
			MultiImageData = MultiImageSources.ToXml(omitXmlDeclaration: true).String2Base64();
			XamlObject.XmlElement.SetAttribute("MultiImageData", string.Empty, MultiImageData);
		}
	}

	private void MultiImageSources_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (IsDesignMode && XamlObject != null)
		{
			MultiImageData = MultiImageSources.ToXml(omitXmlDeclaration: true).String2Base64();
			XamlObject.XmlElement.SetAttribute("MultiImageData", string.Empty, MultiImageData);
		}
	}

	private void ElementDisplayChanged(object sender, EventArgs e)
	{
	}

	private void HikImageView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (sender == null || !(sender is ImageControl) || !(sender is ImageControl { Tag: not null } imageControl))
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

	private void InitImageControl()
	{
		int num = 0;
		foreach (DataMultiImageItem multiImageSource in MultiImageSources)
		{
			if (DictPanel == null || DictPanel.Count < num)
			{
				break;
			}
			ImageControl imageControl = DictPanel[num];
			imageControl.BindingPath = multiImageSource.ImageSourceInfo;
			imageControl.ImageSourceInfo = multiImageSource.ImageSourceInfo;
			imageControl.ShapeObjectPath = multiImageSource.ShapeObjectPath;
			imageControl.LayerOverlayInfo1 = multiImageSource.LayerOverlayInfo1;
			imageControl.LayerOverlayInfo2 = multiImageSource.LayerOverlayInfo2;
			imageControl.LayerOverlayInfo3 = multiImageSource.LayerOverlayInfo3;
			imageControl.KeepLastResult = multiImageSource.KeepLastResult;
			imageControl.ShowCross = multiImageSource.ShowCross;
			num++;
		}
	}

	private void InitMultiImageFromData()
	{
		try
		{
			MultiImageSources = XElement.Parse(MultiImageData.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataMultiImageItem>>();
			if (MultiImageSources != null)
			{
				InitMultiImageSources(MultiImageSources);
				InitImageControl();
				MultiImageSources.PropertyChanged -= MultiImageSources_PropertyChanged;
				MultiImageSources.PropertyChanged += MultiImageSources_PropertyChanged;
				MultiImageSources.CollectionChanged -= MultiImageSources_CollectionChanged;
				MultiImageSources.CollectionChanged += MultiImageSources_CollectionChanged;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public void InitGrid(Grid grid, int nums)
	{
		OriginalGrid = grid;
		MaxNums = nums;
		DictPanel = new Dictionary<int, ImageControl>();
		for (int i = 0; i < MaxNums; i++)
		{
			ImageControl value = new ImageControl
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
		case ImageViewBoxSplit.Split3x3:
			SetModelByColumnAndRow(3, 3);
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
		case "3x3":
		case "Split3x3":
			result = ImageViewBoxSplit.Split3x3;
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
				ImageControl element = DictPanel[num];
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
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void InitMultiImageSources(ExpandableCollection<DataMultiImageItem> MultiImageSources)
	{
		if (MultiImageSources.Count == 0 || MultiImageSources.Count != OriginalGrid.Children.Count)
		{
			return;
		}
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
			ImageControl imageControl = OriginalGrid.Children[i] as ImageControl;
			imageControl.SetBinding(ImageControl.CrossThicknessProperty, binding2);
			imageControl.SetBinding(ImageControl.HorizontalOffsetProperty, binding3);
			imageControl.SetBinding(ImageControl.VerticalOffsetProperty, binding4);
			imageControl.SetBinding(ImageControl.ImageControlNameProperty, binding5);
			imageControl.DataContext = MultiImageSources[i];
			imageControl.SetBinding(ImageControl.CrossBrushProperty, new Binding("CrossBrush")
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
			ImageControl element = showSingelPage.Content as ImageControl;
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
					if (uIElement != null && uIElement is ImageControl)
					{
						OriginalGrid.Children.Remove(uIElement);
						showSingelPage.Content = uIElement;
						showSingelPage.Tag = (uIElement as ImageControl)._imageIndex;
						showSingelPage.Visibility = Visibility.Visible;
					}
				}
			}
			else if (showSingelPage.Visibility == Visibility.Visible && showSingelPage.Content != null && int.TryParse(showSingelPage.Tag.ToString(), out result))
			{
				ImageControl element = showSingelPage.Content as ImageControl;
				showSingelPage.Content = null;
				showSingelPage.Tag = null;
				showSingelPage.Visibility = Visibility.Hidden;
				OriginalGrid.Children.Insert(result, element);
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public override void CleanBindingInfo()
	{
		base.CleanBindingInfo();
		if (!IsDesignMode || _multiImageSources == null)
		{
			return;
		}
		foreach (DataMultiImageItem multiImageSource in _multiImageSources)
		{
			if (!string.IsNullOrWhiteSpace(multiImageSource.ImageSourceInfo))
			{
				multiImageSource.ClearInfo();
			}
		}
		_MultiImageData = _multiImageSources.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("MultiImageData", _MultiImageData);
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
