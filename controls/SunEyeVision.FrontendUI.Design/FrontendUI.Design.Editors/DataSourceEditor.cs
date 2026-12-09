using System;
using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Editors.FrameEditor;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class DataSourceEditor : CustomEditorBase
{
	private const string readonlyType = "readonly";

	private ImageTreeView _treeView;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override bool StaysOpen { get; } = true;

	public override bool AllowsTransparency { get; } = false;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (!(propertyItem.DataSourceObj is IDataSourceType { ValueType: not null, ValueType: not "readonly" } dataSourceType))
		{
			return null;
		}
		if (!(propertyItem.DataSourceObj is FrameworkElement control))
		{
			return null;
		}
		if (_treeView == null)
		{
			_treeView = new ImageTreeView(dataSourceType.ValueType, control);
			_treeView.Height = 500;
			_treeView.Width = 300;
			_treeView.SelectedChanged += _treeView_SelectedChanged;
			_treeView.MouseLeave += (object s, EventArgs e) =>
			{
				IsOpen = false;
			};
		}
		DataSourceUserControl dataSourceUserControl = new DataSourceUserControl();
		dataSourceUserControl.winforHost.Child = _treeView;
		return dataSourceUserControl;
	}

	private void _treeView_SelectedChanged(object sender, EventArgs e)
	{
		IsOpen = false;
	}

	public override object GetResult()
	{
		return _treeView.SelectedValue;
	}
}
