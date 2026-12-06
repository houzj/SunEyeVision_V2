using System.Collections.Specialized;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.Services;

internal class ClassListBox : ListBox
{
	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		SelectedIndex = 0;
		ScrollIntoView(SelectedItem);
	}

	protected override void OnSelectionChanged(SelectionChangedEventArgs e)
	{
		base.OnSelectionChanged(e);
		ScrollIntoView(SelectedItem);
	}
}
