using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.FrontendUI.Design.Controls;

public partial class ImageListPanel : Control, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	private const double ImageItemWidth = 76.0;

	private int curScrollOffset = 0;

	private double curActualWidth = 0.0;

	private ScrollViewer scrollViewer = null;

	private Thread refreshImageThread = null;

	private object mutexrefreshImageThread = new object();

	private int dataNumForReceiveStore = 0;

	private int dataNumForSendStore = 0;

	private const int maxStoreLen = 1000;

	private int[] forReceiveStore = new int[1000];

	private int[] forSendStore = new int[1000];

	public static readonly DependencyProperty CurSelectedItemProperty = DependencyProperty.Register("CurSelectedItem", typeof(ImageListBase), typeof(ImageListPanel), new PropertyMetadata(null));

	public static readonly DependencyProperty CurSelectedIndexProperty = DependencyProperty.Register("CurSelectedIndex", typeof(int), typeof(ImageListPanel), new PropertyMetadata(-1));

	public static readonly DependencyProperty ImageListProperty = DependencyProperty.Register("ImageList", typeof(ObservableCollection<ImageListBase>), typeof(ImageListPanel), new PropertyMetadata(null));

	private int CurImageIndex = -1;

	public static readonly DependencyProperty ImageSourceParentControlProperty = DependencyProperty.Register("ImageSourceParentControl", typeof(object), typeof(ImageListPanel), new PropertyMetadata(null));

	public static readonly DependencyProperty ShapeListParentControlProperty = DependencyProperty.Register("ShapeListParentControl", typeof(ObservableCollection<object>), typeof(ImageListPanel), new PropertyMetadata(null));

	public ImageListBase CurSelectedItem
	{
		get
		{
			return (ImageListBase)GetValue(CurSelectedItemProperty);
		}
		set
		{
			SetValue(CurSelectedItemProperty, value);
		}
	}

	public int CurSelectedIndex
	{
		get
		{
			return (int)GetValue(CurSelectedIndexProperty);
		}
		set
		{
			SetValue(CurSelectedIndexProperty, value);
		}
	}

	public int ImageCount => Enumerable.Count(ImageList);

	public ObservableCollection<ImageListBase> ImageList
	{
		get
		{
			return (ObservableCollection<ImageListBase>)GetValue(ImageListProperty);
		}
		set
		{
			SetValue(ImageListProperty, value);
		}
	}

	public int CurImageIndexT
	{
		get
		{
			return CurImageIndex + 1;
		}
		set
		{
			CurImageIndex = value - 1;
			NotifyPropertyChanged("CurImageIndexT");
		}
	}

	public object ImageSourceParentControl
	{
		get
		{
			return GetValue(ImageSourceParentControlProperty);
		}
		set
		{
			SetValue(ImageSourceParentControlProperty, value);
		}
	}

	public ObservableCollection<object> ShapeListParentControl
	{
		get
		{
			return (ObservableCollection<object>)GetValue(ShapeListParentControlProperty);
		}
		set
		{
			SetValue(ShapeListParentControlProperty, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ImageListPanel()
	{
		InitializeComponent();
		ImageList = new ObservableCollection<ImageListBase>();
		ShapeListParentControl = new ObservableCollection<object>();
	}

	~ImageListPanel()
	{
	}

	public void NotifyPropertyChanged(string propname)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propname));
	}

	private static void ImageListPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ImageListPanel imageListPanel = (ImageListPanel)d;
		imageListPanel.NotifyPropertyChanged("ImageCount");
	}

	public void ImageListPanelDispose()
	{
		((IDisposable)CurSelectedItem)?.Dispose();
		CurSelectedItem = null;
		if (ImageList == null)
		{
			return;
		}
		foreach (ImageListBase image in ImageList)
		{
			((IDisposable)image)?.Dispose();
		}
		ImageList.Clear();
		ImageList = null;
	}

	private void FirstImage_Click(object sender, RoutedEventArgs e)
	{
		CurSelectedIndex = -1;
	}

	protected void lst_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (CurSelectedItem != null)
			{
				if (CurSelectedItem.ImageSource?.Buffer == null)
				{
					ImageSourceParentControl = null;
				}
				else
				{
					ImageSourceParentControl = CurSelectedItem.ImageSource;
				}
				ShapeListParentControl = CurSelectedItem.OShapeListObject;
			}
		}
		catch (SevCoreException)
		{
		}
		catch (Exception ex2)
		{
			SevMessageBox.Show(ex2.ToString(), MessageIcons.Error);
		}
	}

	protected void lst_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error(ex.Message);
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer scrollViewer)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableWidth, scrollViewer.HorizontalOffset + num) : Math.Max(0.0, scrollViewer.HorizontalOffset - num));
			if (num2 != scrollViewer.HorizontalOffset)
			{
				scrollViewer.ScrollToHorizontalOffset(num2);
				e.Handled = true;
			}
		}
	}

	private void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		ImageListBase imageListBase;
		if (sender is System.Windows.Controls.CheckBox checkBox && (imageListBase = checkBox.Tag as ImageListBase) == null)
		{
		}
	}

	private void ListBoxItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is ListBoxItem { IsSelected: not false } listBoxItem)
		{
			listBoxItem.IsSelected = false;
			e.Handled = true;
		}
	}
}
