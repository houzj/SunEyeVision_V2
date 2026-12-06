using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class DragTreeViewItem : TreeViewItem
{
	private ContentPresenter part_header;

	public new static readonly DependencyProperty IsSelectedProperty;

	public static readonly DependencyProperty IsDragHoverProperty;

	public static readonly DependencyProperty LevelProperty;

	public new bool IsSelected
	{
		get
		{
			return (bool)GetValue(IsSelectedProperty);
		}
		set
		{
			SetValue(IsSelectedProperty, value);
		}
	}

	public bool IsDragHover
	{
		get
		{
			return (bool)GetValue(IsDragHoverProperty);
		}
		set
		{
			SetValue(IsDragHoverProperty, value);
		}
	}

	internal ContentPresenter HeaderPresenter => (ContentPresenter)Template.FindName("PART_Header", this);

	public int Level
	{
		get
		{
			return (int)GetValue(LevelProperty);
		}
		set
		{
			SetValue(LevelProperty, value);
		}
	}

	public DragTreeView ParentTree { get; private set; }

	static DragTreeViewItem()
	{
		IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(DragTreeViewItem), new FrameworkPropertyMetadata(OnIsSelectedChanged));
		IsDragHoverProperty = DependencyProperty.Register("IsDragHover", typeof(bool), typeof(DragTreeViewItem));
		LevelProperty = DependencyProperty.Register("Level", typeof(int), typeof(DragTreeViewItem));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DragTreeViewItem), new FrameworkPropertyMetadata(typeof(DragTreeViewItem)));
	}

	public DragTreeViewItem()
	{
		Loaded += DragTreeViewItem_Loaded;
		Unloaded += DragTreeViewItem_Unloaded;
	}

	private void DragTreeViewItem_Loaded(object sender, RoutedEventArgs e)
	{
		ParentTree = this.GetVisualAncestors().OfType<DragTreeView>().FirstOrDefault();
		if (ParentTree != null)
		{
			ParentTree.ItemAttached(this);
			ParentTree.FilterChanged += ParentTree_FilterChanged;
		}
	}

	private void ParentTree_FilterChanged(string obj)
	{
		if (ParentTree.ShouldItemBeVisible(this))
		{
			part_header.Visibility = Visibility.Visible;
		}
		else
		{
			part_header.Visibility = Visibility.Collapsed;
		}
	}

	private void DragTreeViewItem_Unloaded(object sender, RoutedEventArgs e)
	{
		if (ParentTree != null)
		{
			ParentTree.ItemDetached(this);
			ParentTree.FilterChanged -= ParentTree_FilterChanged;
		}
		ParentTree = null;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		part_header = GetTemplateChild("PART_Header") as ContentPresenter;
	}

	public static void OnIsSelectedChanged(DependencyObject s, DependencyPropertyChangedEventArgs e)
	{
		if (s is DragTreeViewItem { IsSelected: not false } dragTreeViewItem)
		{
			dragTreeViewItem.BringIntoView();
		}
	}

	protected override void OnVisualParentChanged(DependencyObject oldParent)
	{
		base.OnVisualParentChanged(oldParent);
		if (ItemsControl.ItemsControlFromItemContainer(this) is DragTreeViewItem dragTreeViewItem)
		{
			Level = dragTreeViewItem.Level + 1;
		}
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == IsSelectedProperty && ParentTree != null)
		{
			ParentTree.ItemIsSelectedChanged(this);
		}
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new DragTreeViewItem();
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is DragTreeViewItem;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!(e.Source is ToggleButton) && !(e.Source is ItemsPresenter))
		{
			ParentTree.ItemMouseDown(this);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		if (ParentTree != null)
		{
			ParentTree.ItemMouseUp(this);
		}
	}
}
