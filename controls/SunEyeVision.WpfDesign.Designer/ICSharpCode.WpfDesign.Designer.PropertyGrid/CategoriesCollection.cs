using System;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid;

public class CategoriesCollection : SortedObservableCollection<Category, string>
{
	public CategoriesCollection()
		: base((Func<Category, string>)((Category n) => n.Name))
	{
	}
}
