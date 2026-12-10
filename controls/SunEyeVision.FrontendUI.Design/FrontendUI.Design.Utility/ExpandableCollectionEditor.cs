using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace SunEyeVision.FrontendUI.Design.Utility;

internal class ExpandableCollectionEditor : UITypeEditor
{
	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.None;
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		return null;
	}
}
