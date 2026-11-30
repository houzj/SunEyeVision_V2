using System;

namespace VM.PlatformSDKCS;

[Serializable]
public struct MatchPoint(float minWidth, float maxWidth, float averageWidth, int approximateArea)
{
	public float MatchOutlineX { get; set; } = minWidth;

	public float MatchOutlineY { get; set; } = maxWidth;

	public float MatchOutlineScore { get; set; } = averageWidth;

	public int MatchOutlineIndex { get; set; } = approximateArea;
}
