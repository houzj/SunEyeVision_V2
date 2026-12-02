using System.Windows.Markup;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

public partial class AreaRightTop : Area, IComponentConnector
{
	protected override int AngleOffset => -45;

	public AreaRightTop()
	{
		InitializeComponent();
	}
}
