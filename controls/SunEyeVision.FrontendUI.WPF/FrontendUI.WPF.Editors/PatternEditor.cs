using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Helper;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class PatternEditor : UITypeEditor
{
	private static string _float;

	private static string _int;

	private IWindowsFormsEditorService _edSvc;

	static PatternEditor()
	{
		Rest();
	}

	public static void Rest()
	{
		_float = ResourceBinding.FindResoure("float");
		_int = ResourceBinding.FindResoure("int");
	}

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
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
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
		listBox.Items.Add(_int);
		listBox.Items.Add(_float);
		listBox.SelectedValueChanged += SelectedValueChanged;
		_edSvc.DropDownControl(listBox);
		listBox.SelectedValueChanged -= SelectedValueChanged;
		Pattern val = (Pattern)value;
		if (listBox.SelectedIndex >= 0)
		{
			val = (Pattern)listBox.SelectedIndex;
		}
		listBox.Dispose();
		return val;
	}
}
