using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(INormalizedSeqRectROI))]
public class NormalizedSeqRectROI : NormalizedRectROI
{
	public NormalizedSeqRectROI()
	{
		IsSeqRect = true;
	}
}
