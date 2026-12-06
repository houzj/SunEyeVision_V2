using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public partial class SliderArrange : SliderArrangeBase, IComponentConnector, IStyleConnector
{
	private double verticalOffset;

	private double horizontalOffset;

	public SliderArrange()
	{
		InitializeComponent();
	}

	private void PART_Popup_Opened(object sender, EventArgs e)
	{
		SilderWidth = (int)ToBtn.ActualWidth;
		ClipSilder();
		try
		{
			for (DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)sender); parent != null; parent = VisualTreeHelper.GetParent(parent))
			{
				if (parent is ScrollViewer scrollViewer)
				{
					verticalOffset = 0.0;
					horizontalOffset = 0.0;
					scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
					scrollViewer.ScrollChanged += ScrollViewer_ScrollChanged;
					break;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void PART_Popup_GotFocus(object sender, RoutedEventArgs e)
	{
		ToBtn.IsChecked = true;
	}

	private void PART_Popup_LostFocus(object sender, RoutedEventArgs e)
	{
		ToBtn.IsChecked = false;
	}

	private void T1_GotFocus(object sender, RoutedEventArgs e)
	{
		ToBtn.IsChecked = true;
	}

	private new void T1_LostFocus(object sender, RoutedEventArgs e)
	{
		base.T1_LostFocus(sender, e);
		ToBtn.IsChecked = false;
	}

	private void T2_GotFocus(object sender, RoutedEventArgs e)
	{
		ToBtn.IsChecked = true;
	}

	private new void T2_LostFocus(object sender, RoutedEventArgs e)
	{
		base.T2_LostFocus(sender, e);
		ToBtn.IsChecked = false;
	}

	private void NumericControl_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyStates == Keyboard.GetKeyStates(Key.Return))
		{
			ToBtn.Focus();
			ToBtn.IsChecked = false;
		}
	}

	private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		verticalOffset += Math.Abs(e.VerticalChange);
		horizontalOffset += Math.Abs(e.HorizontalChange);
		if (sender is ScrollViewer && (verticalOffset > 3.0 || horizontalOffset > 3.0) && ToBtn.IsChecked == true)
		{
			ToBtn.Focus();
			ToBtn.IsChecked = false;
		}
	}

	private void PART_Popup_Closed(object sender, EventArgs e)
	{
		try
		{
			for (DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)sender); parent != null; parent = VisualTreeHelper.GetParent(parent))
			{
				if (parent is ScrollViewer scrollViewer)
				{
					scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
					break;
				}
			}
		}
		catch (Exception)
		{
		}
	}

}
