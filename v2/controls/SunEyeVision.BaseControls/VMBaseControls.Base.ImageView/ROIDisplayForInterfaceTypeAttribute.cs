using System;

namespace SunEyeVision.BaseControls.Base.ImageView;

public class ROIDisplayForInterfaceTypeAttribute : DisplayForInterfaceTypeAttribute
{
	public ROIDisplayForInterfaceTypeAttribute(Type interfaceType)
		: base(interfaceType)
	{
	}
}
