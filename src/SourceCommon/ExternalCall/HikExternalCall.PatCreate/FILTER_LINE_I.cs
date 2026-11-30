using System;

namespace SunEyeVision.SourceCommon.ExternalCall.PatCreate;

[Serializable]
public struct FILTER_LINE_I
{
	public FILTER_POINT_I point_start;

	public FILTER_POINT_I point_end;

	public float angle;
}
