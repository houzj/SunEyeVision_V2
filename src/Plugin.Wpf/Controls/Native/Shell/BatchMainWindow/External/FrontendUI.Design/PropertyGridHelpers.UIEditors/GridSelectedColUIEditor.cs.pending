using System.Collections.Generic;
using FrontendUI.Design.Controls;
using HandyControl.Controls;

namespace PropertyGridHelpers.UIEditors;

public class GridSelectedColUIEditor : MultiSelectorEditor
{
	public override List<string> GetEnumEntrys(PropertyItem propertyItem)
	{
		if (propertyItem?.DataSourceObj is RootControl rootControl)
		{
			return rootControl.GetColsList();
		}
		return null;
	}
}
