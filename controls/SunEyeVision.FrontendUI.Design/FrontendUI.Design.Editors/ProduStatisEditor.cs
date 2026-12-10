using System.Windows;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class ProduStatisEditor : CustomEditorBase
{
	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override bool IsOnlyShowBtn => true;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is ProductionStatistics productionStatistics)
		{
			ProduStatisEditorDialog produStatisEditorDialog = new ProduStatisEditorDialog(productionStatistics.ShowItems)
			{
				DataContext = productionStatistics
			};
			if (produStatisEditorDialog.ShowDialog() ?? true)
			{
				productionStatistics.ShowItems.Clear();
				if (produStatisEditorDialog.BindItemList != null && produStatisEditorDialog.BindItemList.Count > 0)
				{
					foreach (StatisticalItem bindItem in produStatisEditorDialog.BindItemList)
					{
						productionStatistics.ShowItems.Add(bindItem);
					}
				}
				if (productionStatistics.IsDesignMode)
				{
					string newValue = productionStatistics.ShowItems.ToXml(omitXmlDeclaration: true).String2Base64();
					UpdateNewValue(newValue);
				}
			}
		}
		return base.CustomEditUI(pi);
	}

	private void SaveToDesign(ProductionStatistics productionStatistics)
	{
		if (productionStatistics.IsDesignMode)
		{
			productionStatistics.BindingPath = productionStatistics.ShowItems.ToXml(omitXmlDeclaration: true).String2Base64();
		}
	}
}
