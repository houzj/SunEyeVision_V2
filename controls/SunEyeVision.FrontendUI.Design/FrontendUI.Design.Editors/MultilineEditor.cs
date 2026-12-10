using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class MultilineEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is MultilineDiagram multilineDiagram)
		{
			LineDiagramEditorDialog lineDiagramEditorDialog = new LineDiagramEditorDialog(multilineDiagram.LinesList)
			{
				DataContext = multilineDiagram
			};
			if (lineDiagramEditorDialog.ShowDialog() ?? true)
			{
				multilineDiagram.LinesList.Clear();
				if (lineDiagramEditorDialog.BindItemList != null && lineDiagramEditorDialog.BindItemList.Count > 0)
				{
					foreach (LineGraphItem bindItem in lineDiagramEditorDialog.BindItemList)
					{
						multilineDiagram.LinesList.Add(bindItem);
					}
				}
				if (multilineDiagram.IsDesignMode)
				{
					string newValue = multilineDiagram.LinesList.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(MultilineDiagram multilineDiagram)
	{
		if (multilineDiagram.IsDesignMode)
		{
			multilineDiagram.BindingPath = multilineDiagram.LinesList.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
