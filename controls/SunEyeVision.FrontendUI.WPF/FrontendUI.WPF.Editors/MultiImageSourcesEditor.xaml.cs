using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[TypeEditor(typeof(MultiImageSourcesEditorType))]
public partial class MultiImageSourcesEditor : UserControl, IComponentConnector
{
	public MultiImageSourcesEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val != null && val.FirstProperty != null && val.FirstProperty.DesignItem != null && val.FirstProperty.DesignItem.Component is MultiImageControl)
		{
			object value = val.Value;
			MultiImageSourcesEditorDialog multiImageSourcesEditorDialog = new MultiImageSourcesEditorDialog();
			multiImageSourcesEditorDialog.DataContext = value;
			if ((!multiImageSourcesEditorDialog.ShowDialog()) ?? false)
			{
			}
		}
	}
}
