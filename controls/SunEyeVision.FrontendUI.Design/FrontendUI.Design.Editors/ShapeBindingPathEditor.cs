using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class ShapeBindingPathEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public ShapeBindingPathEditor()
	{
		BtnClickEvent += ShapeBindingPathEditor_BtnClickEvent;
	}

	private void ShapeBindingPathEditor_BtnClickEvent(object sender, RoutedEventArgs e)
	{
		object obj = PropertyItemA?.DataSourceObj;
		if (obj != null && obj is ImageControl imageControl)
		{
			ShapesConfig shapesConfig = new ShapesConfig();
			shapesConfig.SetBinding(ShapesConfig.ConfigCommandProperty, "ShapesConfigCommand");
			shapesConfig.SetBinding(ShapesConfig.ItemsSourceProperty, "ShapeSourceList");
			shapesConfig.DataContext = imageControl;
			shapesConfig.ShowDialog();
			string shapeObjectPath = imageControl.ShapeObjectPath;
			if (shapeObjectPath != null)
			{
				UpdateNewValue(shapeObjectPath);
			}
		}
	}
}
