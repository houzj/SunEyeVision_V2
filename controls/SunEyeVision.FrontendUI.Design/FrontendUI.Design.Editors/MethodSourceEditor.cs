using System.Collections.Generic;
using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Editors.FrameEditor;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class MethodSourceEditor : CustomEditorBase
{
	private ListSourceUserControl _listControl;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (PropertyItemA?.DataSourceObj is MethodButton)
		{
			if (!(propertyItem.DataSourceObj is FrameworkElement fe))
			{
				return null;
			}
			DesignContext dc = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
			_listControl = new ListSourceUserControl();
			ButtonMethodSourceListModel buttonMethodSourceListModel = new ButtonMethodSourceListModel(dc);
			if (propertyItem.Value is List<MothodButtonFuncInfo> list)
			{
				foreach (MothodButtonFuncInfo item in list)
				{
					if (item != null)
					{
						ButtonMethodSourceModel buttonMethodSourceModel = new ButtonMethodSourceModel(dc);
						buttonMethodSourceModel.CurSelectedMethodType = item.CurSelectedMethodType;
						buttonMethodSourceModel.ItemData = item;
						buttonMethodSourceModel.CurValueA = item.ToString();
						buttonMethodSourceModel.MothedModuleInfo.CurSelectedModuleFullName = item.CurSelectedModuleFullName;
						buttonMethodSourceModel.MothedModuleInfo.CurSelectedModuleCommand = item.CurSelectedModuleCommand;
						buttonMethodSourceModel.ParameterA = ((item.ParameterA == null) ? "" : item.ParameterA.ToString());
						buttonMethodSourceModel.SetParentNode(buttonMethodSourceListModel);
						buttonMethodSourceListModel.SourceListA.Add(buttonMethodSourceModel);
					}
				}
			}
			_listControl.DataContext = buttonMethodSourceListModel;
			MethodSourceEditorDialog methodSourceEditorDialog = new MethodSourceEditorDialog();
			methodSourceEditorDialog.content.Content = _listControl;
			if (methodSourceEditorDialog.ShowDialog() ?? true)
			{
				object result = GetResult();
				if (result != null)
				{
					UpdateNewValue(result);
				}
			}
		}
		return null;
	}

	public new object GetResult()
	{
		if (!(_listControl.DataContext is ButtonMethodSourceListModel buttonMethodSourceListModel))
		{
			return null;
		}
		List<MothodButtonFuncInfo> list = new List<MothodButtonFuncInfo>();
		foreach (SingleItemDataModel sourceListum in buttonMethodSourceListModel.SourceListA)
		{
			if (sourceListum is ButtonMethodSourceModel buttonMethodSourceModel && !string.IsNullOrWhiteSpace(buttonMethodSourceModel.CurValueA) && buttonMethodSourceModel.ItemData is MothodButtonFuncInfo mothodButtonFuncInfo)
			{
				mothodButtonFuncInfo.ParameterA = ((buttonMethodSourceModel.ParameterA == null) ? "" : buttonMethodSourceModel.ParameterA);
				mothodButtonFuncInfo.CurSelectedMethodType = buttonMethodSourceModel.CurSelectedMethodType;
				mothodButtonFuncInfo.CurSelectedModuleFullName = buttonMethodSourceModel.MothedModuleInfo.CurSelectedModuleFullName;
				mothodButtonFuncInfo.CurSelectedModuleCommand = buttonMethodSourceModel.MothedModuleInfo.CurSelectedModuleCommand;
				list.Add(mothodButtonFuncInfo);
			}
		}
		return list;
	}
}
