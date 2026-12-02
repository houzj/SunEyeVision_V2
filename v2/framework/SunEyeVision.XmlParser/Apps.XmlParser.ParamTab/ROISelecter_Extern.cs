using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.XmlParser.ParamTab;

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
