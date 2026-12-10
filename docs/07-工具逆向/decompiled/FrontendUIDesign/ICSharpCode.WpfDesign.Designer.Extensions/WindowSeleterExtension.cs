using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(FrontendWindow))]
public class WindowSeleterExtension : PermanentAdornerProvider
{
	public WindowSeleterExtension()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ContainerDragHandle val = new ContainerDragHandle();
		((UIElement)(object)val).PreviewMouseDown += (object sender, MouseButtonEventArgs e) =>
		{
			((DefaultExtension)this).Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new DesignItem[1] { ((DefaultExtension)this).ExtendedItem }, (SelectionTypes)2);
			e.Handled = true;
		};
		RelativePlacement val2 = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		val2.XOffset = -7.0;
		val2.YOffset = -7.0;
		((AdornerProvider)this).AddAdorner((AdornerPlacement)(object)val2, AdornerOrder.Background, (UIElement)(object)val);
	}
}
