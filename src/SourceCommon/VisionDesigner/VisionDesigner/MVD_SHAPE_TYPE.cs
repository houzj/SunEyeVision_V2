using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public enum MVD_SHAPE_TYPE
{
	MvdShapeUndefined,
	MvdShapeStraightLine,
	MvdShapeLineSegment,
	MvdShapeRadialLine,
	MvdShapeTriangle,
	MvdShapeRectangle,
	MvdShapeCircle,
	MvdShapeEllipse,
	MvdShapePointSet,
	MvdShapeText,
	MvdShapeAnnularSector,
	MvdShapePolygon,
	MvdShapeParallelogram,
	MvdShapePolylineSegment,
	MvdShapeLineCaliper,
	MvdShapeSectorCaliper,
	MvdShapeCross,
	MvdShapeCoordinate
}
