using System;
using System.ComponentModel;
using Frontend.Base.Interface;

namespace FrontendUI.WPF.Convert;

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
