using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.Design.Extension;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Controls;

[DefaultProperty("Content")]
[ContentProperty("Content")]
public class DockControl : Control, INotifyPropertyChanged
{
	public static readonly DependencyProperty LeftBarProperty;

	public static readonly DependencyProperty RightBarProperty;

	public static readonly DependencyProperty BottomBarProperty;

	public static readonly DependencyProperty ContentProperty;

	public static readonly DependencyProperty IsParamsEditStateProperty;

	public DependencyObject LeftBar
	{
		get
		{
			return (DependencyObject)GetValue(LeftBarProperty);
		}
		set
		{
			SetValue(LeftBarProperty, value);
		}
	}

	public DependencyObject RightBar
	{
		get
		{
			return (DependencyObject)GetValue(RightBarProperty);
		}
		set
		{
			SetValue(RightBarProperty, value);
		}
	}

	public DependencyObject BottomBar
	{
		get
		{
			return (DependencyObject)GetValue(BottomBarProperty);
		}
		set
		{
			SetValue(BottomBarProperty, value);
		}
	}

	public DependencyObject Content
	{
		get
		{
			return (DependencyObject)GetValue(ContentProperty);
		}
		set
		{
			SetValue(ContentProperty, value);
		}
	}

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	static DockControl()
	{
		LeftBarProperty = DependencyProperty.Register("LeftBar", typeof(DependencyObject), typeof(DockControl), new PropertyMetadata(null));
		RightBarProperty = DependencyProperty.Register("RightBar", typeof(DependencyObject), typeof(DockControl), new PropertyMetadata(null));
		BottomBarProperty = DependencyProperty.Register("BottomBar", typeof(DependencyObject), typeof(DockControl), new PropertyMetadata(null));
		ContentProperty = DependencyProperty.Register("Content", typeof(DependencyObject), typeof(DockControl), new PropertyMetadata(null));
		IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(DockControl), new PropertyMetadata(true, OnIsParamsEditStatePropertyChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(DockControl));
	}

	public DockControl()
	{
		SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};{1};{2}", "ResizeThumbExtension", "TopLeftContainerDragHandle", "SelectedElementRectangleExtension"));
	}

	private static void OnIsParamsEditStatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is DockControl dockControl)
		{
			dockControl.OnPropertyChanged("IsParamsEditState");
		}
	}

	protected void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
