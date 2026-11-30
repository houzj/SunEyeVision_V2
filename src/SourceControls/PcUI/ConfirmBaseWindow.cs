using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.SourceCommon.PcUI.Common;

[ContentProperty("MainControl")]
public class ConfirmBaseWindow : BaseWindow
{
	private static ResourceDictionary _ResourceDictionary;

	public static readonly DependencyProperty MainControlProperty = DependencyProperty.Register("MainControl", typeof(FrameworkElement), typeof(ConfirmBaseWindow), new PropertyMetadata(null, MainControlChanged));

	public static readonly DependencyProperty CancelVisibleProperty = DependencyProperty.Register("CancelVisible", typeof(Visibility), typeof(ConfirmBaseWindow), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty ConfirmVisibleProperty = DependencyProperty.Register("ConfirmVisible", typeof(Visibility), typeof(ConfirmBaseWindow), new PropertyMetadata(Visibility.Visible));

	private Grid mainGrid = new Grid
	{
		Background = Brushes.Transparent,
		Focusable = true
	};

	private ResourceDictionary ButtonResourceDictionary
	{
		get
		{
			if (_ResourceDictionary == null)
			{
				Uri resourceLocator = new Uri("/Apps.Style;component/ButtonStyle/BottomButtonStyle.xaml", UriKind.Relative);
				_ResourceDictionary = (ResourceDictionary)Application.LoadComponent(resourceLocator);
			}
			return _ResourceDictionary;
		}
	}

	public FrameworkElement MainControl
	{
		get
		{
			return (FrameworkElement)GetValue(MainControlProperty);
		}
		set
		{
			SetValue(MainControlProperty, value);
		}
	}

	public Visibility CancelVisible
	{
		get
		{
			return (Visibility)GetValue(CancelVisibleProperty);
		}
		set
		{
			SetValue(CancelVisibleProperty, Visibility);
		}
	}

	public Visibility ConfirmVisible
	{
		get
		{
			return (Visibility)GetValue(ConfirmVisibleProperty);
		}
		set
		{
			SetValue(ConfirmVisibleProperty, value);
		}
	}

	private static void MainControlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ConfirmBaseWindow).OnMainControlChanged();
	}

	private void OnMainControlChanged()
	{
		if (MainControl != null)
		{
			if (MainControl.IsInitialized)
			{
				MainControl_Initialized(null, null);
			}
			else
			{
				MainControl.Initialized += MainControl_Initialized;
			}
		}
	}

	private void MainControl_Initialized(object sender, EventArgs e)
	{
		MainControl.Initialized -= MainControl_Initialized;
		mainGrid.Children.Add(MainControl);
		if (!double.IsNaN(MainControl.Width) && !double.IsNaN(MainControl.Width))
		{
			Width = MainControl.Width;
			Height = MainControl.Height;
			MainControl.Width = double.NaN;
			MainControl.Height = double.NaN;
		}
		else if (MainControl is ContentControl contentControl)
		{
			contentControl.Loaded += ContentControl_Loaded;
		}
	}

	private void ContentControl_Loaded(object sender, RoutedEventArgs e)
	{
		ContentControl contentControl = sender as ContentControl;
		contentControl.Loaded -= ContentControl_Loaded;
		FrameworkElement frameworkElement = VisualTreeHelper.GetChild(VisualTreeHelper.GetChild(contentControl, 0), 0) as FrameworkElement;
		Width = frameworkElement.Width;
		Height = frameworkElement.Height;
		frameworkElement.Width = double.NaN;
		frameworkElement.Height = double.NaN;
	}

	public ConfirmBaseWindow()
	{
		mainGrid.MouseDown += (object s, MouseButtonEventArgs e) =>
		{
			mainGrid.Focus();
		};
		mainGrid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		mainGrid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(34.0)
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			FlowDirection = FlowDirection.RightToLeft,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		Button button = new Button
		{
			Width = 66.0,
			Height = 24.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0)
		};
		button.SetBinding(UIElement.VisibilityProperty, new Binding("ConfirmVisible")
		{
			Source = this
		});
		button.SetValue(ContentControl.ContentProperty, AppLocalizationService.GetLang("Confirm"));
		button.Click += ConfirmButton_Click;
		Button button2 = new Button
		{
			Width = 66.0,
			Height = 24.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0)
		};
		button2.SetBinding(UIElement.VisibilityProperty, new Binding("CancelVisible")
		{
			Source = this
		});
		button2.SetValue(ContentControl.ContentProperty, AppLocalizationService.GetLang("Lang_Msg_Cancel"));
		button2.Click += CancelButton_Click;
		object value = ButtonResourceDictionary?["BottomButtonStyle"];
		button.SetValue(FrameworkElement.StyleProperty, value);
		button2.SetValue(FrameworkElement.StyleProperty, value);
		stackPanel.Children.Add(button2);
		stackPanel.Children.Add(button);
		Border border = new Border
		{
			Background = (Brush)new BrushConverter().ConvertFromString("#E4E5E7")
		};
		Grid.SetRow(border, 1);
		border.Child = stackPanel;
		mainGrid.Children.Add(border);
		AddChild(mainGrid);
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void ConfirmButton_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
	}
}
