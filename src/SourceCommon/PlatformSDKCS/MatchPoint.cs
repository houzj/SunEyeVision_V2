using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 匹配点
/// </summary>
[Serializable]
public struct MatchPoint(float minWidth, float maxWidth, float averageWidth, int approximateArea)
{
	/// <param name="MatchOutlineX">CH: 匹配轮廓点X | EN: Matching contour point X</param>
	public float MatchOutlineX { get; set; } = minWidth;

	/// <param name="MatchOutlineY">CH: 匹配轮廓点Y | EN: Matching contour point Y</param>
	public float MatchOutlineY { get; set; } = maxWidth;

	/// <param name="MatchOutlineScore">CH: 匹配轮廓点分数 | EN: Matching contour point score</param>
	public float MatchOutlineScore { get; set; } = averageWidth;

	/// <param name="MatchOutlineIndex">CH: 匹配轮廓点序号 | EN: Matching contour point No.</param>
	public int MatchOutlineIndex { get; set; } = approximateArea;
}
