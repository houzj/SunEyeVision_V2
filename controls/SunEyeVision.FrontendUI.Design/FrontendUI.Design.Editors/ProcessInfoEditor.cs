using System;
using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class ProcessInfoEditor : CustomEditorBase
{
	private ProcessInfoEditorControl processInfoEditorControl;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		processInfoEditorControl = new ProcessInfoEditorControl();
		processInfoEditorControl.ListViewMouseDoubleClickEvent += ProcessInfoEditorControl_ListViewMouseDoubleClickEvent;
		return processInfoEditorControl;
	}

	private void ProcessInfoEditorControl_ListViewMouseDoubleClickEvent(object sender, EventArgs e)
	{
		IsOpen = false;
	}

	public override object GetResult()
	{
		if (processInfoEditorControl == null)
		{
			return null;
		}
		return processInfoEditorControl.SelectedItem;
	}
}
