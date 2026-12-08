using System;
using System.Globalization;

namespace SunEyeVision.Tool.ImageFixture;

/// <summary>一组位姿：参考点 + 角度（度）+ 缩放。</summary>
public class FixturePose
{
	public double PointX;

	public double PointY;

	public double AngleDeg;

	public double ScaleX = 1.0;

	public double ScaleY = 1.0;
}
