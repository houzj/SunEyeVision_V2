using System;

namespace SunEyeVision.BaseControls.Base.ImageView;

public class ShapeDisplayForInterfaceTypeAttribute : DisplayForInterfaceTypeAttribute
{
	public ShapeDisplayForInterfaceTypeAttribute(Type interfaceType)
		: base(interfaceType)
	{
	}
}
