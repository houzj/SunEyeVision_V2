using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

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

	private bool isClickButton;

	private ResourceDictionary ButtonResourceDictionary
	{
		get
		{
			if (_ResourceDictionary == null)
			{
				Uri resourceLocator = new Uri("/SunEyeVision.Frontend.Controls;component/Themes/Generic.xaml", UriKind.Relative);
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

	public bool IsConfirmed { get; set; }

	private static void MainControlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as ConfirmBaseWindow).OnMainControlChanged();
	}

	private void OnMainControlChanged()
	{
		if (MainControl != null)
		{
			mainGrid.Children.Add(MainControl);
			Width = MainControl.Width;
			Height = MainControl.Height;
			MainControl.Width = double.NaN;
			MainControl.Height = double.NaN;
		}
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
		FWButton fWButton = new FWButton
		{
			Width = 66.0,
			Height = 24.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0),
			IsDefault = true
		};
		fWButton.SetBinding(UIElement.VisibilityProperty, new Binding("ConfirmVisible")
		{
			Source = this
		});
		fWButton.SetResourceReference(ContentControl.ContentProperty, "Confirm");
		fWButton.Click += ConfirmButton_Click;
		FWButton fWButton2 = new FWButton
		{
			Width = 66.0,
			Height = 24.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0)
		};
		fWButton2.SetBinding(UIElement.VisibilityProperty, new Binding("CancelVisible")
		{
			Source = this
		});
		fWButton2.SetResourceReference(ContentControl.ContentProperty, "Lang_Msg_Cancel");
		fWButton2.Click += CancelButton_Click;
		object value = ButtonResourceDictionary?["FW_Normal_Button_Style"];
		fWButton.SetValue(FrameworkElement.StyleProperty, value);
		fWButton2.SetValue(FrameworkElement.StyleProperty, value);
		stackPanel.Children.Add(fWButton2);
		stackPanel.Children.Add(fWButton);
		Border border = new Border
		{
			Background = (Brush)new BrushConverter().ConvertFromString("#E4E5E7")
		};
		Grid.SetRow(border, 1);
		border.Child = stackPanel;
		mainGrid.Children.Add(border);
		AddChild(mainGrid);
		Closing += ConfirmBaseWindow_Closing;
	}

	private void ConfirmBaseWindow_Closing(object sender, CancelEventArgs e)
	{
		if (!isClickButton)
		{
			IsConfirmed = false;
		}
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		IsConfirmed = false;
		isClickButton = true;
		Close();
		isClickButton = false;
	}

	private void ConfirmButton_Click(object sender, RoutedEventArgs e)
	{
		IsConfirmed = true;
		isClickButton = true;
		Close();
		isClickButton = false;
	}
}
