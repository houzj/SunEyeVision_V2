using System.Collections.Generic;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;

namespace PropertyGridHelpers.UIEditors;

public class ProduStatisColumnEditor : MultiSelectorEditor
{
	public override List<string> GetEnumEntrys(PropertyItem propertyItem)
	{
		if (!(propertyItem?.DataSourceObj is ProductionStatistics { ColumnHeader: var columnHeader }))
		{
			return null;
		}
		return columnHeader;
	}
}
