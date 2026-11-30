using System.ComponentModel.DataAnnotations;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 组合类型
/// </summary>
public enum CombinationIOTypeEnum
{
	IMAGE,
	PIXELIMAGE,
	[Display(Name = "BOX")]
	ROIBOX,
	POINT,
	LINE,
	CIRCLE,
	FIXTURE,
	ANNULUS,
	[Display(Name = "ANNULUS")]
	ROIANNULUS,
	CONTOURPOINTS,
	[Display(Name = "RECT")]
	Rect,
	CLASSINFO,
	[Display(Name = "POLYGON")]
	ROIPOLYGON,
	POSTURE,
	ELLIPSE
}
