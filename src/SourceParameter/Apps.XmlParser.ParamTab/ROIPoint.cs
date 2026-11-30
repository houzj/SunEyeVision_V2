using System.Windows;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceParameter.ParamTab;

public struct ROIPoint : ROIStructInterface
{
	public float X;

	public float Y;

	public IROI GetIROI(int curImageWidth, int curImageHeight)
	{
		NormalizedPointROIModel normalizedPointROIModel = new NormalizedPointROIModel();
		normalizedPointROIModel.CenterPoint = new Point(X * (float)curImageWidth, Y * (float)curImageHeight);
		return normalizedPointROIModel;
	}

	internal void UpdateIROI(IPointROI roi)
	{
		roi.CenterPoint = new Point(X, Y);
	}

	public IROI GetNormalizeIROI(ROISelecter rOISelecter, byte version, bool isSingleRec)
	{
		return GetIROI(1, 1);
	}
}
