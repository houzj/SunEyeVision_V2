using System.Windows;
using CustomEditor;
using FrontendUI.Design.Controls;
using HandyControl.Controls;

namespace FrontendUI.Design.Editors;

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
