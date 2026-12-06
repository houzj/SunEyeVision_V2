using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class RenderTransformOriginExtension : SelectionAdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	private RenderTransformOriginThumb renderTransformOriginThumb;

	/// <summary>An array containing this.ExtendedItem as only element</summary>
	private readonly DesignItem[] extendedItemArray = new DesignItem[1];

	private Point renderTransformOrigin = new Point(0.5, 0.5);

	private DependencyPropertyDescriptor renderTransformOriginPropertyDescriptor;

	public RenderTransformOriginExtension()
	{
		adornerPanel = new AdornerPanel();
		adornerPanel.Order = AdornerOrder.Foreground;
		Adorners.Add(adornerPanel);
		CreateRenderTransformOriginThumb();
	}

	private void CreateRenderTransformOriginThumb()
	{
		renderTransformOriginThumb = new RenderTransformOriginThumb();
		renderTransformOriginThumb.Cursor = Cursors.Hand;
		AdornerPanel.SetPlacement(renderTransformOriginThumb, new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top)
		{
			XRelativeToContentWidth = renderTransformOrigin.X,
			YRelativeToContentHeight = renderTransformOrigin.Y
		});
		adornerPanel.Children.Add(renderTransformOriginThumb);
		renderTransformOriginThumb.DragDelta += renderTransformOriginThumb_DragDelta;
		renderTransformOriginThumb.DragCompleted += renderTransformOriginThumb_DragCompleted;
	}

	private void renderTransformOriginThumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).SetValue(new Point(Math.Round(renderTransformOrigin.X, 4), Math.Round(renderTransformOrigin.Y, 4)));
	}

	private void renderTransformOriginThumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		if (AdornerPanel.GetPlacement(renderTransformOriginThumb) is RelativePlacement relativePlacement)
		{
			Vector vector = adornerPanel.RelativeToAbsolute(new Vector(relativePlacement.XRelativeToContentWidth, relativePlacement.YRelativeToContentHeight));
			Vector absolute = vector + new Vector(e.HorizontalChange, e.VerticalChange);
			Vector vector2 = adornerPanel.AbsoluteToRelative(absolute);
			renderTransformOrigin = new Point(vector2.X, vector2.Y);
			ExtendedItem.View.SetValue(UIElement.RenderTransformOriginProperty, renderTransformOrigin);
		}
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		extendedItemArray[0] = ExtendedItem;
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		if (ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).IsSet)
		{
			renderTransformOrigin = (Point)ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).ValueOnInstance;
		}
		AdornerPanel.SetPlacement(renderTransformOriginThumb, new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top)
		{
			XRelativeToContentWidth = renderTransformOrigin.X,
			YRelativeToContentHeight = renderTransformOrigin.Y
		});
		renderTransformOriginPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(UIElement.RenderTransformOriginProperty, typeof(FrameworkElement));
		renderTransformOriginPropertyDescriptor.AddValueChanged(ExtendedItem.Component, OnRenderTransformOriginPropertyChanged);
	}

	private void OnRenderTransformOriginPropertyChanged(object sender, EventArgs e)
	{
		Point point = renderTransformOrigin;
		if (ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).IsSet)
		{
			point = (Point)ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).ValueOnInstance;
		}
		AdornerPanel.SetPlacement(renderTransformOriginThumb, new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top)
		{
			XRelativeToContentWidth = point.X,
			YRelativeToContentHeight = point.Y
		});
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	protected override void OnRemove()
	{
		renderTransformOriginPropertyDescriptor.RemoveValueChanged(ExtendedItem.Component, OnRenderTransformOriginPropertyChanged);
		base.OnRemove();
	}
}
