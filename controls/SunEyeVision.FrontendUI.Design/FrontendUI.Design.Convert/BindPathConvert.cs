using System;
using System.ComponentModel;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.FrontendUI.Design.Convert;

public class BindPathConvert : StringConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		IBinding binding = context.Instance as IBinding;
		return binding != null;
	}
}
