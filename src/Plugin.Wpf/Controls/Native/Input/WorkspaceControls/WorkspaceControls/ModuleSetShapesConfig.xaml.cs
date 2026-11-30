using System.Collections;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.Plugin.Wpf.Native.Numeric.Presentation.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls;

/// <summary>
/// ModuleSetShapesConfig.xaml 的交互逻辑
/// </summary>
/// <summary>
/// ModuleSetShapesConfig
/// </summary>
public partial class ModuleSetShapesConfig : BaseWindow, IComponentConnector
{
	public static readonly DependencyProperty ConfigCommandProperty = DependencyProperty.Register("ConfigCommand", typeof(ICommand), typeof(ModuleSetShapesConfig), new PropertyMetadata(null));

	public static readonly DependencyProperty SearchCommandProperty = DependencyProperty.Register("SearchCommand", typeof(ICommand), typeof(ModuleSetShapesConfig), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IList), typeof(ModuleSetShapesConfig), new PropertyMetadata(null));

	public ICommand ConfigCommand
	{
		get
		{
			return (ICommand)GetValue(ConfigCommandProperty);
		}
		set
		{
			SetValue(ConfigCommandProperty, value);
		}
	}

	public ICommand SearchCommand
	{
		get
		{
			return (ICommand)GetValue(SearchCommandProperty);
		}
		set
		{
			SetValue(SearchCommandProperty, value);
		}
	}

	public IList ItemsSource
	{
		get
		{
			return (IList)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public ModuleSetShapesConfig()
	{
		InitializeComponent();
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}

	private void Confirm_Click(object sender, RoutedEventArgs e)
	{
		ConfigCommand?.Execute(ItemsSource);
		DialogResult = true;
	}

	private void Search_Click(object sender, RoutedEventArgs e)
	{
		SearchCommand?.Execute(SearchText.Text);
	}
}
