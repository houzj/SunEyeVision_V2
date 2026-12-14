
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.DateForDisplayInGroup;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl.XmlData.Extern;

public static class DynamicExtern
{
	public static IDecorate GetSupportDisplayForGroupData(this IGroupRunParam param)
	{
		if (param is ROISelecter decorateSource)
		{
			return new ROISelecterForGroupDecorate
			{
				DecorateSource = decorateSource
			};
		}
		return null;
	}
}
