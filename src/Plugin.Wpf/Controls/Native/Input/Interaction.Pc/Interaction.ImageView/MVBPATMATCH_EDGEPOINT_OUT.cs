using System;

using SunEyeVision.SourceCommon.Controls.HikPcUI.ImageView;

namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.ImageView;

[Serializable]
public struct MVBPATMATCH_EDGEPOINT_OUT
{
	public float x;

	public float y;

	public int weight_flag;

	public int score_flag;
}
