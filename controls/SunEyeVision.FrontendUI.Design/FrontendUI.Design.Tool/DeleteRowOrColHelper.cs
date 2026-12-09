using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Designer.Extensions;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class DeleteRowOrColHelper : SelectCellOperationBase
{
	public DeleteRowOrColHelper(DesignContext dc)
		: base(dc)
	{
	}

	private Point? GetContextMenuPoint(FrameworkElement fe)
	{
		DesignItem primarySelection = _dc.Services.Selection.PrimarySelection;
		DesignItem gridContainerDesignItem = ModelTools.GetGridContainerDesignItem(primarySelection);
		if (gridContainerDesignItem == null)
		{
			return null;
		}
		Root root = gridContainerDesignItem.View as Root;
		ContextMenu contextMenu = null;
		contextMenu = ((!(fe is ContextMenu contextMenu2)) ? ((fe as MenuItem).Parent as ContextMenu) : contextMenu2);
		if (contextMenu == null)
		{
			return null;
		}
		Point point = contextMenu.TranslatePoint(new Point(0.0, 0.0), root);
		if (!new Rect(0.0, 0.0, root.ActualWidth, root.ActualHeight).Contains(point))
		{
			return null;
		}
		return point;
	}

	public void DeleteRowOrCol(bool bRow, FrameworkElement framework)
	{
		DesignItem primarySelection = _dc.Services.Selection.PrimarySelection;
		DesignItem gridContainerDesignItem = ModelTools.GetGridContainerDesignItem(primarySelection);
		if (gridContainerDesignItem == null || !(gridContainerDesignItem.View is Root root))
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		Point? contextMenuPoint = GetContextMenuPoint(framework);
		if (!contextMenuPoint.HasValue)
		{
			return;
		}
		RootGridSelectedExtension.GetBorderByRect(root, new Rect(contextMenuPoint.Value, new Size(0.1, 0.1)), out var row, out var col, out var _, out var _, checkBoder: false);
		num = col;
		num2 = row;
		int nIndex = (bRow ? num2 : num);
		int nNum = 1;
		if (!root.CanDeleteColsOrRows(nIndex, bRow, nNum))
		{
			return;
		}
		if (root.IsExitGridCellControl(nIndex, bRow, nNum))
		{
			string lang = AppLocalizationService.GetLang("Lang_DeleteControl");
			if (SevMessageBox.Show(lang, MessageButtons.YesOrNo) != DialogResult.Yes)
			{
				return;
			}
		}
		ChangeGroup val = _dc.RootItem.OpenGroup("AddRowOrCol");
		try
		{
			root.DeleteColsOrRows(nIndex, bRow, nNum);
			val.Commit();
		}
		catch
		{
			val.Abort();
		}
	}

	public bool CanDeleteRowOrCol(bool bRow, FrameworkElement framework)
	{
		if (!GetContextMenuPoint(framework).HasValue)
		{
			return false;
		}
		DesignContext dc = _dc;
		if (dc == null || dc.Services.Selection.SelectedItems.Count != 1)
		{
			return false;
		}
		DesignItem primarySelection = _dc.Services.Selection.PrimarySelection;
		if (((primarySelection != null) ? primarySelection.View : null) is Grid grid)
		{
			if (bRow)
			{
				if (grid.RowDefinitions.Count < 2)
				{
					return false;
				}
			}
			else if (grid.ColumnDefinitions.Count < 2)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CanAddRowOrCol(bool bRow, FrameworkElement framework)
	{
		if (!GetContextMenuPoint(framework).HasValue)
		{
			return false;
		}
		DesignContext dc = _dc;
		int result;
		if (dc != null && dc.Services.Selection.SelectedItems.Count == 1)
		{
			DesignItem primarySelection = _dc.Services.Selection.PrimarySelection;
			result = ((((primarySelection != null) ? primarySelection.View : null) is Grid) ? 1 : 0);
		}
		else
		{
			result = 0;
		}
		return (byte)result != 0;
	}

	public void AddRowOrCol(bool bAddRow, FrameworkElement framework)
	{
		DesignItem primarySelection = _dc.Services.Selection.PrimarySelection;
		DesignItem gridContainerDesignItem = ModelTools.GetGridContainerDesignItem(primarySelection);
		if (gridContainerDesignItem != null)
		{
			Root root = gridContainerDesignItem.View as Root;
			int num = -1;
			Point? contextMenuPoint = GetContextMenuPoint(framework);
			if (contextMenuPoint.HasValue)
			{
				RootGridSelectedExtension.GetBorderByRect(root, new Rect(contextMenuPoint.Value, new Size(0.1, 0.1)), out var row, out var col, out var _, out var _, checkBoder: false);
				num = (bAddRow ? row : col);
				bool result = true;
				bool.TryParse(framework.Tag.ToString(), out result);
				addRowOrColByInsert(bAddRow, root, num, result);
			}
		}
	}

	private void addRowOrColByInsert(bool bAddRow, Root grid, int nInsertIndex, bool isRight)
	{
		ChangeGroup val = _dc.RootItem.OpenGroup("AddRowOrCol");
		try
		{
			grid.InsertOneColOrRow(nInsertIndex, bAddRow, isRight);
			val.Commit();
		}
		catch
		{
			val.Abort();
		}
	}
}
