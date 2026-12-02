namespace SunEyeVision.Controls.RenderInterface;

public class RoiWithTagEventArgs : RoiEventArgs
{
	public object Tag { get; private set; }

	public RoiWithTagEventArgs(object roi, object tag)
		: base(roi)
	{
		Tag = tag;
	}
}
