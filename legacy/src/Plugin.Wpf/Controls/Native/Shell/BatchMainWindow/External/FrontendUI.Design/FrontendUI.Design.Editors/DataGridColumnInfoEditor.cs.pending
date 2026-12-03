using System.Windows;
using CustomEditor;
using FrontendUI.Design.Editors.FrameEditor;
using HandyControl.Controls;

namespace FrontendUI.Design.Editors;

internal class DataGridColumnInfoEditor : CustomEditorBase
{
	private DataGridColumnInfoEditorUserControl _win;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		DataGridColoumInfos dataContext = (propertyItem.Value as DataGridColoumInfos).Clone() as DataGridColoumInfos;
		_win = new DataGridColumnInfoEditorUserControl
		{
			Height = 260.0,
			Width = 300.0
		};
		_win.DataContext = dataContext;
		return _win;
	}

	public override object GetResult()
	{
		return _win.DataContext;
	}
}
