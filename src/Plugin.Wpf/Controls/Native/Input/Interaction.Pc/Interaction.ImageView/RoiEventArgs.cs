using System;

using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;
namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.ImageView;

public class RoiEventArgs : EventArgs
{
	public RoiParameter Roi { get; private set; }

	public RoiEventArgs(object roi)
	{
		Roi = roi as RoiParameter;
	}
}
