using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class PieControlEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is PieControl pieControl)
		{
			PieControlEditorDialog pieControlEditorDialog = new PieControlEditorDialog(pieControl.PieSource)
			{
				DataContext = pieControl
			};
			if (pieControlEditorDialog.ShowDialog() ?? true)
			{
				pieControl.PieSource.Clear();
				if (pieControlEditorDialog.BindItemList != null && pieControlEditorDialog.BindItemList.Count > 0)
				{
					foreach (PieControl.LegendItem bindItem in pieControlEditorDialog.BindItemList)
					{
						pieControl.PieSource.Add(bindItem);
					}
				}
				if (pieControl.IsDesignMode)
				{
					string newValue = pieControl.PieSource.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(PieControl pieControl)
	{
		if (pieControl.IsDesignMode)
		{
			pieControl.BindingPath = pieControl.PieSource.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
