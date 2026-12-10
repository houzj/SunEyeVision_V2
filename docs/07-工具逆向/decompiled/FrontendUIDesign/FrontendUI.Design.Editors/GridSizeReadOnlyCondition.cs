using FrontendUI.Design.Controls;
using HandyControl.Controls;
using HandyControl.Interface;
using ICSharpCode.WpfDesign;

namespace FrontendUI.Design.Editors;

public class GridSizeReadOnlyCondition : IReadOnlyCondition
{
	public bool IsReadOnly(PropertyItem pi)
	{
		if (pi?.DataSourceObj is Root root)
		{
			int result;
			if (root.AutoStrechA)
			{
				DesignItem designItemA = root.DesignItemA;
				result = ((((designItemA != null) ? designItemA.Parent : null) != null) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}
		return false;
	}
}
