using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public partial class ParamListView : ListView, IComponentConnector
{
	private double CustomParamCHWidth = 89.0;

	private double CustomParamENWidth = 170.0;

	private ScrollViewer ListScrollViewer = null;

	public static readonly DependencyProperty ChildLeftWidthProperty = DependencyProperty.Register("ChildLeftWidth", typeof(double), typeof(ParamListView), new PropertyMetadata(89.0));

	public static readonly DependencyProperty ChildMarginProperty = DependencyProperty.Register("ChildMargin", typeof(Thickness), typeof(ParamListView), new PropertyMetadata(new Thickness(34.0, 1.0, 40.0, 0.0)));

	public double ChildLeftWidth
	{
		get
		{
			return (double)GetValue(ChildLeftWidthProperty);
		}
		set
		{
			SetValue(ChildLeftWidthProperty, value);
		}
	}

	public Thickness ChildMargin
	{
		get
		{
			return (Thickness)GetValue(ChildMarginProperty);
		}
		set
		{
			SetValue(ChildMarginProperty, value);
		}
	}

	public ParamListView()
	{
		InitializeComponent();
		ChildLeftWidth = CustomParamCHWidth;
	}

	private void listViewParam_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ScrollViewer listScrollViewer = ListScrollViewer;
		if (listScrollViewer != null)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(listScrollViewer.ScrollableHeight, listScrollViewer.VerticalOffset + num) : Math.Max(0.0, listScrollViewer.VerticalOffset - num));
			if (num2 != listScrollViewer.VerticalOffset)
			{
				listScrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}

	private void listViewParam_Loaded(object sender, RoutedEventArgs e)
	{
		ListScrollViewer = GetScrollViewer(this);
	}

	private static ScrollViewer GetScrollViewer(DependencyObject parent)
	{
		if (parent == null)
		{
			return null;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		ScrollViewer scrollViewer = null;
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child is ScrollViewer scrollViewer2)
			{
				scrollViewer = scrollViewer2;
				break;
			}
		}
		if (scrollViewer != null)
		{
			return scrollViewer;
		}
		return null;
	}
}
