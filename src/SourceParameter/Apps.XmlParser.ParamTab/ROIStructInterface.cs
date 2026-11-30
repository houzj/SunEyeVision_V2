using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceParameter.ParamTab;

public interface ROIStructInterface
{
	IROI GetNormalizeIROI(ROISelecter rOISelecter, byte version, bool isSingleRec);
}
