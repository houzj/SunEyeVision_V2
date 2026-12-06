using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.CustomEditor;

namespace SunEyeVision.PropertyGrid.Controls;

public class MultiSelectorEditor : CustomEditorBase
{
	private MultiSelectionUsercontrol _win;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		_win = new MultiSelectionUsercontrol
		{
			Width = 200.0,
			Height = 200.0
		};
		_win.DataContext = new MultiCheckViewModel(GetEnumEntrys(propertyItem), propertyItem.Value as string);
		Binding binding = new Binding(propertyItem.PropertyName)
		{
			Source = propertyItem.DataSourceObj,
			Converter = GetConverter(propertyItem),
			Mode = BindingMode.TwoWay
		};
		ValidateRuleCheck(propertyItem, binding, _win);
		if (CreateElementToolA is CustomCreateDropDownModeElement customCreateDropDownModeElement)
		{
			customCreateDropDownModeElement._popUp.Opened += _popUp_Opened;
		}
		return _win;
	}

	private void _popUp_Opened(object sender, System.EventArgs e)
	{
		_win.DataContext = new MultiCheckViewModel(GetEnumEntrys(PropertyItemA), PropertyItemA.Value as string);
	}

	public override void Dispose()
	{
		if (CreateElementToolA is CustomCreateDropDownModeElement customCreateDropDownModeElement)
		{
			customCreateDropDownModeElement._popUp.Opened -= _popUp_Opened;
		}
		base.Dispose();
	}

	public override object GetResult()
	{
		return (_win.DataContext as MultiCheckViewModel)?.GetResult();
	}

	public virtual List<string> GetEnumEntrys(PropertyItem propertyItem)
	{
		return null;
	}
}
