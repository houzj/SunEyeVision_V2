using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class LabelArrayEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is LabelArray labelArray)
		{
			LabelArrayEditorDialog labelArrayEditorDialog = new LabelArrayEditorDialog(labelArray.LabelList)
			{
				DataContext = labelArray
			};
			if (labelArrayEditorDialog.ShowDialog() ?? true)
			{
				labelArray.LabelList.Clear();
				if (labelArrayEditorDialog.BindItemList != null && labelArrayEditorDialog.BindItemList.Count > 0)
				{
					foreach (LabelItem bindItem in labelArrayEditorDialog.BindItemList)
					{
						labelArray.LabelList.Add(bindItem);
					}
				}
				if (labelArray.IsDesignMode)
				{
					string newValue = labelArray.LabelList.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(LabelArray labelArray)
	{
		if (labelArray.IsDesignMode)
		{
			labelArray.BindingPath = labelArray.LabelList.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
