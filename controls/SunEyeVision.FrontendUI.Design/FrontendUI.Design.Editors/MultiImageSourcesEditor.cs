using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class MultiImageSourcesEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (PropertyItemA?.DataSourceObj is MultiImageControl dataContext)
		{
			MultiImageSourcesEditorDialog multiImageSourcesEditorDialog = new MultiImageSourcesEditorDialog
			{
				DataContext = dataContext
			};
			if ((!multiImageSourcesEditorDialog.ShowDialog()) ?? false)
			{
			}
		}
		return null;
	}
}
