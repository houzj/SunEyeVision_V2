using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid;

[TemplatePart(Name = "PART_Thumb", Type = typeof(Thumb))]
public class PropertyGridView : Control
{
	private Thumb thumb;

	private static PropertyContextMenu propertyContextMenu;

	public static readonly DependencyProperty FirstColumnWidthProperty;

	public static readonly DependencyProperty SelectedItemsProperty;

	public IPropertyGrid PropertyGrid { get; private set; }

	public double FirstColumnWidth
	{
		get
		{
			return (double)GetValue(FirstColumnWidthProperty);
		}
		set
		{
			SetValue(FirstColumnWidthProperty, value);
		}
	}

	public IEnumerable<DesignItem> SelectedItems
	{
		get
		{
			return (IEnumerable<DesignItem>)GetValue(SelectedItemsProperty);
		}
		set
		{
			SetValue(SelectedItemsProperty, value);
		}
	}

	public event EventHandler<EventArgs> PropertyValidateTipTrans;

	static PropertyGridView()
	{
		propertyContextMenu = new PropertyContextMenu();
		FirstColumnWidthProperty = DependencyProperty.Register("FirstColumnWidth", typeof(double), typeof(PropertyGridView), new PropertyMetadata(120.0));
		SelectedItemsProperty = DependencyProperty.Register("SelectedItems", typeof(IEnumerable<DesignItem>), typeof(PropertyGridView));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGridView), new FrameworkPropertyMetadata(typeof(PropertyGridView)));
	}

	public PropertyGridView()
		: this(null)
	{
	}

	public PropertyGridView(IPropertyGrid pg)
	{
		PropertyGrid = pg ?? new PropertyGrid();
		DataContext = PropertyGrid;
	}

	public override void OnApplyTemplate()
	{
		thumb = GetTemplateChild("PART_Thumb") as Thumb;
		thumb.DragDelta += thumb_DragDelta;
		base.OnApplyTemplate();
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == SelectedItemsProperty)
		{
			PropertyGrid.SelectedItems = SelectedItems;
		}
	}

	public void OnPropertyValidateTipTrans(object sender, EventArgs e)
	{
		PropertyValidateTipTrans?.Invoke(new object(), e);
	}

	protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
	{
		IEnumerable<DependencyObject> visualAncestors = (e.OriginalSource as DependencyObject).GetVisualAncestors();
		Border border = visualAncestors.OfType<Border>().FirstOrDefault((Border b) => b.Name == "uxPropertyNodeRow");
		if (border != null)
		{
			PropertyNode propertyNode = border.DataContext as PropertyNode;
			if (!propertyNode.IsEvent)
			{
				PropertyContextMenu propertyContextMenu = new PropertyContextMenu();
				propertyContextMenu.DataContext = propertyNode;
				propertyContextMenu.Placement = PlacementMode.Bottom;
				propertyContextMenu.HorizontalOffset = -30.0;
				propertyContextMenu.PlacementTarget = border;
				propertyContextMenu.IsOpen = true;
			}
		}
	}

	private void thumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		FirstColumnWidth = Math.Max(0.0, FirstColumnWidth + e.HorizontalChange);
	}
}
