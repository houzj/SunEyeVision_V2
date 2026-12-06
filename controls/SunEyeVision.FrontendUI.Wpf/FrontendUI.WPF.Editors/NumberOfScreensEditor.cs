using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.FrontendUI.Wpf.Editors;

public class NumberOfScreensEditor : UITypeEditor
{
	private IWindowsFormsEditorService _edSvc;

	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.DropDown;
	}

	private void SelectedValueChanged(object sender, EventArgs e)
	{
		if (_edSvc != null)
		{
			_edSvc.CloseDropDown();
		}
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
		if (!(context.Instance is IBinding { ValueType: not null, ValueType: not "readonly" }))
		{
			return base.EditValue(context, null, value);
		}
		if (_edSvc == null)
		{
			return base.EditValue(context, provider, value);
		}
		ListBox listBox = new ListBox
		{
			SelectionMode = SelectionMode.One
		};
		listBox.Items.Add("1");
		listBox.Items.Add("1x2");
		listBox.Items.Add("2x1");
		listBox.Items.Add("2x2");
		listBox.Items.Add("2x3");
		listBox.Items.Add("3x2");
		listBox.Height = 200;
		listBox.SelectedValueChanged += SelectedValueChanged;
		_edSvc.DropDownControl(listBox);
		listBox.SelectedValueChanged -= SelectedValueChanged;
		object result = listBox.SelectedItem ?? value;
		listBox.Dispose();
		return result;
	}
}
