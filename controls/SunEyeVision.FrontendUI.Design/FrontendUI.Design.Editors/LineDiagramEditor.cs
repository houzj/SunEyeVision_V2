using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class LineDiagramEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is LineDiagramArray lineDiagramArray)
		{
			LineDiagramEditorDialog lineDiagramEditorDialog = new LineDiagramEditorDialog(lineDiagramArray.LineGraphList)
			{
				DataContext = lineDiagramArray
			};
			if (lineDiagramEditorDialog.ShowDialog() ?? true)
			{
				lineDiagramArray.LineGraphList.Clear();
				if (lineDiagramEditorDialog.BindItemList != null && lineDiagramEditorDialog.BindItemList.Count > 0)
				{
					foreach (LineGraphItem bindItem in lineDiagramEditorDialog.BindItemList)
					{
						lineDiagramArray.LineGraphList.Add(bindItem);
					}
				}
				if (lineDiagramArray.IsDesignMode)
				{
					string newValue = lineDiagramArray.LineGraphList.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(LineDiagramArray lineDiagramArray)
	{
		if (lineDiagramArray.IsDesignMode)
		{
			lineDiagramArray.BindingPath = lineDiagramArray.LineGraphList.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
