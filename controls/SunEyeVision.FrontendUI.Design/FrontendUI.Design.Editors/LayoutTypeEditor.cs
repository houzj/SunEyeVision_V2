using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Xml;

namespace SunEyeVision.FrontendUI.Design.Editors;

internal class LayoutTypeEditor : UITypeEditor
{
	private object _value;

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.Modal;
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		_value = value;
		if (context?.Instance is ExpendChartControl expendChartControl)
		{
			LayoutTypeEditorWin layoutTypeEditorWin = new LayoutTypeEditorWin(value?.ToString());
			layoutTypeEditorWin.ShowDialog();
			int selectedIndex = layoutTypeEditorWin.SelectedIndex;
			_value = layoutTypeEditorWin.SelectedStr;
			PropertyInfo[] properties = expendChartControl.ViewLayoutData.GetType().GetProperties();
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (propertyInfo.Name == "LayoutType")
				{
					propertyInfo.SetValue(expendChartControl.ViewLayoutData, selectedIndex);
					if (expendChartControl.ViewLayoutData is BaseNode baseNode)
					{
						string value2 = baseNode.ToXmlStringWithHead(IsShort: true);
						expendChartControl.XamlObject.XmlElement.SetAttribute("ViewLayoutDataInfo", string.Empty, value2);
					}
				}
			}
			expendChartControl.ViewLayoutData = expendChartControl.ViewLayoutData;
		}
		return _value;
	}
}
