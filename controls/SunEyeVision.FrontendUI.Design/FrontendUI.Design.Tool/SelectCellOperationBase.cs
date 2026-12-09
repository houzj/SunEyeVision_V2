using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class SelectCellOperationBase
{
	protected DesignContext _dc;

	public SelectCellOperationBase(DesignContext dc)
	{
		_dc = dc;
	}
}
