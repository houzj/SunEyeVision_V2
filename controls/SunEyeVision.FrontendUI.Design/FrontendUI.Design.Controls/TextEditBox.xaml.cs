using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Tool;
using ICSharpCode.WpfDesign.Interfaces;

namespace SunEyeVision.FrontendUI.Design.Controls;

public partial class TextEditBox : UserControl, ITextEditBox, IComponentConnector
{
	public static readonly DependencyProperty ContentDataProperty = DependencyProperty.Register("ContentData", typeof(object), typeof(TextEditBox), new PropertyMetadata(null));

	private Panel _pannel;

	private ScrollViewer _scrollViewer;

	public static readonly DependencyProperty IsShowGridOutlineBorderProperty = DependencyProperty.Register("IsShowGridOutlineBorder", typeof(bool), typeof(TextEditBox), new PropertyMetadata(true));

	public static readonly DependencyProperty DocStringProperty = DependencyProperty.Register("DocString", typeof(string), typeof(TextEditBox), new PropertyMetadata(null, DocStringChanged));

	private Dictionary<string, FrameworkElement> dic = new Dictionary<string, FrameworkElement>();

	private Dictionary<string, int> dicCount = new Dictionary<string, int>();

	public object ContentData
	{
		get
		{
			return GetValue(ContentDataProperty);
		}
		set
		{
			SetValue(ContentDataProperty, value);
		}
	}

	public bool IsShowGridOutlineBorder
	{
		get
		{
			return (bool)GetValue(IsShowGridOutlineBorderProperty);
		}
		set
		{
			SetValue(IsShowGridOutlineBorderProperty, value);
		}
	}

	public string DocString
	{
		get
		{
			return (string)GetValue(DocStringProperty);
		}
		set
		{
			SetValue(DocStringProperty, value);
		}
	}

	private static void DocStringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as TextEditBox).OnDocStringChanged();
	}

	private void OnDocStringChanged(bool CheckMD5 = true)
	{
		disposeExpendViewboxesControl();
		disposeCustomControl();
		if (_pannel != null && _pannel.Children.Count > 0)
		{
			FrameworkElement frameworkElement = _pannel.Children[0] as FrameworkElement;
			(frameworkElement as Panel)?.Children.Clear();
			frameworkElement?.SetBinding(FrameworkElement.DataContextProperty, new Binding("ContentData")
			{
				Source = null
			});
		}
		_pannel?.Children.Clear();
		if (string.IsNullOrEmpty(DocString))
		{
			return;
		}
		try
		{
			FrameworkElement frameworkElement2 = (FrameworkElement)XamlReader.Parse(DocString);
			if (frameworkElement2 is Root root)
			{
				root.ShowOutLineBorder = IsShowGridOutlineBorder;
			}
			if (frameworkElement2 == null)
			{
				return;
			}
			if (isAllAutoStrechControl(frameworkElement2))
			{
				_pannel = new Grid();
				Content = _pannel;
				frameworkElement2.HorizontalAlignment = HorizontalAlignment.Stretch;
				frameworkElement2.VerticalAlignment = VerticalAlignment.Stretch;
				frameworkElement2.Width = double.NaN;
				frameworkElement2.Height = double.NaN;
			}
			else
			{
				if (_scrollViewer == null)
				{
					_scrollViewer = new ScrollViewer
					{
						VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
						HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
					};
					_scrollViewer.Style = (Style)FindResource("RecScrollViewer");
					_scrollViewer.HorizontalAlignment = HorizontalAlignment.Left;
					_scrollViewer.VerticalAlignment = VerticalAlignment.Top;
				}
				_pannel = new Canvas();
				_scrollViewer.Content = _pannel;
				_pannel.HorizontalAlignment = HorizontalAlignment.Left;
				_pannel.VerticalAlignment = VerticalAlignment.Top;
				Content = _scrollViewer;
				frameworkElement2.HorizontalAlignment = HorizontalAlignment.Left;
				frameworkElement2.VerticalAlignment = VerticalAlignment.Top;
				_pannel.Width = frameworkElement2.Width;
				_pannel.Height = frameworkElement2.Height;
			}
			frameworkElement2.SetBinding(FrameworkElement.DataContextProperty, new Binding("ContentData")
			{
				Source = this
			});
			_pannel.Children.Add(frameworkElement2);
		}
		catch (Exception ex)
		{
			FwMessageBox.Show("解析xaml文本出错:" + ex.ToString());
		}
	}

	private void disposeExpendViewboxesControl()
	{
		List<IViewLayoutDataControl> expendViewBoxeControl = GetExpendViewBoxeControl();
		foreach (IViewLayoutDataControl item in expendViewBoxeControl)
		{
			(item as IDisposable)?.Dispose();
		}
	}

	private void disposeCustomControl()
	{
		List<CustomControl> customControl = GetCustomControl();
		foreach (CustomControl item in customControl)
		{
			((IDesignerCustomControl)item)?.Dispose();
		}
	}

	public List<IViewLayoutDataControl> GetExpendViewBoxeControl()
	{
		return CommonMethod.GetVisualChildControlsByType<IViewLayoutDataControl>(_pannel);
	}

	public List<CustomControl> GetCustomControl()
	{
		return CommonMethod.GetVisualChildControlsByType<CustomControl>(_pannel);
	}

	public void CheckDataSouce()
	{
		List<IUIDegisnCheckDataSouce> visualChildControlsByType = CommonMethod.GetVisualChildControlsByType<IUIDegisnCheckDataSouce>(_pannel);
		if (visualChildControlsByType == null)
		{
			return;
		}
		foreach (IUIDegisnCheckDataSouce item in visualChildControlsByType)
		{
			item.CheckDataSouce();
		}
	}

	public new void IsVisibleChanged(bool bIsVisible)
	{
		List<CustomControl> customControl = GetCustomControl();
		if (customControl == null)
		{
			return;
		}
		foreach (CustomControl item in customControl)
		{
			((IDesignerCustomControl)item)?.IsVisibleChanged(bIsVisible);
		}
	}

	public TextEditBox()
	{
		InitializeComponent();
	}

	private bool isAllAutoStrechControl(FrameworkElement parentControl)
	{
		if (parentControl == null)
		{
			return false;
		}
		foreach (FrameworkElement item in LogicalTreeHelper.GetChildren(parentControl).OfType<FrameworkElement>())
		{
			if (SingletonBase<ToolBoxHelper>.Instance.IsControlTypeInToolBoxItems(item))
			{
				IAutoStretchBehavior val;
				if ((val = (IAutoStretchBehavior)(object)((item is IAutoStretchBehavior) ? item : null)) == null)
				{
					return false;
				}
				if (!val.AutoStrechA)
				{
					return false;
				}
			}
			if (!isAllAutoStrechControl(item))
			{
				return false;
			}
		}
		return true;
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		DataContextChanged += TextEditBox_DataContextChanged;
	}

	private void TextEditBox_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	public void Dispose()
	{
		disposeExpendViewboxesControl();
		disposeCustomControl();
		DataContextChanged -= TextEditBox_DataContextChanged;
	}

	public void UpdateEVBLData()
	{
		List<IViewLayoutDataControl> expendViewBoxeControl = GetExpendViewBoxeControl();
		foreach (IViewLayoutDataControl item in expendViewBoxeControl)
		{
			EVBLDataManager.Instance.RemoveDataFromDic(item.ViewLayoutData);
		}
	}

	public void DisposeControls()
	{
		disposeExpendViewboxesControl();
		disposeCustomControl();
		DataContextChanged -= TextEditBox_DataContextChanged;
	}
}
