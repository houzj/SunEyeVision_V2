using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class ExpendChartViewConfigEditor : CustomEditorBase
{
	public override bool IsOnlyShowBtn => true;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (propertyItem?.DataSourceObj is ExpendChartControl expendChartControl)
		{
			expendChartControl.OpenViewBoxConfig();
		}
		return null;
	}
}
