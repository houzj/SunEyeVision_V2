using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SunEyeVision.Frontend.Controls;

public class FwContextMenu : ContextMenu
{
	public static readonly DependencyProperty OpenCommandProperty;

	public ICommand OpenCommand
	{
		get
		{
			return (ICommand)GetValue(OpenCommandProperty);
		}
		set
		{
			SetValue(OpenCommandProperty, value);
		}
	}

	static FwContextMenu()
	{
		OpenCommandProperty = DependencyProperty.Register("OpenCommand", typeof(ICommand), typeof(FwContextMenu), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FwContextMenu), new FrameworkPropertyMetadata(typeof(FwContextMenu)));
	}

	public FwContextMenu()
	{
		Opened += (object s, RoutedEventArgs e) =>
		{
			if (OpenCommand != null)
			{
				OpenCommand.Execute(this);
			}
		};
	}
}
