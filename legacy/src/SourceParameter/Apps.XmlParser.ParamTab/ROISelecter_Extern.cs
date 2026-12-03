using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceParameter.ParamTab;

public class ROISelecter_Extern : ROISelecter
{
	public override string DisplayType
	{
		get
		{
			return "ROISelecter";
		}
		set
		{
			base.DisplayType = value;
		}
	}

	protected override void ClearOldROI(IROI newROI)
	{
	}
}
