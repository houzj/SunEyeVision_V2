using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
[StructLayout(LayoutKind.Sequential, Size = 72)]
public struct MVD_ROI_PARAM_X64
{
	public MVD_ROI_ELEMENT_X64 stRoiInfo;

	public MVD_ROI_TYPE enRoiType;
}
