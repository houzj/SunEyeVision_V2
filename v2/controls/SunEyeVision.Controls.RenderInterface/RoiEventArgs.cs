using System;

namespace SunEyeVision.Controls.RenderInterface;

public class RoiEventArgs : EventArgs
{
	public IROI Roi { get; private set; }

	public RoiEventArgs(object roi)
	{
		Roi = roi as IROI;
	}
}
