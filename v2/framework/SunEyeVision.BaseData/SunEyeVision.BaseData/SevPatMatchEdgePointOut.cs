using System;

namespace SunEyeVision.BaseData;

[Serializable]
public struct SevPatMatchEdgePointOut
{
	public float x;

	public float y;

	public int weight_flag;

	public int score_flag;
}
