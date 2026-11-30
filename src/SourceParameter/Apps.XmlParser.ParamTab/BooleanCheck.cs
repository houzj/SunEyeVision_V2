using SunEyeVision.SourceContracts;

using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.SourceParameter.ParamTab;

public class BooleanCheck : Boolean
{
	protected override bool IsControlByParent()
	{
		if (parentNode is IContainerRun { isControlChildRun: not false })
		{
			return true;
		}
		return false;
	}
}
