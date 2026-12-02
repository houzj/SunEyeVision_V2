using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(INormalizedUroRectROI))]
public class NormalizedUroRectROI : NormalizedRectROI
{
	public NormalizedUroRectROI()
	{
		IsRotatable = false;
	}
}
