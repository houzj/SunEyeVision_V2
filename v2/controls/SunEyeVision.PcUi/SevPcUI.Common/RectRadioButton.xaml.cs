using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.PcUi.Common;

public partial class RectRadioButton : ImageViewControlButton, IComponentConnector
{
	public override ImageViewController.BarItemenum Itemenum => ImageViewController.BarItemenum.Rectangular;

	public RectRadioButton()
	{
		ToolTipString = "矩形";
		InitializeComponent();
	}

	protected override void PrepareRawRoi()
	{
		ImageView.PrepareRawRoi(RoiUIType.SevCoverRoi);
	}

}
