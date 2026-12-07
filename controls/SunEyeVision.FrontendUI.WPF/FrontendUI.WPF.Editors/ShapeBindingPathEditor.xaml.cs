using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[TypeEditor(typeof(ShapeEditorType))]
public partial class ShapeBindingPathEditor : UserControl, IComponentConnector
{
	public ShapeBindingPathEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		if (val != null && val.FirstProperty != null && val.FirstProperty.DesignItem != null && val.FirstProperty.DesignItem.Component is ImageControl imageControl)
		{
			ShapesConfig shapesConfig = new ShapesConfig();
			shapesConfig.SetBinding(ShapesConfig.ConfigCommandProperty, "ShapesConfigCommand");
			shapesConfig.SetBinding(ShapesConfig.ItemsSourceProperty, "ShapeSourceList");
			shapesConfig.DataContext = imageControl;
			shapesConfig.ShowDialog();
			string shapeObjectPath = imageControl.ShapeObjectPath;
			if (shapeObjectPath != null)
			{
				val.FirstProperty.SetValue((object)shapeObjectPath);
			}
		}
	}
}
