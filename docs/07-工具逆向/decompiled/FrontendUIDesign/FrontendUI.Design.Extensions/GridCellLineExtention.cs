using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Extensions;

[ExtensionFor(typeof(SubRoot))]
public class GridCellLineExtention : PermanentAdornerProvider
{
	private sealed class RowCellLinePlacement : AdornerPlacement
	{
		private readonly SubRoot grid;

		private readonly RowDefinition row;

		private readonly ColumnDefinition column;

		public RowCellLinePlacement(SubRoot grid, RowDefinition row, ColumnDefinition column)
		{
			this.row = row;
			this.column = column;
			this.grid = grid;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			double x = ((column != null) ? (column.Offset + column.ActualWidth / 2.0) : (adornedElementSize.Width / 2.0));
			if (grid.JudgePointInCombin(new Point(x, row.Offset)))
			{
				adorner.Visibility = Visibility.Collapsed;
				return;
			}
			adorner.Visibility = Visibility.Visible;
			UIElement uIElement = adorner;
			double x2 = ((column != null) ? column.Offset : 0.0);
			double offset = row.Offset;
			double width;
			if (column == null)
			{
				width = adornedElementSize.Width;
			}
			else
			{
				width = ((column.ActualWidth < 0.0) ? 0.0 : column.ActualWidth);
			}
			uIElement.Arrange(new Rect(x2, offset, width, 1.0));
		}
	}

	private sealed class ColumnCellLinePlacement : AdornerPlacement
	{
		private readonly SubRoot grid;

		private readonly ColumnDefinition column;

		private readonly RowDefinition row;

		public ColumnCellLinePlacement(SubRoot grid, ColumnDefinition column, RowDefinition row)
		{
			this.column = column;
			this.row = row;
			this.grid = grid;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			double y = ((row != null) ? (row.Offset + row.ActualHeight / 2.0) : (adornedElementSize.Height / 2.0));
			if (grid.JudgePointInCombin(new Point(column.Offset, y)))
			{
				adorner.Visibility = Visibility.Collapsed;
				return;
			}
			adorner.Visibility = Visibility.Visible;
			UIElement uIElement = adorner;
			double offset = column.Offset;
			double y2 = ((row != null) ? row.Offset : 0.0);
			double height;
			if (row == null)
			{
				height = adornedElementSize.Height;
			}
			else
			{
				height = ((row.ActualHeight < 0.0) ? 0.0 : row.ActualHeight);
			}
			uIElement.Arrange(new Rect(offset, y2, 1.0, height));
		}
	}

	private class RectangleSpliter
	{
		public List<Rectangle> Shapes { get; set; } = new List<Rectangle>();

		private DesignItem Definition { get; }

		public bool IsRow { get; }

		private AdornerPanel adorner { get; }

		public RectangleSpliter(DesignItem definitionBase, IList<DesignItem> ls, bool isRow, AdornerPanel adornerPanel)
		{
			if (ls.Count == 0)
			{
				Shapes.Add(new Rectangle
				{
					SnapsToDevicePixels = false,
					Fill = lineColor
				});
			}
			else
			{
				for (int i = 0; i < ls.Count; i++)
				{
					Shapes.Add(new Rectangle
					{
						SnapsToDevicePixels = false,
						Fill = lineColor
					});
				}
			}
			Definition = definitionBase;
			IsRow = isRow;
			adorner = adornerPanel;
			definitionBase.PropertyChanged += DefinitionBase_PropertyChanged;
		}

		private void DefinitionBase_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "Height" || e.PropertyName == "Width")
			{
				((UIElement)(object)adorner).InvalidateArrange();
			}
		}

		internal void RemovePropertyChangeEvent()
		{
			Definition.PropertyChanged -= DefinitionBase_PropertyChanged;
		}
	}

	private static double lineThick = 1.0;

	private static SolidColorBrush lineColor = Brushes.Black;

	private AdornerPanel adornerPanel = new AdornerPanel();

	public GridCellLineExtention()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}

	protected override void OnInitialized()
	{
		((AdornerProvider)this).Adorners.Add(adornerPanel);
		CreateCellLine();
		((DefaultExtension)this).ExtendedItem.PropertyChanged += OnPropertyChanged;
		(((DefaultExtension)this).ExtendedItem.View as SubRoot).CombinRangeChanged += GridCellLineExtention_CombinRangeChanged;
		((AdornerProvider)this).OnInitialized();
	}

	protected override void OnRemove()
	{
		((DefaultExtension)this).ExtendedItem.PropertyChanged -= OnPropertyChanged;
		(((DefaultExtension)this).ExtendedItem.View as SubRoot).CombinRangeChanged -= GridCellLineExtention_CombinRangeChanged;
		((AdornerProvider)this).OnRemove();
	}

	private void GridCellLineExtention_CombinRangeChanged(object sender, SubBorder e)
	{
		((UIElement)(object)adornerPanel).InvalidateArrange();
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "RowDefinitions" || e.PropertyName == "ColumnDefinitions")
		{
			CreateCellLine();
			((DesignItem)((sender is DesignItem) ? sender : null)).View.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
			{
				((UIElement)(object)adornerPanel).InvalidateArrange();
			}));
		}
	}

	private void RemovePropertyChangeEvent()
	{
		foreach (RectangleSpliter item in ((Panel)(object)adornerPanel).Children.OfType<RectangleSpliter>())
		{
			item.RemovePropertyChangeEvent();
		}
	}

	private void CreateCellLine()
	{
		RemovePropertyChangeEvent();
		((Panel)(object)adornerPanel).Children.Clear();
		SubRoot subRoot = (SubRoot)((DefaultExtension)this).ExtendedItem.Component;
		IList<DesignItem> collectionElements = (IList<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["RowDefinitions"].CollectionElements;
		IList<DesignItem> collectionElements2 = (IList<DesignItem>)((DefaultExtension)this).ExtendedItem.Properties["ColumnDefinitions"].CollectionElements;
		if (collectionElements.Count == 1 || collectionElements2.Count == 1)
		{
			return;
		}
		for (int i = 1; i < subRoot.RowDefinitions.Count; i++)
		{
			RowDefinition row = subRoot.RowDefinitions[i];
			RectangleSpliter line = GetLine(collectionElements[i], collectionElements2, isRow: true);
			int num = 0;
			foreach (Rectangle shape in line.Shapes)
			{
				ColumnDefinition column = ((subRoot.ColumnDefinitions.Count != 0) ? subRoot.ColumnDefinitions[num] : null);
				num++;
				AdornerPanel.SetPlacement((UIElement)shape, (AdornerPlacement)(object)new RowCellLinePlacement(subRoot, row, column));
				((Panel)(object)adornerPanel).Children.Add(shape);
			}
		}
		for (int j = 1; j < subRoot.ColumnDefinitions.Count; j++)
		{
			ColumnDefinition column2 = subRoot.ColumnDefinitions[j];
			RectangleSpliter line2 = GetLine(collectionElements2[j], collectionElements, isRow: false);
			int num2 = 0;
			foreach (Rectangle shape2 in line2.Shapes)
			{
				RowDefinition row2 = ((subRoot.RowDefinitions.Count != 0) ? subRoot.RowDefinitions[num2] : null);
				num2++;
				AdornerPanel.SetPlacement((UIElement)shape2, (AdornerPlacement)(object)new ColumnCellLinePlacement(subRoot, column2, row2));
				((Panel)(object)adornerPanel).Children.Add(shape2);
			}
		}
		((Panel)(object)adornerPanel).Children.Add(new Border
		{
			BorderThickness = new Thickness(1.0),
			BorderBrush = lineColor
		});
	}

	private RectangleSpliter GetLine(DesignItem item, IList<DesignItem> ls, bool isRow)
	{
		return new RectangleSpliter(item, ls, isRow, adornerPanel);
	}
}
