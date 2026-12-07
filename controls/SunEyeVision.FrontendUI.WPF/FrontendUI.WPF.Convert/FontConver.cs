using System.ComponentModel;
using System.Drawing;

namespace SunEyeVision.FrontendUI.WPF.Convert;

public class FontConver : FontConverter
{
	public override bool GetPropertiesSupported(ITypeDescriptorContext context)
	{
		return false;
	}
}
