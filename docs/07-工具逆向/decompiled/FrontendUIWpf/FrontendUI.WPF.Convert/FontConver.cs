using System.ComponentModel;
using System.Drawing;

namespace FrontendUI.WPF.Convert;

public class FontConver : FontConverter
{
	public override bool GetPropertiesSupported(ITypeDescriptorContext context)
	{
		return false;
	}
}
