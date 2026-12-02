using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

[ROIDisplayForInterfaceType(typeof(ISeqRectROI))]
public class SeqRectROI : RectROI
{
	public SeqRectROI()
	{
		IsSeqRect = true;
	}
}
