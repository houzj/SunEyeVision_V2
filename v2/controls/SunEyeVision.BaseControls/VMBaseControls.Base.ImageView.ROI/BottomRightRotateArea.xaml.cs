using System.Windows.Markup;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

public partial class BottomRightRotateArea : RotateArea, IComponentConnector
{
	protected override int AngleOffset => 90;

	public BottomRightRotateArea()
	{
		InitializeComponent();
	}
}
