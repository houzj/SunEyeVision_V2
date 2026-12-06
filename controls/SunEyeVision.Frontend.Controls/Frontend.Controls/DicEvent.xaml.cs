using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public partial class DicEvent : ResourceDictionary, IComponentConnector, IStyleConnector
{
	private DataGrid _dataGrid;

	public void GridCell_LostFocus(object sender, RoutedEventArgs e)
	{
		if (_dataGrid != null)
		{
			_dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
			_dataGrid.CommitEdit();
		}
	}

	public void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		if (_dataGrid == null)
		{
			_dataGrid = FindVisualParent<DataGrid>(sender as DependencyObject);
		}
	}

	public void Copy_Click(object sender, RoutedEventArgs e)
	{
		if (((sender as MenuItem)?.Parent as ContextMenu)?.PlacementTarget is ContentPresenter { Content: TextBlock content })
		{
			Clipboard.SetText(content.Text);
		}
	}

	public T FindVisualParent<T>(DependencyObject obj) where T : class
	{
		T result = null;
		if (obj != null)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(obj);
			while (parent != null)
			{
				if (!(parent is T result2))
				{
					parent = VisualTreeHelper.GetParent(parent);
					continue;
				}
				return result2;
			}
		}
		return result;
	}
}
