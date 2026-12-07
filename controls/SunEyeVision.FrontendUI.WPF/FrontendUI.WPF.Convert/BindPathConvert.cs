using System;
using System.ComponentModel;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.FrontendUI.WPF.Convert;

public class BindPathConvert : StringConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (context == null)
		{
			return false;
		}
		IBinding binding = context.Instance as IBinding;
		return binding != null;
	}
}
