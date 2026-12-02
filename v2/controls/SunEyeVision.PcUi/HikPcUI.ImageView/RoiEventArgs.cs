using System;

namespace SunEyeVision.PcUi.ImageView;

public class RoiEventArgs : EventArgs
{
	public RoiParameter Roi { get; private set; }

	public RoiEventArgs(object roi)
	{
		Roi = roi as RoiParameter;
	}
}
