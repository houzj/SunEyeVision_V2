using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;

namespace SunEyeVision.PcUi.Common;

public partial class ArrowRadioButton : ImageViewControlButton, IComponentConnector
{
	public override ImageViewController.BarItemenum Itemenum => ImageViewController.BarItemenum.Arrow;

	public ArrowRadioButton()
	{
		ToolTipString = "移动图像";
		InitializeComponent();
	}

	protected override void OnRoiCountChanged(object Roi, EventArgs e = null)
	{
	}

}
