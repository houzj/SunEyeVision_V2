using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class TableControlSourcesEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is TableControl tableControl)
		{
			TableControlSourcesEditorDialog tableControlSourcesEditorDialog = new TableControlSourcesEditorDialog
			{
				DataContext = tableControl
			};
			if (tableControlSourcesEditorDialog.ShowDialog() ?? true)
			{
				UpdateNewValue(tableControl.ColumnsData);
			}
		}
		return base.CustomEditUI(pi);
	}
}
