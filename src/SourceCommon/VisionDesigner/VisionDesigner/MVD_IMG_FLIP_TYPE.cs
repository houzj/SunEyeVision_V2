using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public enum MVD_IMG_FLIP_TYPE
{
	MVD_IMG_FLIP_MIN = 1,
	MVD_IMG_FLIP_VERTICAL = MVD_IMG_FLIP_MIN,
	MVD_IMG_FLIP_HORIZONTAL = 2,
	MVD_IMG_FLIP_MAX = MVD_IMG_FLIP_HORIZONTAL
}
