using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using SunEyeVision.PcUi.ImageView;

namespace SunEyeVision.PcUi.Common;

public partial class CrossRadioButton : ImageViewControlButton, IComponentConnector
{
	private SevCross Cross;

	public override ImageViewController.BarItemenum Itemenum => ImageViewController.BarItemenum.Cross;

	public CrossRadioButton()
	{
		ToolTipString = "中心定位";
		InitializeComponent();
		Cross = new SevCross();
	}

	protected override void PrepareRawRoi()
	{
		ImageView.PrepareRawRoi(RoiUIType.SevTool);
		Cross.RegisterRoi(ImageView);
	}

	protected override void UnPrepareRawRoi()
	{
		if (Cross != null)
		{
			Cross.UnRegisterRoi();
		}
		ImageView.UnPrepareRawRoi();
	}

}
