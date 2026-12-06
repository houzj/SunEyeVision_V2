using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

public class DataSourceEditor : UITypeEditor
{
	private IWindowsFormsEditorService _edSvc;

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.DropDown;
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		if (provider == null)
		{
			return base.EditValue(context, null, value);
		}
		_edSvc = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
		if (context == null)
		{
			return base.EditValue(null, provider, value);
		}
		if (!(context.Instance is IBinding { ValueType: not null, ValueType: not "readonly" } binding))
		{
			return base.EditValue(context, null, value);
		}
		if (_edSvc == null)
		{
			return base.EditValue(context, provider, value);
		}
		ImageTreeView imageTreeView = new ImageTreeView(binding);
		imageTreeView.SelectedChanged += SelectedValueChanged;
		_edSvc.DropDownControl(imageTreeView);
		imageTreeView.SelectedChanged -= SelectedValueChanged;
		object result = imageTreeView.SelectedValue ?? value;
		imageTreeView.Dispose();
		return result;
	}

	private void SelectedValueChanged(object sender, EventArgs e)
	{
		if (_edSvc != null)
		{
			_edSvc.CloseDropDown();
		}
	}
}
