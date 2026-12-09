using System.Windows;
using System.Windows.Data;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.View;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class DeviceStateEditor : TemplateEditorBase
{
	private DeviceSelectPanel pannel;

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
		base.CreateBinding(propertyItem, element);
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		pannel = new DeviceSelectPanel();
		DeviceManagerHelper deviceManagerHelper = new DeviceManagerHelper();
		pannel.SetBinding(DeviceSelectPanel.ItemsSourceProperty, new Binding("DeviceItems")
		{
			Source = deviceManagerHelper
		});
		deviceManagerHelper.SelectedDeviceChanged += Data_SelectedDeviceChanged;
		return pannel;
	}

	private void Data_SelectedDeviceChanged(object sender, string e)
	{
		pannel.BindingPath = e;
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return DeviceSelectPanel.BindingPathProperty;
	}
}
