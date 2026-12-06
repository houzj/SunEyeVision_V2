using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Allows arranging the rows/column on a grid.
/// </summary>
[ExtensionFor(typeof(Grid))]
[ExtensionServer(typeof(PrimarySelectionExtensionServer))]
public class GridAdornerProvider : AdornerProvider
{
	private sealed class RowSplitterPlacement : AdornerPlacement
	{
		private readonly RowDefinition row;

		public RowSplitterPlacement(RowDefinition row)
		{
			this.row = row;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			adorner.Arrange(new Rect(-21.0, row.Offset - 7.5, 21.0 + adornedElementSize.Width, 15.0));
		}
	}

	private sealed class ColumnSplitterPlacement : AdornerPlacement
	{
		private readonly ColumnDefinition column;

		public ColumnSplitterPlacement(ColumnDefinition column)
		{
			this.column = column;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			adorner.Arrange(new Rect(column.Offset - 7.5, -21.0, 15.0, 21.0 + adornedElementSize.Height));
		}
	}

	private AdornerPanel adornerPanel = new AdornerPanel();

	private GridRailAdorner topBar;

	private GridRailAdorner leftBar;

	private bool _bIsPreview = false;

	private readonly List<GridSplitterAdorner> splitterList = new List<GridSplitterAdorner>();

	private GridBorder _gridBorder = new GridBorder();

	/// <summary>
	/// flag used to ensure that the asynchronus splitter creation is only enqueued once
	/// </summary>
	private bool requireSplitterRecreation;

	private int getParentGridNum(DesignItem di)
	{
		int num = 0;
		for (DesignItem parent = di.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.View is Grid)
			{
				num++;
			}
		}
		return num;
	}

	protected override void OnInitialized()
	{
		leftBar = new GridRailAdorner(ExtendedItem, adornerPanel, Orientation.Vertical);
		topBar = new GridRailAdorner(ExtendedItem, adornerPanel, Orientation.Horizontal);
		RelativePlacement relativePlacement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Stretch);
		relativePlacement.XOffset -= 6.0;
		AdornerPanel.SetPlacement(leftBar, relativePlacement);
		relativePlacement = new RelativePlacement(HorizontalAlignment.Stretch, VerticalAlignment.Top);
		relativePlacement.YOffset -= 6.0;
		AdornerPanel.SetPlacement(topBar, relativePlacement);
		adornerPanel.Children.Add(leftBar);
		adornerPanel.Children.Add(topBar);
		adornerPanel.Children.Add(_gridBorder);
		Adorners.Add(adornerPanel);
		CreateSplitter();
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		ExtendedItem.Services.Selection.SelectionChanged += Selection_SelectionChanged;
		Panel.SetZIndex(adornerPanel, getParentGridNum(ExtendedItem));
		base.OnInitialized();
	}

	public void SetAllMouseOverVisible()
	{
		foreach (GridSplitterAdorner splitter in splitterList)
		{
			splitter.IsHitTestVisible = true;
		}
	}

	public void ChangeMouseOverVisible(bool visible, int index, int count, bool isRow)
	{
		Grid grid = (Grid)ExtendedItem.Component;
		int num = 0;
		if (isRow)
		{
			foreach (GridSplitterAdorner splitter in splitterList)
			{
				if (splitter is GridRowSplitterAdorner item)
				{
					int num2 = splitterList.IndexOf(item) + 1;
					if (index + num == num2)
					{
						splitter.IsHitTestVisible = visible;
						num++;
						if (num >= count)
						{
							break;
						}
					}
				}
			}
			return;
		}
		foreach (GridSplitterAdorner splitter2 in splitterList)
		{
			if (!(splitter2 is GridColumnSplitterAdorner item2))
			{
				continue;
			}
			int num3 = splitterList.IndexOf(item2) + 1 - grid.RowDefinitions.Count + 1;
			if (index + num == num3)
			{
				splitter2.IsHitTestVisible = visible;
				num++;
				if (num >= count)
				{
					break;
				}
			}
		}
	}

	public void ChangePreview(bool bIsPreView)
	{
		foreach (GridSplitterAdorner splitter in splitterList)
		{
			splitter.IsPreview = bIsPreView;
		}
		_gridBorder.IsPreview = bIsPreView;
		if (leftBar.IsPreview != bIsPreView)
		{
			leftBar.IsPreview = bIsPreView;
			topBar.IsPreview = bIsPreView;
			leftBar.InvalidateVisual();
			topBar.InvalidateVisual();
		}
		_bIsPreview = bIsPreView;
	}

	private void Selection_SelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		ISelectionService selectionService = sender as ISelectionService;
		bool bIsPreView = false;
		if (selectionService.SelectedItems.Contains(ExtendedItem))
		{
			bIsPreView = true;
		}
		ChangePreview(bIsPreView);
	}

	protected override void OnRemove()
	{
		ExtendedItem.PropertyChanged -= OnPropertyChanged;
		ExtendedItem.Services.Selection.SelectionChanged -= Selection_SelectionChanged;
		base.OnRemove();
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "RowDefinitions" || e.PropertyName == "ColumnDefinitions")
		{
			CreateSplitter();
			topBar.InvalidateVisual();
			leftBar.InvalidateVisual();
		}
	}

	private void CreateSplitter()
	{
		if (requireSplitterRecreation)
		{
			return;
		}
		requireSplitterRecreation = true;
		Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
		{
			requireSplitterRecreation = false;
			foreach (GridSplitterAdorner splitter in splitterList)
			{
				adornerPanel.Children.Remove(splitter);
			}
			splitterList.Clear();
			Grid grid = (Grid)ExtendedItem.Component;
			bool bIsPreview = _bIsPreview;
			_gridBorder.IsPreview = bIsPreview;
			IList<DesignItem> collectionElements = ExtendedItem.Properties["RowDefinitions"].CollectionElements;
			for (int i = 1; i < grid.RowDefinitions.Count; i++)
			{
				RowDefinition row = grid.RowDefinitions[i];
				GridRowSplitterAdorner gridRowSplitterAdorner = new GridRowSplitterAdorner(leftBar, ExtendedItem, collectionElements[i - 1], collectionElements[i]);
				AdornerPanel.SetPlacement(gridRowSplitterAdorner, new RowSplitterPlacement(row));
				adornerPanel.Children.Add(gridRowSplitterAdorner);
				splitterList.Add(gridRowSplitterAdorner);
			}
			collectionElements = ExtendedItem.Properties["ColumnDefinitions"].CollectionElements;
			for (int j = 1; j < grid.ColumnDefinitions.Count; j++)
			{
				ColumnDefinition column = grid.ColumnDefinitions[j];
				GridColumnSplitterAdorner gridColumnSplitterAdorner = new GridColumnSplitterAdorner(topBar, ExtendedItem, collectionElements[j - 1], collectionElements[j]);
				AdornerPanel.SetPlacement(gridColumnSplitterAdorner, new ColumnSplitterPlacement(column));
				adornerPanel.Children.Add(gridColumnSplitterAdorner);
				splitterList.Add(gridColumnSplitterAdorner);
			}
		}));
	}
}
