using System.Windows.Markup;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

public partial class AreaLeftTopRect : Area, IComponentConnector
{
	protected override int AngleOffset => 45;

	public AreaLeftTopRect()
	{
		InitializeComponent();
	}
}
