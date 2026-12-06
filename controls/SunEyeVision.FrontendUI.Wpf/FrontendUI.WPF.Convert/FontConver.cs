using System.ComponentModel;
using System.Drawing;

namespace SunEyeVision.FrontendUI.Wpf.Convert;

public class FontConver : FontConverter
{
	public override bool GetPropertiesSupported(ITypeDescriptorContext context)
	{
		return false;
	}
}
