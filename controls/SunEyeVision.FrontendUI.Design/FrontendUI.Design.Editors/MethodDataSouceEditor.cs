using System.Collections.Generic;
using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Editors.FrameEditor;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class MethodDataSouceEditor : CustomEditorBase
{
	private ListSourceUserControl _win;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.DropDown;

	public override FrameworkElement CustomEditUI(PropertyItem propertyItem)
	{
		if (!(propertyItem.DataSourceObj is FrameworkElement fe))
		{
			return null;
		}
		DesignContext dc = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		_win = new ListSourceUserControl
		{
			Height = 260.0,
			Width = 300.0
		};
		ButtonMethodSourceListModel buttonMethodSourceListModel = new ButtonMethodSourceListModel(dc);
		if (propertyItem.Value is List<FuncInfo> list)
		{
			foreach (FuncInfo item in list)
			{
				ButtonMethodSourceModel buttonMethodSourceModel = new ButtonMethodSourceModel(dc);
				buttonMethodSourceModel.ParameterA = item.ParameterA.ToString();
				buttonMethodSourceModel.ItemData = item;
				buttonMethodSourceModel.SetParentNode(buttonMethodSourceListModel);
				buttonMethodSourceListModel.SourceListA.Add(buttonMethodSourceModel);
			}
		}
		_win.DataContext = buttonMethodSourceListModel;
		return _win;
	}

	public override object GetResult()
	{
		if (!(_win.DataContext is ButtonMethodSourceListModel buttonMethodSourceListModel))
		{
			return null;
		}
		List<FuncInfo> list = new List<FuncInfo>();
		foreach (SingleItemDataModel sourceListum in buttonMethodSourceListModel.SourceListA)
		{
			if (sourceListum is ButtonMethodSourceModel { ItemData: not null } buttonMethodSourceModel)
			{
				FuncInfo funcInfo = buttonMethodSourceModel.ItemData as FuncInfo;
				funcInfo.ParameterA = ((buttonMethodSourceModel.ParameterA == null) ? "" : buttonMethodSourceModel.ParameterA);
				list.Add(funcInfo);
			}
		}
		return list;
	}
}
