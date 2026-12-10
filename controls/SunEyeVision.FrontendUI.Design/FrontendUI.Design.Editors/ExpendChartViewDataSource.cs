using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Xml;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class ExpendChartViewDataSource : CustomEditorBase
{
	private ExpandChartDataSourceEditUserControl _win;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		_win = new ExpandChartDataSourceEditUserControl
		{
			Height = 260.0,
			Width = 300.0
		};
		object dataContext = (propertyItem.Value as BaseNode)?.Clone();
		_win.DataContext = dataContext;
		return _win;
	}

	public override object GetResult()
	{
		return _win.DataContext;
	}
}
