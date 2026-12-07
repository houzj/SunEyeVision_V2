using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Controls;
using System.Windows.Forms.Design;
using SunEyeVision.FrontendUI.WPF.Controls.Design;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public class TabItemEditor : UITypeEditor
{
	public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
	{
		return UITypeEditorEditStyle.Modal;
	}

	public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		if (context == null || provider == null || (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService)) == null || context.Instance == null)
		{
			return value;
		}
		FrontendWindow instance = FrontendWindowInstanceHelper.GetInstance();
		if (instance != null)
		{
			FrontTabControl tabControl = instance.GetTabControl();
			int itemIndex = tabControl.GetItemIndex(context.Instance);
			if (itemIndex < 0)
			{
				TabItem newItem = new TabItem
				{
					DataContext = context.Instance,
					Content = (object)new DesignSurface()
				};
				tabControl.Items.Add(newItem);
			}
			tabControl.Navigate(context.Instance);
		}
		return value;
	}
}
