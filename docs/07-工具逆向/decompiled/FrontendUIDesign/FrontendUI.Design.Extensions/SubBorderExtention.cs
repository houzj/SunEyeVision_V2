using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Extensions;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Extensions;

[ExtensionFor(typeof(FrameworkElement))]
[ExtensionServer(typeof(MouseOverExtensionServer))]
public class SubBorderExtention : AdornerProvider
{
	private Action<object, EventArgs> action;

	protected override void OnInitialized()
	{
		DoInit();
		((AdornerProvider)this).OnInitialized();
	}

	private void DoInit()
	{
		DesignItem parent = ((DefaultExtension)this).ExtendedItem.Parent;
		if (parent == null || Mouse.Captured != null)
		{
			return;
		}
		DesignItem extendedItem = ((DefaultExtension)this).ExtendedItem;
		int col = (int)extendedItem.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
		int row = (int)extendedItem.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
		int colspan = (int)extendedItem.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
		int rowspan = (int)extendedItem.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
		GridAdornerProvider ex = parent.Extensions.OfType<GridAdornerProvider>().FirstOrDefault();
		if (ex != null)
		{
			ex.ChangeMouseOverVisible(false, row + 1, rowspan - 1, true);
			ex.ChangeMouseOverVisible(false, col + 1, colspan - 1, false);
			return;
		}
		action = (object sender, EventArgs e) =>
		{
			if (((DefaultExtension)this).Services.Selection.PrimarySelection == parent)
			{
				ex = parent.Extensions.OfType<GridAdornerProvider>().FirstOrDefault();
				if (ex != null)
				{
					((DefaultExtension)this).ExtendedItem.View.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
					{
						ex.ChangeMouseOverVisible(false, row + 1, rowspan - 1, true);
						ex.ChangeMouseOverVisible(false, col + 1, colspan - 1, false);
					}));
				}
			}
		};
		((DefaultExtension)this).Services.Selection.PrimarySelectionChanged += Selection_PrimarySelectionChanged;
	}

	private void Selection_PrimarySelectionChanged(object sender, EventArgs e)
	{
		action(sender, e);
	}

	protected override void OnRemove()
	{
		((AdornerProvider)this).OnRemove();
		DesignItem parent = ((DefaultExtension)this).ExtendedItem.Parent;
		if (parent != null)
		{
			GridAdornerProvider val = parent.Extensions.OfType<GridAdornerProvider>().FirstOrDefault();
			if (val != null)
			{
				val.SetAllMouseOverVisible();
			}
		}
		((DefaultExtension)this).Services.Selection.SelectionChanged -= Selection_PrimarySelectionChanged;
	}
}
