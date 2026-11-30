using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public enum MVD_ROI_TYPE
{
	MVD_ROI_TYPE_RECT_I,
	MVD_ROI_TYPE_BOX_F,
	MVD_ROI_TYPE_CIRCLE_F,
	MVD_ROI_TYPE_ANNULUS_F,
	MVD_ROI_TYPE_POLYGON_I,
	MVD_ROI_TYPE_MASK_IMG,
	MVB_ROI_TYPE_NUM
}
