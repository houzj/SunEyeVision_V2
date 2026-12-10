using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class ParamArrayEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is ParamSettingsArray paramSettingsArray)
		{
			ParamArrayEditorDialog paramArrayEditorDialog = new ParamArrayEditorDialog(paramSettingsArray.ParamList)
			{
				DataContext = paramSettingsArray
			};
			if (paramArrayEditorDialog.ShowDialog() ?? true)
			{
				paramSettingsArray.ParamList.Clear();
				if (paramArrayEditorDialog.BindItemList != null && paramArrayEditorDialog.BindItemList.Count > 0)
				{
					foreach (ParamItem bindItem in paramArrayEditorDialog.BindItemList)
					{
						paramSettingsArray.ParamList.Add(bindItem);
					}
				}
				if (paramSettingsArray.IsDesignMode)
				{
					string newValue = paramSettingsArray.ParamList.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(ParamSettingsArray paramSettingsArray)
	{
		if (paramSettingsArray.IsDesignMode)
		{
			paramSettingsArray.BindingPath = paramSettingsArray.ParamList.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
