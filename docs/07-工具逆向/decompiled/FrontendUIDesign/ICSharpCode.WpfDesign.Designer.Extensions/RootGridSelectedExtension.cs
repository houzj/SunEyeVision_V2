using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Apps.Localization;
using FrontendUI.Design.Common;
using FrontendUI.Design.Controls;
using FrontendUI.Design.Extensions;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using Mvvm.Commands;
using VM.Controls;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(SubRoot))]
public class RootGridSelectedExtension : DragMulSelectionAdornerProvider
{
	private sealed class SelectionRectPlacement : AdornerPlacement
	{
		private readonly RowDefinition rowu;

		private readonly ColumnDefinition coll;

		private readonly RowDefinition rowd;

		private readonly ColumnDefinition colr;

		public Grid Parent;

		public SelectionRectPlacement(Grid parent, RowDefinition row_U, RowDefinition row_D, ColumnDefinition col_L, ColumnDefinition col_R)
		{
			rowu = row_U;
			coll = col_L;
			rowd = row_D;
			colr = col_R;
			Parent = parent;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			double x = ((coll != null) ? coll.Offset : 0.0);
			double y = ((rowu != null) ? rowu.Offset : 0.0);
			double num = ((colr != null && coll != null) ? (colr.Offset - coll.Offset + colr.ActualWidth) : adornedElementSize.Width);
			double num2 = ((rowd != null && rowu != null) ? (rowd.Offset - rowu.Offset + rowd.ActualHeight) : adornedElementSize.Height);
			adorner.Arrange(new Rect(x, y, (num < 0.0) ? 0.0 : num, (num2 < 0.0) ? 0.0 : num2));
		}

		internal Rect GetRect()
		{
			RowDefinitionCollection rowDefinitions = Parent.RowDefinitions;
			ColumnDefinitionCollection columnDefinitions = Parent.ColumnDefinitions;
			double x = ((coll != null && rowDefinitions != null) ? columnDefinitions.IndexOf(coll) : 0);
			double x2 = ((colr == null || rowDefinitions == null) ? 1 : (columnDefinitions.IndexOf(colr) + 1));
			double y = ((rowu != null && rowDefinitions != null) ? rowDefinitions.IndexOf(rowu) : 0);
			double y2 = ((rowd == null || rowDefinitions == null) ? 1 : (rowDefinitions.IndexOf(rowd) + 1));
			Point point = new Point(x, y);
			Point point2 = new Point(x2, y2);
			return new Rect(point, point2);
		}
	}

	private Grid selectionContainer = new Grid
	{
		Background = Brushes.Transparent,
		Focusable = true
	};

	private Grid copyContainer = null;

	private Rectangle selectionRect = null;

	private StackPanel configContainer = new StackPanel();

	private const double InflateDistance = -0.01;

	private static int CopyParentCode = 0;

	private static Rect rect_Copy;

	private static SelectedRectangleState State;

	private DelegateCommand combinCommand = null;

	private DelegateCommand splitCommand = null;

	private int curRow = 0;

	private int curCol = 0;

	private int curRowSpan = 1;

	private int curColSpan = 1;

	private Rect? CtrlRect;

	private List<DesignItem> recordEvernt = new List<DesignItem>();

	public bool CanChangeColor
	{
		get
		{
			Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
			return selectionContainer.IsFocused;
		}
	}

	public bool CanCopy => selectionContainer.IsFocused && IsHaveChild();

	public bool CanPaste => !string.IsNullOrEmpty(Clipboard.GetText(TextDataFormat.Xaml)) && selectionContainer.IsFocused && !IsSameCellPaste();

	public ICommand CombinCommand
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0030: Expected Obj, but got Unknown
			DelegateCommand val = combinCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)CombinCommandExecute, (Func<bool>)CanCombinCommandExecute, false);
				DelegateCommand val3 = val2;
				combinCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand SplitCommand
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0030: Expected Obj, but got Unknown
			DelegateCommand val = splitCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)SplitCommandExecute, (Func<bool>)CanSplitCommandExecute, false);
				DelegateCommand val3 = val2;
				splitCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public RootGridSelectedExtension()
	{
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected Obj, but got Unknown
		selectionRect = new Rectangle
		{
			SnapsToDevicePixels = true,
			Stroke = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 247, 105, 0)),
			StrokeThickness = 2.5,
			IsHitTestVisible = false
		};
		selectionContainer.Children.Add(selectionRect);
		Grid element = new Grid
		{
			Width = 0.0,
			Height = 0.0,
			ClipToBounds = false,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 0.0, -2.5, 0.0),
			Children = { (UIElement)configContainer }
		};
		configContainer.Width = 30.0;
		configContainer.Height = 80.0;
		configContainer.Margin = new Thickness(0.0, 0.0, 0.0 - configContainer.Width, 0.0 - configContainer.Height);
		selectionContainer.Children.Add(element);
		selectionContainer.CommandBindings.Add(new CommandBinding(ApplicationCommands.Stop, DoStop));
		selectionContainer.CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, DoCopy));
		selectionContainer.CommandBindings.Add(new CommandBinding(ApplicationCommands.Cut, DoCut));
		selectionContainer.CommandBindings.Add(new CommandBinding(ApplicationCommands.Paste, DoPaste));
		selectionContainer.CommandBindings.Add(new CommandBinding(ApplicationCommands.Delete, DoDelete));
		selectionContainer.CommandBindings.Add(new CommandBinding(CustomCommands.AddRowCommand, DoAddRow));
		selectionContainer.CommandBindings.Add(new CommandBinding(CustomCommands.AddColumnCommand, DoAddCol));
		RelativePlacement val = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		((AdornerProvider)this).AddAdorners((AdornerPlacement)(object)val, new UIElement[1] { selectionContainer });
	}

	private void DoAddColRow(object sender, ExecutedRoutedEventArgs e, bool isRow)
	{
		SubRoot subRoot = ((DefaultExtension)this).ExtendedItem.View as SubRoot;
		if (AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement)
		{
			Rect rect = selectionRectPlacement.GetRect();
			if (!(rect.X < 0.0) && !(rect.Y < 0.0) && bool.TryParse((e.Parameter as FrameworkElement).Tag.ToString(), out var result))
			{
				ChangeGroup val = ((DefaultExtension)this).ExtendedItem.OpenGroup("AddColRow");
				int nIndex;
				if (isRow)
				{
					nIndex = (result ? ((int)rect.Bottom - 1) : ((int)rect.Top));
				}
				else
				{
					nIndex = (result ? ((int)rect.Right - 1) : ((int)rect.Left));
				}
				subRoot.InsertOneColOrRow(nIndex, isRow, result);
				val.Commit();
			}
		}
	}

	private void DoAddCol(object sender, ExecutedRoutedEventArgs e)
	{
		DoAddColRow(sender, e, isRow: false);
	}

	private void DoAddRow(object sender, ExecutedRoutedEventArgs e)
	{
		DoAddColRow(sender, e, isRow: true);
	}

	private void DoStop(object sender, ExecutedRoutedEventArgs e)
	{
		if (copyContainer != null)
		{
			Collection<AdornerPanel> adorners = ((AdornerProvider)this).Adorners;
			DependencyObject parent = copyContainer.Parent;
			adorners.Remove((AdornerPanel)(object)((parent is AdornerPanel) ? parent : null));
		}
		copyContainer = null;
		CopyParentCode = 0;
		Clipboard.Clear();
	}

	private bool IsSameCellPaste()
	{
		Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
		if (grid.GetHashCode() != CopyParentCode)
		{
			return false;
		}
		if (selectionContainer == null || copyContainer == null)
		{
			return true;
		}
		SelectionRectPlacement selectionRectPlacement = AdornerPanel.GetPlacement((UIElement)selectionContainer) as SelectionRectPlacement;
		SelectionRectPlacement selectionRectPlacement2 = AdornerPanel.GetPlacement((UIElement)copyContainer) as SelectionRectPlacement;
		if (selectionRectPlacement2.GetRect() == selectionRectPlacement.GetRect())
		{
			return true;
		}
		return false;
	}

	internal void ClearSurplusLine()
	{
		SubRoot subRoot = ((DefaultExtension)this).ExtendedItem.View as SubRoot;
		Rect rect = new Rect(0.0, 0.0, 0.0, subRoot.RowDefinitions.Count);
		Rect? rect2 = ((AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement) ? new Rect?(selectionRectPlacement.GetRect()) : ((Rect?)null));
		Rect? rect3 = rect2;
		Rect valueOrDefault = rect3.GetValueOrDefault();
		if (!rect3.HasValue)
		{
			return;
		}
		if (GetRowCrossAvailable(subRoot, rect, out var rows))
		{
			int num = 0;
			foreach (int item in rows)
			{
				subRoot.DeleteColsOrRows(item - num, bRow: true, 1, isDeleteElement: false);
				num++;
			}
			valueOrDefault.Height -= rows.Count;
		}
		rect = new Rect(0.0, 0.0, subRoot.ColumnDefinitions.Count, 0.0);
		if (GetColCrossAvailable(subRoot, rect, out var rows2))
		{
			int num2 = 0;
			foreach (int item2 in rows2)
			{
				subRoot.DeleteColsOrRows(item2 - num2, bRow: false, 1, isDeleteElement: false);
				num2++;
			}
			valueOrDefault.Width -= rows2.Count;
		}
		if (valueOrDefault.Width > 0.0 && valueOrDefault.Height > 0.0)
		{
			ChangeSelectionPlacement(valueOrDefault);
		}
	}

	internal void CombinationCells(Rect rect, int colCount, int rowCount)
	{
		if (!(AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement))
		{
			return;
		}
		Rect rect2 = selectionRectPlacement.GetRect();
		rect.Offset(new Point(rect2.X, rect2.Y) - default(Point));
		int num = (int)rect2.Width / colCount;
		int num2 = (int)rect2.Width % colCount;
		int num3 = 0;
		int num4 = 0;
		if (num2 > 0)
		{
			if ((int)rect.X < (int)rect2.X + num2)
			{
				num3 = Math.Min(num2 + (int)rect2.X - (int)rect.X, (int)rect.Width);
				if ((int)rect.X > (int)rect2.X)
				{
					num4 = (int)rect.X - (int)rect2.X;
				}
			}
			else
			{
				num4 = num2;
			}
		}
		rect.X = rect.X + (double)((int)(rect.X - rect2.X) * (num - 1)) + (double)num4;
		rect.Width = rect.Width * (double)num + (double)num3;
		int num5 = (int)rect2.Height / rowCount;
		int num6 = (int)rect2.Height % rowCount;
		int num7 = 0;
		int num8 = 0;
		if (num6 > 0)
		{
			if ((int)rect.Y < (int)rect2.Y + num6)
			{
				num7 = Math.Min(num6 + (int)rect2.Y - (int)rect.Y, (int)rect.Height);
				if ((int)rect.Y > (int)rect2.Y)
				{
					num8 = (int)rect.Y - (int)rect2.Y;
				}
			}
			else
			{
				num8 = num6;
			}
		}
		rect.Y = rect.Y + (double)((int)(rect.Y - rect2.Y) * (num5 - 1)) + (double)num8;
		rect.Height = rect.Height * (double)num5 + (double)num7;
		CombinationSelectedGridCells(rect);
	}

	internal bool ApplyTemplate(int nRowCount, int nColumCount, bool isCombin = false)
	{
		SubRoot grid = ((DefaultExtension)this).ExtendedItem.View as SubRoot;
		ChangeGroup val = ((DefaultExtension)this).ExtendedItem.OpenGroup("ApplayTemplate");
		try
		{
			if (AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement)
			{
				Rect rect = selectionRectPlacement.GetRect();
				if (rect.X < 0.0 || rect.Y < 0.0)
				{
					rect = new Rect(0.0, 0.0, (grid.ColumnDefinitions.Count == 0) ? 1 : grid.ColumnDefinitions.Count, (grid.RowDefinitions.Count == 0) ? 1 : grid.RowDefinitions.Count);
				}
				List<DesignItem> allInnerUIElement = GetAllInnerUIElement(((DefaultExtension)this).ExtendedItem, rect);
				List<DesignItem> list = (isCombin ? new List<DesignItem>() : allInnerUIElement.Where((DesignItem p) => Grid.GetRow(p.View) >= (int)rect.Y + nRowCount || Grid.GetColumn(p.View) >= (int)rect.X + nColumCount).ToList());
				if (Enumerable.Count(list) > 0 && HikMessageBox.Show(AppLocalizationService.GetLang("ClearOnOutOfLayout"), MessageButtons.OkOrCancel, MessageIcons.Warning) != DialogResult.Ok)
				{
					val.Abort();
					return false;
				}
				allInnerUIElement = allInnerUIElement.Except(list).ToList();
				Int32Rect[] array = (from p in allInnerUIElement
					select p.View into p
					select new Int32Rect(Grid.GetColumn(p), Grid.GetRow(p), 1, 1)).ToArray();
				bool flag = GetRowCrossAvailable(grid, rect, out var rows);
				bool flag2 = GetColCrossAvailable(grid, rect, out var rows2);
				Brush cellColor = grid.GetCellColor((int)rect.X, (int)rect.Y);
				bool flag3 = (int)rect.Width < nColumCount;
				bool flag4 = (int)rect.Height < nRowCount;
				bool flag5 = (int)rect.Width > nColumCount;
				bool flag6 = (int)rect.Height > nRowCount;
				if (rect.Width > 1.0 || rect.Height > 1.0)
				{
					List<Border> innerBorder = GetInnerBorder(rect);
					foreach (Border item in innerBorder)
					{
						SplitSelectedGridCell(item);
					}
				}
				if (flag3)
				{
					int num = 0;
					int num2 = nColumCount / (int)rect.Width - 1;
					int num3 = nColumCount % (int)rect.Width;
					for (int num4 = 0; num4 < (int)rect.Width; num4++)
					{
						int num5 = (int)rect.X + num;
						int num6 = num2;
						if (num3 > 0)
						{
							num6++;
						}
						if (num6 == 0)
						{
							break;
						}
						grid.InsertOneColOrRow(num5, bRow: false, isRight: true, num6);
						CombinCrossAfterApplayTemplate(new Int32Rect(num5, (int)rect.Y, num6 + 1, (int)rect.Height), rowChanged: false, flag3);
						num += num6 + 1;
						num3--;
					}
					rect.Width = nColumCount;
					if (flag2)
					{
						ReSizeAverage(rect, isRow: false);
					}
				}
				if (flag4)
				{
					int num7 = 0;
					int num8 = nRowCount / (int)rect.Height - 1;
					int num9 = nRowCount % (int)rect.Height;
					for (int num10 = 0; num10 < (int)rect.Height; num10++)
					{
						int num11 = (int)rect.Y + num7;
						int num12 = num8;
						if (num9 > 0)
						{
							num12++;
						}
						if (num12 == 0)
						{
							break;
						}
						grid.InsertOneColOrRow(num11, bRow: true, isRight: true, num12);
						CombinCrossAfterApplayTemplate(new Int32Rect((int)rect.X, num11, (int)rect.Width, num12 + 1), flag4, colChanged: false);
						num7 += num12 + 1;
						num9--;
					}
					rect.Height = nRowCount;
					if (flag)
					{
						ReSizeAverage(rect, isRow: true);
					}
				}
				if (flag5 & flag2)
				{
					int num13 = (int)rect.Width - nColumCount;
					if (num13 <= rows2.Count)
					{
						if (num13 != rows2.Count)
						{
							rows2 = GetCloseRows((int)rect.X, (int)rect.Width, num13, rows2);
						}
					}
					else
					{
						flag2 = false;
					}
					int num14 = 0;
					foreach (int item2 in rows2)
					{
						grid.DeleteColsOrRows(item2 - num14, bRow: false, 1, isDeleteElement: false);
						num14++;
					}
					rect.Width -= (double)rows2.Count;
				}
				if (flag6 & flag)
				{
					int num15 = (int)rect.Height - nRowCount;
					if (num15 <= rows.Count)
					{
						if (num15 != rows.Count)
						{
							rows = GetCloseRows((int)rect.Y, (int)rect.Height, num15, rows);
						}
					}
					else
					{
						flag = false;
					}
					int num16 = 0;
					foreach (int item3 in rows)
					{
						grid.DeleteColsOrRows(item3 - num16, bRow: true, 1, isDeleteElement: false);
						num16++;
					}
					rect.Height -= (double)rows.Count;
				}
				flag5 = (int)rect.Width > nColumCount;
				flag6 = (int)rect.Height > nRowCount;
				if ((flag5 && !flag2) || (flag6 && !flag))
				{
					int num17 = (int)rect.Height / nRowCount;
					int num18 = (int)rect.Width / nColumCount;
					int num19 = (int)rect.Width % nColumCount;
					int num20 = (int)rect.Height % nRowCount;
					double num21 = rect.Y;
					for (int num22 = 0; num22 < nRowCount; num22++)
					{
						int num23 = num17;
						if (num20 > 0)
						{
							num23++;
						}
						if (num23 == 0)
						{
							break;
						}
						int num24 = num19;
						double num25 = rect.X;
						for (int num26 = 0; num26 < nColumCount; num26++)
						{
							int num27 = num18;
							if (num24 > 0)
							{
								num27++;
							}
							if (num27 == 0)
							{
								break;
							}
							Rect rect2 = new Rect(num25, num21, num27, num23);
							num25 += (double)num27;
							if (num27 != 1 || num23 != 1)
							{
								CombinationSelectedGridCells(rect2);
							}
							num24--;
						}
						num21 += (double)num23;
						num20--;
					}
				}
				if (rect.Width > 0.0 && rect.Height > 0.0)
				{
					ChangeSelectionPlacement(rect);
				}
				(((DefaultExtension)this).ExtendedItem.View as SubRoot).AddBlock(rect, cellColor);
				ModelTools.DeleteComponents((ICollection<DesignItem>)list, false);
				for (int num28 = 0; num28 < allInnerUIElement.Count; num28++)
				{
					DesignItem val2 = allInnerUIElement[num28];
					Int32Rect int32Rect = array[num28];
					if (isCombin)
					{
						val2.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)rect.X);
						val2.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)rect.Y);
						val2.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).SetValue((object)rect.Width);
						val2.Properties.GetAttachedProperty(Grid.RowSpanProperty).SetValue((object)rect.Height);
					}
					else
					{
						val2.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)int32Rect.X);
						val2.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)int32Rect.Y);
					}
				}
				((DefaultExtension)this).ExtendedItem.View.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
				{
					List<DesignItem> list2 = ((IEnumerable<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["Children"].CollectionElements).Where((DesignItem p) => !(p.View is SubBorder)).ToList();
					if (list2.Count > 0)
					{
						PlacementType moveAndIgnoreOtherContainers = PlacementType.MoveAndIgnoreOtherContainers;
						PlacementOperation val3 = PlacementOperation.Start((ICollection<DesignItem>)list2.ToList(), moveAndIgnoreOtherContainers);
						for (int num29 = 0; num29 < val3.PlacedItems.Count; num29++)
						{
							PlacementInformation val4 = val3.PlacedItems[num29];
							DesignItem val5 = list2[num29];
							bool flag7 = HorizontalAlignment.Stretch == (HorizontalAlignment)val5.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
							bool flag8 = VerticalAlignment.Stretch == (VerticalAlignment)val5.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
							if (!(flag7 | flag8))
							{
								int col = (int)val5.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
								int row = (int)val5.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
								int val6 = (int)val5.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
								int val7 = (int)val5.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
								double rowOffset = GetRowOffset(grid, row);
								double colOffset = GetColOffset(grid, col);
								double cellHeight = GetCellHeight(grid, row, Math.Max(val7, 1));
								double cellWidth = GetCellWidth(grid, col, Math.Max(val6, 1));
								Rect originalBounds = val4.OriginalBounds;
								Rect rect3 = new Rect(colOffset, rowOffset, cellWidth, cellHeight);
								Rect bounds = originalBounds;
								if (originalBounds.Left < rect3.Left)
								{
									bounds.X = rect3.Left;
								}
								if (originalBounds.Top < rect3.Top)
								{
									bounds.Y = rect3.Top;
								}
								if (originalBounds.Right > rect3.Right)
								{
									bounds.X = Math.Max(rect3.Left, rect3.Right - originalBounds.Width);
								}
								if (originalBounds.Bottom > rect3.Bottom)
								{
									bounds.Y = Math.Max(rect3.Top, rect3.Bottom - originalBounds.Height);
								}
								val4.Bounds = bounds;
								val3.CurrentContainerBehavior.SetPosition(val4);
							}
						}
						val3.Commit();
					}
				}));
			}
			val.Commit();
		}
		catch
		{
			val.Abort();
			return false;
		}
		return true;
	}

	private List<int> GetCloseRows(int startX, int height, int count, List<int> crossRows)
	{
		List<int> list = new List<int>(crossRows);
		List<int> list2 = new List<int>(count);
		double num = (double)height / (double)(count + 1);
		for (int i = 0; i < count; i++)
		{
			double num2 = (double)(i + 1) * num;
			double num3 = double.MaxValue;
			int index = -1;
			for (int j = 0; j < list.Count; j++)
			{
				double num4 = Math.Abs(num2 - (double)(list[j] - startX + 1));
				if (num3 > num4)
				{
					num3 = num4;
					index = j;
				}
			}
			list2.Add(list[index]);
			list.RemoveAt(index);
		}
		return list2;
	}

	private bool GetColCrossAvailable(SubRoot grid, Rect rect, out List<int> rows)
	{
		rows = new List<int>();
		int num = (int)rect.Y;
		int num2 = (int)rect.X;
		int num3 = (int)rect.Height;
		int num4 = (int)rect.Width;
		if (rect.Y == 0.0 && rect.Height == (double)((grid.RowDefinitions.Count == 0) ? 1 : grid.RowDefinitions.Count))
		{
			for (int i = num2 + 1; i < num2 + num4; i++)
			{
				rows.Add(i - 1);
			}
			return true;
		}
		for (int j = num2 + 1; j < num2 + num4; j++)
		{
			bool flag = true;
			for (int k = 0; k < grid.RowDefinitions.Count; k++)
			{
				if ((k < num || k > num + num3 - 1) && !grid.JudgePointInCombin2(new Point(j, (float)k + 0.5f)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				rows.Add(j - 1);
			}
		}
		return rows.Count > 0;
	}

	private bool GetRowCrossAvailable(SubRoot grid, Rect rect, out List<int> rows)
	{
		rows = new List<int>();
		int num = (int)rect.Y;
		int num2 = (int)rect.X;
		int num3 = (int)rect.Height;
		int num4 = (int)rect.Width;
		if (rect.X == 0.0 && rect.Width == (double)((grid.ColumnDefinitions.Count == 0) ? 1 : grid.ColumnDefinitions.Count))
		{
			for (int i = num + 1; i < num + num3; i++)
			{
				rows.Add(i - 1);
			}
			return true;
		}
		for (int j = num + 1; j < num + num3; j++)
		{
			bool flag = true;
			for (int k = 0; k < grid.ColumnDefinitions.Count; k++)
			{
				if ((k < num2 || k > num2 + num4 - 1) && !grid.JudgePointInCombin2(new Point((float)k + 0.5f, j)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				rows.Add(j - 1);
			}
		}
		return rows.Count > 0;
	}

	private void ReSizeAverage(Rect rect, bool isRow)
	{
		SetPropertyBehavior setPropertyBehavior = new SetPropertyBehavior(((DefaultExtension)this).ExtendedItem);
		if (isRow)
		{
			setPropertyBehavior.SizeAverage((int)rect.Y, (int)rect.Height, isRow);
		}
		else
		{
			setPropertyBehavior.SizeAverage((int)rect.X, (int)rect.Width, isRow);
		}
	}

	private void CombinCrossAfterApplayTemplate(Int32Rect rect, bool rowChanged, bool colChanged)
	{
		int x = rect.X;
		int y = rect.Y;
		int width = rect.Width;
		int height = rect.Height;
		if (rowChanged)
		{
			CombinCrossAfterApplayTemplate(isRow: false, x, y, width, height);
		}
		if (colChanged)
		{
			CombinCrossAfterApplayTemplate(isRow: true, y, x, height, width);
		}
	}

	private void CombinCrossAfterApplayTemplate(bool isRow, int x, int y, int nColumCount, int nRowCount)
	{
		DesignItemProperty val = ((DefaultExtension)this).ExtendedItem.Properties[isRow ? "RowDefinitions" : "ColumnDefinitions"];
		bool flag = false;
		Rect rect = default;
		for (int i = 0; i < ((ICollection<DesignItem>)val.CollectionElements).Count; i++)
		{
			if (i >= x && i < x + nColumCount)
			{
				continue;
			}
			Rect rect2 = ((!isRow) ? new Rect(i, y, 1.0, nRowCount) : new Rect(y, i, nRowCount, 1.0));
			rect = (flag ? CombinRect(rect, rect2) : rect2);
			if (HaveOuterBorder(rect))
			{
				flag = false;
				continue;
			}
			if (HaveContactBorder(rect, out var canCombinRect))
			{
				if (!canCombinRect.HasValue)
				{
					flag = true;
					continue;
				}
				rect = CombinRect(rect, canCombinRect.Value);
			}
			if ((int)rect.Width > 0 && (int)rect.Height > 0)
			{
				CombinationSelectedGridCells(rect);
			}
			flag = false;
		}
	}

	private bool IsHaveChild()
	{
		AdornerPlacement placement = AdornerPanel.GetPlacement((UIElement)selectionContainer);
		if (placement is SelectionRectPlacement selectionRectPlacement)
		{
			List<DesignItem> allInnerUIElement = GetAllInnerUIElement(selectionRectPlacement.GetRect(), containBorder: true);
			return Enumerable.Count(allInnerUIElement, (DesignItem p) => !(p.View is SubBorder)) > 0;
		}
		return false;
	}

	private void DoPaste(object sender, ExecutedRoutedEventArgs e)
	{
		if (IsSameCellPaste())
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_NeedPasteToOtherCell"), MessageIcons.Warning);
			return;
		}
		Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
		SelectionRectPlacement selectionRectPlacement = AdornerPanel.GetPlacement((UIElement)selectionContainer) as SelectionRectPlacement;
		Rect rect = selectionRectPlacement.GetRect();
		DesignItem val = FrontendWindowClone.GetChildren<SubRoot>(((DefaultExtension)this).ExtendedItem.Context.RootItem)?.FirstOrDefault((DesignItem p) => p.Component.GetHashCode() == CopyParentCode);
		if (val == null)
		{
			return;
		}
		List<DesignItem> allInnerUIElement = GetAllInnerUIElement(val, rect_Copy, containBorder: true);
		PlacementOperation val2 = PlacementOperation.Start((ICollection<DesignItem>)allInnerUIElement, PlacementType.Move);
		val2.Abort();
		Grid grid2 = null;
		Vector vector = default;
		Rect rect2 = new Rect(0.0, 0.0, GetCellWidth(grid, (int)rect.X, (int)rect.Width), GetCellHeight(grid, (int)rect.Y, (int)rect.Height));
		for (int num = 0; num < val2.PlacedItems.Count; num++)
		{
			PlacementInformation val3 = val2.PlacedItems[num];
			if (grid2 == null)
			{
				grid2 = val3.Item.Parent.View as Grid;
				double colOffset = GetColOffset(grid2, (int)rect_Copy.X);
				double rowOffset = GetRowOffset(grid2, (int)rect_Copy.Y);
				vector = new Vector(colOffset, rowOffset);
			}
			Rect bounds = val3.Bounds;
			bounds.Offset(-vector);
			if (!rect2.IntersectsWith(bounds))
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ExceedsPastingArea"), MessageIcons.Warning);
				return;
			}
		}
		List<DesignItem> allOverlapUIElement = GetAllOverlapUIElement(rect);
		List<Rect> list = new List<Rect>();
		if (allOverlapUIElement.Count > 0)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_OverlapPasting"), MessageIcons.Warning);
			return;
		}
		ChangeGroup val4 = ((DefaultExtension)this).ExtendedItem.OpenGroup("Paste");
		try
		{
			DesignContext context = ((DefaultExtension)this).Services.DesignPanel.Context;
			XamlDesignContext val5 = (XamlDesignContext)(object)((context is XamlDesignContext) ? context : null);
			Collection<DesignItem> items = val5.XamlEditAction.Paste((object)(new Point(rect.X, rect.Y) - new Point(rect_Copy.X, rect_Copy.Y)));
			foreach (DesignItem item in items)
			{
				int column = Grid.GetColumn(item.View);
				int rowSpan = Grid.GetRowSpan(item.View);
				int columnSpan = Grid.GetColumnSpan(item.View);
				int rowSpan2 = Grid.GetRowSpan(item.View);
				if (column + columnSpan > Math.Max(grid.ColumnDefinitions.Count, 1))
				{
					Grid.SetColumnSpan(item.View, Math.Max(Math.Max(grid.ColumnDefinitions.Count, 1) - column, 1));
				}
				if (rowSpan + rowSpan2 > Math.Max(grid.RowDefinitions.Count, 1))
				{
					Grid.SetRowSpan(item.View, Math.Max(Math.Max(grid.RowDefinitions.Count, 1) - rowSpan, 1));
				}
			}
			((DefaultExtension)this).ExtendedItem.View.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
			{
				PlacementOperation val6 = PlacementOperation.Start((ICollection<DesignItem>)items, PlacementType.Move);
				for (int i = 0; i < val6.PlacedItems.Count; i++)
				{
					PlacementInformation val7 = val6.PlacedItems[i];
					if ((HorizontalAlignment)val7.Item.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance != HorizontalAlignment.Stretch && (VerticalAlignment)val7.Item.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance != VerticalAlignment.Stretch)
					{
						val6.CurrentContainerBehavior.SetPosition(val7);
					}
				}
				val6.Commit();
			}));
			if (State == SelectedRectangleState.Cut)
			{
				ModelTools.DeleteComponents((ICollection<DesignItem>)allInnerUIElement.ToArray(), false);
				CopyParentCode = 0;
				Clipboard.Clear();
			}
			val4.Commit();
		}
		catch
		{
			val4.Abort();
		}
	}

	private void DoCut(object sender, ExecutedRoutedEventArgs e)
	{
		DoCopy(sender, e);
		if (copyContainer != null)
		{
			SelectedRectangle selectedRectangle = copyContainer.Children[0] as SelectedRectangle;
			selectedRectangle.State = SelectedRectangleState.Cut;
			State = SelectedRectangleState.Cut;
		}
	}

	private void DoCopy(object sender, ExecutedRoutedEventArgs e)
	{
		DoStop(sender, e);
		Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
		CopyParentCode = grid.GetHashCode();
		if (IsHaveChild())
		{
			copyContainer = new Grid();
			copyContainer.Children.Add(new SelectedRectangle());
			AdornerPlacement placement = AdornerPanel.GetPlacement((UIElement)selectionContainer);
			((AdornerProvider)this).AddAdorners(placement, new UIElement[1] { copyContainer });
			SelectionRectPlacement selectionRectPlacement = AdornerPanel.GetPlacement((UIElement)copyContainer) as SelectionRectPlacement;
			rect_Copy = selectionRectPlacement.GetRect();
			if (placement is SelectionRectPlacement selectionRectPlacement2)
			{
				List<DesignItem> allInnerUIElement = GetAllInnerUIElement(selectionRectPlacement2.GetRect());
				DesignContext context = ((DefaultExtension)this).Services.DesignPanel.Context;
				XamlDesignContext val = (XamlDesignContext)(object)((context is XamlDesignContext) ? context : null);
				val.XamlEditAction.Copy((ICollection<DesignItem>)allInnerUIElement);
			}
			State = SelectedRectangleState.Copy;
			e.Handled = true;
		}
	}

	private void DoDelete(object sender, ExecutedRoutedEventArgs e)
	{
		DoStop(sender, e);
		if (!IsHaveChild())
		{
			return;
		}
		AdornerPlacement placement = AdornerPanel.GetPlacement((UIElement)selectionContainer);
		if (placement is SelectionRectPlacement selectionRectPlacement)
		{
			List<DesignItem> allInnerUIElement = GetAllInnerUIElement(selectionRectPlacement.GetRect(), containBorder: true);
			ModelTools.DeleteComponents((ICollection<DesignItem>)allInnerUIElement.Where((DesignItem p) => !(p.View is SubBorder)).ToArray(), false);
		}
		e.Handled = true;
	}

	private bool CanCombinCommandExecute()
	{
		return CanCombin();
	}

	private void CombinCommandExecute()
	{
		ApplyTemplate(1, 1, isCombin: true);
	}

	private bool CanSplitCommandExecute()
	{
		return CanSplit();
	}

	private void SplitCommandExecute()
	{
		SplitSelectedGridCell();
	}

	protected override void OnInitialized()
	{
		((AdornerProvider)this).OnInitialized();
		((DefaultExtension)this).Services.DragSelection.SelectionChanging += DragSelection_SelectionChanging;
		CombinButton combinButton = new CombinButton
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 5.0)
		};
		combinButton.Command = CombinCommand;
		configContainer.Children.Add(combinButton);
		SplitButton splitButton = new SplitButton();
		splitButton.Command = SplitCommand;
		configContainer.Children.Add(splitButton);
		((DefaultExtension)this).ExtendedItem.PropertyChanged += ExtendedItem_PropertyChanged;
		if (!string.IsNullOrEmpty(Clipboard.GetText(TextDataFormat.Xaml)) && CopyParentCode != 0 && CopyParentCode == ((DefaultExtension)this).ExtendedItem.View.GetHashCode())
		{
			copyContainer = new Grid();
			copyContainer.Children.Add(new SelectedRectangle());
			SelectedRectangle selectedRectangle = copyContainer.Children[0] as SelectedRectangle;
			selectedRectangle.State = State;
			SelectionRectPlacement placementByRect = GetPlacementByRect(rect_Copy);
			if (placementByRect != null)
			{
				((AdornerProvider)this).AddAdorners((AdornerPlacement)(object)placementByRect, new UIElement[1] { copyContainer });
			}
		}
	}

	private void ExtendedItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "RowDefinitions" || e.PropertyName == "ColumnDefinitions")
		{
			selectionRect.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
			{
				Flash();
			}));
		}
	}

	protected override void OnRemove()
	{
		((AdornerProvider)this).OnRemove();
		((DefaultExtension)this).Services.DragSelection.SelectionChanging -= DragSelection_SelectionChanging;
		((DefaultExtension)this).ExtendedItem.PropertyChanged -= ExtendedItem_PropertyChanged;
		RemovePropertyChangeEvent();
	}

	public static void GetBorderByRect(Grid root, Rect rect, out int row, out int col, out int rowSpan, out int colSpan, bool checkBoder = true)
	{
		bool flag = false;
		row = 0;
		col = 0;
		rowSpan = 1;
		colSpan = 1;
		bool flag2 = root.ColumnDefinitions.Count < 2;
		bool flag3 = root.RowDefinitions.Count < 2;
		int num = (flag2 ? 1 : root.ColumnDefinitions.Count);
		int num2 = (flag3 ? 1 : root.RowDefinitions.Count);
		for (int i = 0; i < num; i++)
		{
			double x = ((i == 0) ? 0.0 : root.ColumnDefinitions[i].Offset);
			for (int j = 0; j < num2; j++)
			{
				double y = ((j == 0) ? 0.0 : root.RowDefinitions[j].Offset);
				double width = (flag2 ? root.ActualWidth : root.ColumnDefinitions[i].ActualWidth);
				double height = (flag3 ? root.ActualHeight : root.RowDefinitions[j].ActualHeight);
				Rect rect2 = new Rect(x, y, width, height);
				if (rect.IntersectsWith(rect2))
				{
					if (!flag)
					{
						flag = true;
						row = j;
						col = i;
					}
					else
					{
						rowSpan = j - row + 1;
						colSpan = i - col + 1;
					}
				}
			}
		}
		if (!checkBoder)
		{
			return;
		}
		foreach (SubBorder item in root.Children.OfType<SubBorder>())
		{
			Rect rectByUI = GetRectByUI(item);
			Rect rect3 = new Rect(col, row, colSpan, rowSpan);
			Rect rect4 = rectByUI;
			Rect rect5 = rect3;
			rect4.Inflate(-0.01, -0.01);
			rect5.Inflate(-0.01, -0.01);
			if (rect5.IntersectsWith(rect4))
			{
				col = (int)Math.Min(col, rectByUI.X);
				row = (int)Math.Min(row, rectByUI.Y);
				int num3 = (int)Math.Max((double)colSpan + rect3.X, rectByUI.X + rectByUI.Width);
				int num4 = (int)Math.Max((double)rowSpan + rect3.Y, rectByUI.Y + rectByUI.Height);
				rowSpan = num4 - row;
				colSpan = num3 - col;
			}
		}
	}

	private SelectionRectPlacement GetPlacementByRect(Rect e)
	{
		if (((DefaultExtension)this).ExtendedItem.View is Grid)
		{
			Grid grid2 = ((DefaultExtension)this).ExtendedItem.View as Grid;
			IList<DesignItem> collectionElements = (IList<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["RowDefinitions"].CollectionElements;
			IList<DesignItem> collectionElements2 = (IList<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["ColumnDefinitions"].CollectionElements;
			int num = (int)e.Y;
			int num2 = (int)e.X;
			int num3 = (int)e.Height;
			int num4 = (int)e.Width;
			RemovePropertyChangeEvent();
			DesignItem val = ((grid2.RowDefinitions.Count > 0) ? collectionElements[num] : null);
			DesignItem val2 = ((grid2.ColumnDefinitions.Count > 0) ? collectionElements2[num2] : null);
			DesignItem val3 = ((grid2.RowDefinitions.Count > 0) ? collectionElements[num + num3 - 1] : null);
			DesignItem val4 = ((grid2.ColumnDefinitions.Count > 0) ? collectionElements2[num2 + num4 - 1] : null);
			AddPropertyChangeEvent(val, val2, val3, val4);
			RowDefinition row_U = ((grid2.RowDefinitions.Count > 0) ? grid2.RowDefinitions[num] : null);
			ColumnDefinition col_L = ((grid2.ColumnDefinitions.Count > 0) ? grid2.ColumnDefinitions[num2] : null);
			RowDefinition row_D = ((grid2.RowDefinitions.Count > 0) ? grid2.RowDefinitions[num + num3 - 1] : null);
			ColumnDefinition col_R = ((grid2.ColumnDefinitions.Count > 0) ? grid2.ColumnDefinitions[num2 + num4 - 1] : null);
			return new SelectionRectPlacement(grid2, row_U, row_D, col_L, col_R);
		}
		return null;
	}

	private void DragSelection_SelectionChanging(object sender, Rect e)
	{
		if (Keyboard.Modifiers == ModifierKeys.Control)
		{
			if (!CtrlRect.HasValue && AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement)
			{
				Rect rect = selectionRectPlacement.GetRect();
				if (rect.Width > 0.0 && rect.Height > 0.0)
				{
					Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
					int index = (int)rect.X;
					int index2 = (int)rect.Y;
					RowDefinition rowDefinition = ((grid.RowDefinitions.Count > 0) ? grid.RowDefinitions[index2] : null);
					double x = ((grid.ColumnDefinitions.Count > 0) ? grid.ColumnDefinitions[index] : null)?.Offset ?? 0.0;
					double y = rowDefinition?.Offset ?? 0.0;
					Rect value = new Rect(x, y, 1.0, 1.0);
					value.Inflate(-0.01, -0.01);
					CtrlRect = value;
				}
			}
			if (CtrlRect.HasValue)
			{
				CtrlRect = CombinRect(CtrlRect.Value, e);
				e = CtrlRect.Value;
			}
			else
			{
				CtrlRect = e;
			}
		}
		else
		{
			CtrlRect = null;
		}
		if (((DefaultExtension)this).ExtendedItem.View is Grid root)
		{
			GetBorderByRect(root, e, out var row, out var col, out var rowSpan, out var colSpan);
			curRow = row;
			curCol = col;
			curRowSpan = rowSpan;
			curColSpan = colSpan;
			Rect rect2 = new Rect(curCol, curRow, curColSpan, curRowSpan);
			ChangeSelectionPlacement(rect2);
			Flash();
		}
	}

	private Rect CombinRect(Rect rect1, Rect rect2)
	{
		double num = Math.Min(rect1.X, rect2.X);
		double num2 = Math.Min(rect1.Y, rect2.Y);
		double num3 = Math.Max(rect1.X + rect1.Width, rect2.X + rect2.Width);
		double num4 = Math.Max(rect1.Y + rect1.Height, rect2.Y + rect2.Height);
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private void ChangeSelectionPlacement(Rect rect)
	{
		SelectionRectPlacement placementByRect = GetPlacementByRect(rect);
		((DefaultExtension)this).Services.DragSelection.SelectionRect = rect;
		if (placementByRect != null)
		{
			AdornerPanel.SetPlacement((UIElement)selectionContainer, (AdornerPlacement)(object)placementByRect);
		}
	}

	private void AddPropertyChangeEvent(params DesignItem[] ls)
	{
		foreach (DesignItem item in ls.Where((DesignItem p) => p != null))
		{
			item.PropertyChanged += Rowu_PropertyChanged;
			recordEvernt.Add(item);
		}
	}

	private void RemovePropertyChangeEvent()
	{
		foreach (DesignItem item in recordEvernt)
		{
			item.PropertyChanged -= Rowu_PropertyChanged;
		}
	}

	private void Flash()
	{
		((UIElement)VisualTreeHelper.GetParent(selectionContainer))?.InvalidateArrange();
		((DelegateCommandBase)combinCommand).RaiseCanExecuteChanged();
		((DelegateCommandBase)splitCommand).RaiseCanExecuteChanged();
		selectionContainer.Focus();
	}

	private void Rowu_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Height" || e.PropertyName == "Width")
		{
			Flash();
		}
	}

	internal void CombinationSelectedGridCells(Rect rect, bool needCombinThrow = false)
	{
		ChangeGroup val = ((DefaultExtension)this).ExtendedItem.OpenGroup("CombineGrid");
		try
		{
			IList<DesignItem> list = null;
			UIElement uIElement = null;
			SubRoot subRoot = ((DefaultExtension)this).ExtendedItem.View as SubRoot;
			DesignItemProperty val2 = ((DefaultExtension)this).ExtendedItem.Properties["ColumnDefinitions"];
			DesignItemProperty val3 = ((DefaultExtension)this).ExtendedItem.Properties["RowDefinitions"];
			DesignItem val4 = mergeGridByAddNewBorder((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
			Border border = val4.View as Border;
			ClearInnerBorder(border);
			list = GetAllInnerUIElement(border);
			uIElement = border;
			bool flag = list.Count == 1;
			Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
			bool flag2 = false;
			bool flag3 = false;
			if (needCombinThrow)
			{
				flag2 = (int)rect.Height == ((grid.RowDefinitions.Count == 0) ? 1 : grid.RowDefinitions.Count);
				flag3 = (int)rect.Width == ((grid.ColumnDefinitions.Count == 0) ? 1 : grid.ColumnDefinitions.Count);
			}
			foreach (DesignItem item in list)
			{
				SetPropertyBehavior setPropertyBehavior = new SetPropertyBehavior(item);
				setPropertyBehavior.SetRow(Grid.GetRow(uIElement));
				setPropertyBehavior.SetCol(Grid.GetColumn(uIElement));
				if (flag2)
				{
					setPropertyBehavior.SetColSpan(1);
				}
				else
				{
					setPropertyBehavior.SetColSpan(Grid.GetColumnSpan(uIElement));
				}
				if (flag3)
				{
					setPropertyBehavior.SetRowSpan(1);
				}
				else
				{
					setPropertyBehavior.SetRowSpan(Grid.GetRowSpan(uIElement));
				}
			}
			if (flag2)
			{
				subRoot.DeleteColsOrRows((int)rect.X, bRow: false, (int)rect.Width - 1, isDeleteElement: false);
				SetPropertyBehavior setPropertyBehavior2 = new SetPropertyBehavior(val4);
				setPropertyBehavior2.SetColSpan(1);
				rect.Width = 1.0;
			}
			if (flag3)
			{
				subRoot.DeleteColsOrRows((int)rect.Y, bRow: true, (int)rect.Height - 1, isDeleteElement: false);
				SetPropertyBehavior setPropertyBehavior3 = new SetPropertyBehavior(val4);
				setPropertyBehavior3.SetRowSpan(1);
				rect.Height = 1.0;
			}
			if (rect.Width == 1.0 && rect.Height == 1.0)
			{
				((ICollection<DesignItem>)((DefaultExtension)this).ExtendedItem.ContentProperty.CollectionElements).Remove(val4);
			}
			if (flag2 | flag3)
			{
				ChangeSelectionPlacement(rect);
			}
			Brush cellColor = subRoot.GetCellColor((int)rect.X, (int)rect.Y);
			(((DefaultExtension)this).ExtendedItem.View as SubRoot).AddBlock(rect, cellColor);
			val.Commit();
		}
		catch
		{
			val.Abort();
		}
	}

	private bool HaveOuterBorder(Rect brect)
	{
		foreach (SubBorder item in (((DefaultExtension)this).ExtendedItem.View as Grid).Children.OfType<SubBorder>().ToList())
		{
			if (GetRectByUI(item).Contains(brect))
			{
				return true;
			}
		}
		return false;
	}

	private bool HaveContactBorder(Rect brect, out Rect? canCombinRect)
	{
		canCombinRect = null;
		foreach (SubBorder item in (((DefaultExtension)this).ExtendedItem.View as Grid).Children.OfType<SubBorder>().ToList())
		{
			Rect rectByUI = GetRectByUI(item);
			Rect rect = rectByUI;
			rect.Inflate(-0.01, -0.01);
			if (rect.IntersectsWith(brect))
			{
				if (rectByUI.Width == brect.Width || rectByUI.Height == brect.Height)
				{
					canCombinRect = rectByUI;
				}
				if (!rectByUI.Contains(brect) && !brect.Contains(rectByUI))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void ChangeCellColor(Brush red)
	{
		SelectionRectPlacement selectionRectPlacement = AdornerPanel.GetPlacement((UIElement)selectionContainer) as SelectionRectPlacement;
		Rect rect = selectionRectPlacement.GetRect();
		(((DefaultExtension)this).ExtendedItem.View as SubRoot).AddBlock(rect, red);
	}

	internal void SplitSelectedGridCell(Border border)
	{
		Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
		List<DesignItem> allInnerUIElement = GetAllInnerUIElement(border);
		foreach (DesignItem item in allInnerUIElement)
		{
			Thickness margin = (Thickness)item.Properties["Margin"].ValueOnInstance;
			int num = (int)item.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int num2 = (int)item.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			int num3 = (int)item.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
			int num4 = (int)item.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
			double num5 = grid.RowDefinitions[num2].Offset + margin.Top;
			double num6 = grid.ColumnDefinitions[num].Offset + margin.Left;
			double num7 = (double)item.Properties["ActualWidth"].ValueOnInstance;
			double num8 = (double)item.Properties["ActualHeight"].ValueOnInstance;
			Point point = new Point(num6, num5);
			Point point2 = new Point((num6 + num7 / 2.0) * 0.9, (num5 + num8 / 2.0) * 0.9);
			SetPropertyBehavior setPropertyBehavior = new SetPropertyBehavior(item);
			int num9 = -1;
			int num10 = -1;
			if ((VerticalAlignment)item.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).ValueOnInstance == VerticalAlignment.Stretch)
			{
				num10 = num;
			}
			if ((HorizontalAlignment)item.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).ValueOnInstance == HorizontalAlignment.Stretch)
			{
				num9 = num2;
			}
			if (num9 < 0 || num10 < 0)
			{
				for (int i = num; i < num + num3; i++)
				{
					double x = ((i == 0) ? 0.0 : grid.ColumnDefinitions[i].Offset);
					int num11 = num2;
					while (num11 < num2 + num4)
					{
						double y = ((num11 == 0) ? 0.0 : grid.RowDefinitions[num11].Offset);
						Rect rect = new Rect(x, y, grid.ColumnDefinitions[i].ActualWidth, grid.RowDefinitions[num11].ActualHeight);
						if (!rect.Contains(point2))
						{
							if (rect.Contains(point))
							{
								if (num9 < 0)
								{
									num9 = num11;
								}
								if (num10 < 0)
								{
									num10 = i;
								}
							}
							num11++;
							continue;
						}
						goto IL_027f;
					}
					continue;
					IL_027f:
					if (num9 < 0)
					{
						num9 = num11;
					}
					if (num10 < 0)
					{
						num10 = i;
					}
					break;
				}
			}
			if (num9 >= 0 && num10 >= 0)
			{
				bool flag = false;
				if (num != num10)
				{
					double colOffset = GetColOffset(grid, num);
					double colOffset2 = GetColOffset(grid, num10);
					margin.Left -= colOffset2 - colOffset;
					flag = true;
				}
				if (num2 != num9)
				{
					double rowOffset = GetRowOffset(grid, num2);
					double rowOffset2 = GetRowOffset(grid, num9);
					margin.Top -= rowOffset2 - rowOffset;
					flag = true;
				}
				setPropertyBehavior.SetRow(num9);
				setPropertyBehavior.SetCol(num10);
				setPropertyBehavior.SetRowSpan(1);
				setPropertyBehavior.SetColSpan(1);
				if (flag)
				{
					setPropertyBehavior.SetMargin(margin);
				}
			}
		}
		ClearBorder(border);
	}

	internal void SplitSelectedGridCell()
	{
		ChangeGroup val = ((DefaultExtension)this).ExtendedItem.OpenGroup("SplitGrid");
		try
		{
			if (IsCombined(out var bd))
			{
				SplitSelectedGridCell(bd);
			}
			val.Commit();
		}
		catch
		{
			val.Abort();
		}
	}

	public static double GetCellHeight(Grid root, int row, int rowSpan)
	{
		if (rowSpan == 1)
		{
			return (root.RowDefinitions.Count > 0) ? root.RowDefinitions[row].ActualHeight : root.ActualHeight;
		}
		return root.RowDefinitions[row + rowSpan - 1].Offset - root.RowDefinitions[row].Offset + root.RowDefinitions[row + rowSpan - 1].ActualHeight;
	}

	public static double GetCellWidth(Grid root, int col, int colSpan)
	{
		if (colSpan == 1)
		{
			return (root.ColumnDefinitions.Count > 0) ? root.ColumnDefinitions[col].ActualWidth : root.ActualWidth;
		}
		return root.ColumnDefinitions[col + colSpan - 1].Offset - root.ColumnDefinitions[col].Offset + root.ColumnDefinitions[col + colSpan - 1].ActualWidth;
	}

	public static double GetRowOffset(Grid root, int row)
	{
		return (root.RowDefinitions.Count != 0) ? root.RowDefinitions[row].Offset : 0.0;
	}

	public static double GetColOffset(Grid root, int col)
	{
		return (root.ColumnDefinitions.Count != 0) ? root.ColumnDefinitions[col].Offset : 0.0;
	}

	public static Rect GetRectByUI(UIElement curborder)
	{
		return new Rect(Grid.GetColumn(curborder), Grid.GetRow(curborder), Grid.GetColumnSpan(curborder), Grid.GetRowSpan(curborder));
	}

	private void ClearInnerBorder(Border curborder)
	{
		Rect rectByUI = GetRectByUI(curborder);
		foreach (SubBorder item in (((DefaultExtension)this).ExtendedItem.View as Grid).Children.OfType<SubBorder>().ToList())
		{
			if (item != curborder)
			{
				Rect rectByUI2 = GetRectByUI(item);
				if (rectByUI.Contains(rectByUI2))
				{
					ClearBorder(item);
				}
			}
		}
	}

	private List<Border> GetInnerBorder(Rect brect)
	{
		List<Border> list = new List<Border>();
		foreach (SubBorder item in (((DefaultExtension)this).ExtendedItem.View as Grid).Children.OfType<SubBorder>().ToList())
		{
			Rect rectByUI = GetRectByUI(item);
			if (brect.Contains(rectByUI))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<DesignItem> GetAllOverlapUIElement(Rect brect, bool containBorder = false)
	{
		List<DesignItem> list = new List<DesignItem>();
		IEnumerable<DesignItem> enumerable;
		if (!containBorder)
		{
			enumerable = ((IEnumerable<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["Children"].CollectionElements).Where((DesignItem p) => !(p.Component is SubBorder));
		}
		else
		{
			IEnumerable<DesignItem> collectionElements = (IEnumerable<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["Children"].CollectionElements;
			enumerable = collectionElements;
		}
		IEnumerable<DesignItem> enumerable2 = enumerable;
		brect.Inflate(-0.01, -0.01);
		foreach (DesignItem item in enumerable2)
		{
			UIElement view = item.View;
			Rect rectByUI = GetRectByUI(view);
			if (brect.IntersectsWith(rectByUI))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<DesignItem> GetAllInnerUIElement(DesignItem designItem, Rect brect, bool containBorder = false)
	{
		List<DesignItem> list = new List<DesignItem>();
		IEnumerable<DesignItem> enumerable;
		if (!containBorder)
		{
			enumerable = ((IEnumerable<DesignItem>)designItem.Properties["Children"].CollectionElements).Where((DesignItem p) => !(p.Component is SubBorder));
		}
		else
		{
			IEnumerable<DesignItem> collectionElements = (IEnumerable<DesignItem>)designItem.Properties["Children"].CollectionElements;
			enumerable = collectionElements;
		}
		IEnumerable<DesignItem> enumerable2 = enumerable;
		foreach (DesignItem item in enumerable2)
		{
			UIElement view = item.View;
			Rect rectByUI = GetRectByUI(view);
			if (brect.Contains(rectByUI))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<DesignItem> GetAllInnerUIElement(Rect brect, bool containBorder = false)
	{
		return GetAllInnerUIElement(((DefaultExtension)this).ExtendedItem, brect, containBorder);
	}

	private List<DesignItem> GetAllInnerUIElement(Border curborder)
	{
		Rect rectByUI = GetRectByUI(curborder);
		return GetAllInnerUIElement(rectByUI);
	}

	private void ClearBorder(Border border)
	{
		IObservableList<DesignItem> collectionElements = ((DefaultExtension)this).ExtendedItem.Properties["Children"].CollectionElements;
		DesignItem item = ((IEnumerable<DesignItem>)collectionElements).FirstOrDefault((DesignItem p) => p.View == border);
		((ICollection<DesignItem>)collectionElements).Remove(item);
	}

	private bool isCombinAllCells(Grid selectedRT, int rowSpan, int colSpan)
	{
		return selectedRT.ColumnDefinitions.Count == ((colSpan != 1) ? colSpan : 0) && selectedRT.RowDefinitions.Count == ((rowSpan != 1) ? rowSpan : 0);
	}

	private DesignItem mergeGridByAddNewBorder(int col, int row, int colSpan, int rowSpan)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		Grid grid = ((DefaultExtension)this).ExtendedItem.View as Grid;
		CreateComponentTool val = new CreateComponentTool(typeof(SubBorder));
		DesignItem val2 = val.AddControl(((DefaultExtension)this).ExtendedItem, default(Point));
		if (((val2 != null) ? val2.View : null) is ISetPropertyBehaviorObj setPropertyBehaviorObj)
		{
			setPropertyBehaviorObj.BhObjA.SetCol(col);
			setPropertyBehaviorObj.BhObjA.SetRow(row);
		}
		UIElement obj = ((val2 != null) ? val2.View : null);
		IAutoStretchBehavior val3;
		if ((val3 = (IAutoStretchBehavior)(object)((obj is IAutoStretchBehavior) ? obj : null)) != null)
		{
			val3.AutoStrech(colSpan, rowSpan);
		}
		return val2;
	}

	internal bool CanCombin()
	{
		if (!(AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement))
		{
			return false;
		}
		Rect rect = selectionRectPlacement.GetRect();
		if (rect.Width == 1.0 && rect.Height == 1.0)
		{
			return false;
		}
		if (IsCombined())
		{
			return false;
		}
		return true;
	}

	private bool IsCombined(out Border bd)
	{
		bd = null;
		if (!(AdornerPanel.GetPlacement((UIElement)selectionContainer) is SelectionRectPlacement selectionRectPlacement))
		{
			return false;
		}
		Rect rect = selectionRectPlacement.GetRect();
		foreach (SubBorder item in (((DefaultExtension)this).ExtendedItem.View as Grid).Children.OfType<SubBorder>().ToList())
		{
			Rect rectByUI = GetRectByUI(item);
			if (rect == rectByUI)
			{
				bd = item;
				return true;
			}
		}
		return false;
	}

	private bool IsCombined()
	{
		Border bd;
		return IsCombined(out bd);
	}

	internal bool CanSplit()
	{
		return IsCombined();
	}
}
