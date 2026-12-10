using SunEyeVision.Frontend.Interface;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Interface;
using ICSharpCode.WpfDesign.Interfaces;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class SizeReadOnlyCondition : IReadOnlyCondition
{
	public bool IsReadOnly(PropertyItem pi)
	{
		object obj = pi?.DataSourceObj;
		IAutoStretchBehavior val;
		if ((val = (IAutoStretchBehavior)((obj is IAutoStretchBehavior) ? obj : null)) != null)
		{
			return val.AutoStrechA;
		}
		if (!(pi?.DataSourceObj is IFitSize { FitSize: var fitSize2 }))
		{
			return false;
		}
		return fitSize2;
	}
}
