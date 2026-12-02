using System.Windows.Markup;

namespace SunEyeVision.BaseControls.Base.ImageView.ROI;

public partial class AreaLeftRect : Area, IComponentConnector
{
	protected override int AngleOffset => 0;

	public AreaLeftRect()
	{
		InitializeComponent();
	}
}
