using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class DragTreeView : TreeView
{
	private DragTreeViewItem dropTarget;

	private DragTreeViewItem treeItem;

	private DragTreeViewItem dropAfter;

	private int part;

	private bool dropInside;

	private bool dropCopy;

	private bool canDrop;

	private Border insertLine;

	public static readonly DependencyProperty RootProperty;

	public static readonly DependencyProperty FilterProperty;

	internal HashSet<DragTreeViewItem> Selection = new HashSet<DragTreeViewItem>();

	private DragTreeViewItem upSelection;

	public object Root
	{
		get
		{
			return GetValue(RootProperty);
		}
		set
		{
			SetValue(RootProperty, value);
		}
	}

	public string Filter
	{
		get
		{
			return (string)GetValue(FilterProperty);
		}
		set
		{
			SetValue(FilterProperty, value);
		}
	}

	public event Action<string> FilterChanged;

	static DragTreeView()
	{
		RootProperty = DependencyProperty.Register("Root", typeof(object), typeof(DragTreeView));
		FilterProperty = DependencyProperty.Register("Filter", typeof(string), typeof(DragTreeView), new PropertyMetadata(OnFilterPropertyChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DragTreeView), new FrameworkPropertyMetadata(typeof(DragTreeView)));
	}

	public DragTreeView()
	{
		AllowDrop = true;
		new DragListener(this).DragStarted += DragTreeView_DragStarted;
	}

	private static void OnFilterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DragTreeView dragTreeView = d as DragTreeView;
		dragTreeView.FilterChanged?.Invoke(dragTreeView.Filter);
	}

	public virtual bool ShouldItemBeVisible(DragTreeViewItem dragTreeViewitem)
	{
		return true;
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == RootProperty)
		{
			ItemsSource = new object[1] { Root };
		}
	}

	private void DragTreeView_DragStarted(object sender, MouseButtonEventArgs e)
	{
		DragDrop.DoDragDrop(this, this, DragDropEffects.All);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		insertLine = (Border)Template.FindName("PART_InsertLine", this);
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new DragTreeViewItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is DragTreeViewItem;
	}

	protected override void OnDragEnter(DragEventArgs e)
	{
		ProcessDrag(e);
	}

	protected override void OnDragOver(DragEventArgs e)
	{
		ProcessDrag(e);
	}

	protected override void OnDrop(DragEventArgs e)
	{
		ProcessDrop(e);
	}

	protected override void OnDragLeave(DragEventArgs e)
	{
		HideDropMarker();
	}

	private void PrepareDropInfo(DragEventArgs e)
	{
		dropTarget = null;
		dropAfter = null;
		treeItem = (e.OriginalSource as DependencyObject).GetVisualAncestors().OfType<DragTreeViewItem>().FirstOrDefault();
		if (treeItem == null)
		{
			return;
		}
		DragTreeViewItem dragTreeViewItem = ItemsControl.ItemsControlFromItemContainer(treeItem) as DragTreeViewItem;
		ContentPresenter headerPresenter = treeItem.HeaderPresenter;
		part = (int)(e.GetPosition(headerPresenter).Y / (headerPresenter.ActualHeight / 3.0));
		dropCopy = Keyboard.IsKeyDown(Key.LeftCtrl);
		dropInside = false;
		if (part == 1 || dragTreeViewItem == null)
		{
			dropTarget = treeItem;
			dropInside = true;
			if (treeItem.Items.Count > 0)
			{
				dropAfter = treeItem.ItemContainerGenerator.ContainerFromIndex(treeItem.Items.Count - 1) as DragTreeViewItem;
			}
		}
		else if (part == 0)
		{
			dropTarget = dragTreeViewItem;
			int num = dropTarget.ItemContainerGenerator.IndexFromContainer(treeItem);
			if (num > 0)
			{
				dropAfter = dropTarget.ItemContainerGenerator.ContainerFromIndex(num - 1) as DragTreeViewItem;
			}
		}
		else
		{
			dropTarget = dragTreeViewItem;
			dropAfter = treeItem;
		}
	}

	private void ProcessDrag(DragEventArgs e)
	{
		e.Effects = DragDropEffects.None;
		e.Handled = true;
		canDrop = false;
		if (e.Data != null && e.Data.GetData(GetType()) == this)
		{
			HideDropMarker();
			PrepareDropInfo(e);
			if (dropTarget != null && CanInsertInternal())
			{
				canDrop = true;
				e.Effects = (dropCopy ? DragDropEffects.Copy : DragDropEffects.Move);
				DrawDropMarker();
			}
		}
	}

	private void ProcessDrop(DragEventArgs e)
	{
		HideDropMarker();
		if (canDrop)
		{
			InsertInternal();
		}
	}

	private void DrawDropMarker()
	{
		if (dropInside)
		{
			dropTarget.IsDragHover = true;
			return;
		}
		ContentPresenter headerPresenter = treeItem.HeaderPresenter;
		Point point = headerPresenter.TransformToVisual(this).Transform(new Point(0.0, (part == 0) ? 0.0 : headerPresenter.ActualHeight));
		insertLine.Visibility = Visibility.Visible;
		insertLine.Margin = new Thickness(point.X, point.Y, 0.0, 0.0);
	}

	private void HideDropMarker()
	{
		insertLine.Visibility = Visibility.Collapsed;
		if (dropTarget != null)
		{
			dropTarget.IsDragHover = false;
		}
	}

	internal void ItemMouseDown(DragTreeViewItem item)
	{
		upSelection = null;
		bool flag = Keyboard.IsKeyDown(Key.LeftCtrl);
		if (Selection.Contains(item))
		{
			if (flag)
			{
				Unselect(item);
			}
			else
			{
				upSelection = item;
			}
		}
		else if (flag)
		{
			Select(item);
		}
		else
		{
			SelectOnly(item);
		}
	}

	internal void ItemMouseUp(DragTreeViewItem item)
	{
		if (upSelection == item)
		{
			SelectOnly(item);
		}
		upSelection = null;
	}

	internal void ItemAttached(DragTreeViewItem item)
	{
		if (item.IsSelected)
		{
			Selection.Add(item);
		}
	}

	internal void ItemDetached(DragTreeViewItem item)
	{
		if (item.IsSelected)
		{
			Selection.Remove(item);
		}
	}

	internal void ItemIsSelectedChanged(DragTreeViewItem item)
	{
		if (item.IsSelected)
		{
			Selection.Add(item);
		}
		else
		{
			Selection.Remove(item);
		}
	}

	private void Select(DragTreeViewItem item)
	{
		Selection.Add(item);
		item.IsSelected = true;
		OnSelectionChanged();
	}

	private void Unselect(DragTreeViewItem item)
	{
		Selection.Remove(item);
		item.IsSelected = false;
		OnSelectionChanged();
	}

	protected virtual void SelectOnly(DragTreeViewItem item)
	{
		ClearSelection();
		Select(item);
		OnSelectionChanged();
	}

	private void ClearSelection()
	{
		DragTreeViewItem[] array = Selection.ToArray();
		foreach (DragTreeViewItem dragTreeViewItem in array)
		{
			dragTreeViewItem.IsSelected = false;
		}
		Selection.Clear();
		OnSelectionChanged();
	}

	private void OnSelectionChanged()
	{
	}

	private bool CanInsertInternal()
	{
		if (!dropCopy)
		{
			DragTreeViewItem dragTreeViewItem = dropTarget;
			do
			{
				if (Selection.Contains(dragTreeViewItem))
				{
					return false;
				}
				dragTreeViewItem = ItemsControl.ItemsControlFromItemContainer(dragTreeViewItem) as DragTreeViewItem;
			}
			while (dragTreeViewItem != null);
			if (Selection.Contains(dropAfter))
			{
				return false;
			}
		}
		return CanInsert(dropTarget, Selection.ToArray(), dropAfter, dropCopy);
	}

	private void InsertInternal()
	{
		DragTreeViewItem[] items = Selection.ToArray();
		if (!dropCopy)
		{
			DragTreeViewItem[] array = Selection.ToArray();
			foreach (DragTreeViewItem dragTreeViewItem in array)
			{
				if (ItemsControl.ItemsControlFromItemContainer(dragTreeViewItem) is DragTreeViewItem target)
				{
					Remove(target, dragTreeViewItem);
				}
			}
		}
		Insert(dropTarget, items, dropAfter, dropCopy);
	}

	protected virtual bool CanInsert(DragTreeViewItem target, DragTreeViewItem[] items, DragTreeViewItem after, bool copy)
	{
		return true;
	}

	protected virtual void Insert(DragTreeViewItem target, DragTreeViewItem[] items, DragTreeViewItem after, bool copy)
	{
	}

	protected virtual void Remove(DragTreeViewItem target, DragTreeViewItem item)
	{
	}
}
