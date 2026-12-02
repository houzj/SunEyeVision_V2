using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Wpf.DataForUI;

namespace SunEyeVision.Controls.Wpf.Base;

/// <summary>
/// ModifyName.xaml 的交互逻辑
/// </summary>
/// <summary>
/// ModifyName
/// </summary>
public partial class ModifyName : BaseWindow, IComponentConnector
{
	public ModifyName()
	{
		InitializeComponent();
	}

	public ModifyName(SevModuleBaseDecorator decorator)
	{
		InitializeComponent();
		if (decorator is SevModuleDecorator dataContext)
		{
			DataContext = dataContext;
		}
	}

	private void SearchClick(object sender, RoutedEventArgs e)
	{
		DataContext = null;
		Close();
	}
}
