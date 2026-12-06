using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

[SecurityCritical]
[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FontEditor : UITypeEditor
{
	private FontDialog _fontDialog;

	private object _value;

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		_value = value;
		if (provider != null && (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService)) != null)
		{
			if (_fontDialog == null)
			{
				_fontDialog = new FontDialog
				{
					ShowApply = false,
					ShowColor = false,
					AllowVerticalFonts = false,
					ShowEffects = false
				};
			}
			if (value is Font font)
			{
				_fontDialog.Font = font;
			}
			try
			{
				if (_fontDialog.ShowDialog() == DialogResult.OK)
				{
					_value = _fontDialog.Font;
				}
			}
			finally
			{
			}
		}
		value = _value;
		_value = null;
		return value;
	}

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.Modal;
	}
}
