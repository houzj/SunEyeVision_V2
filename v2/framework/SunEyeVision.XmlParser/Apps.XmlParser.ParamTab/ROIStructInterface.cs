using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.XmlParser.ParamTab;

public interface ROIStructInterface
{
	IROI GetNormalizeIROI(ROISelecter rOISelecter, byte version, bool isSingleRec);
}
