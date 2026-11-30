using System;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base.ExternAdorner;

public class VirualForToolBoxGragDrop : AdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	private readonly AdornerPanel subAdornerPanel;

	private UIElement context;

	private Point _offset;

	private DiagramItem diagramItem;

	private Grid grid;

	private bool isDragOvered = false;

	public VirualForToolBoxGragDrop()
	{
		adornerPanel = new AdornerPanelAttachToWorkArea();
		Adorners.Add(adornerPanel);
		subAdornerPanel = new AdornerPanel
		{
			IsAdornedElementTransformToWorkAreaElement = false
		};
	}

	protected override void OnInitialized()
	{
		context = ExtendedItem.ExtensionDecorator.Services.GetService<IExtensionProvidePanel>() as UIElement;
		DragDrop.AddPreviewDragOverHandler(context, _dragOver);
		DragDrop.AddPreviewDropHandler(context, _dragDrop);
		if (ExtendedItem is ToolItemGrid)
		{
			adornerPanel.WorkAreaElement = context;
			diagramItem = new DiagramItem();
			grid = new Grid
			{
				Opacity = 0.7,
				Margin = new Thickness(1.0, 1.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Left,
				IsHitTestVisible = false
			};
			grid.Children.Add(diagramItem);
			subAdornerPanel.Children.Add(grid);
			adornerPanel.Children.Add(subAdornerPanel);
		}
		base.OnInitialized();
	}

	private void _dragDrop(object sender, DragEventArgs e)
	{
		if (!isDragOvered)
		{
			e.Handled = true;
			return;
		}
		IDataObject data = e.Data;
		if (data != null)
		{
			data.SetData(diagramItem);
			data.SetData(new Point(subAdornerPanel.OffsetLeft, subAdornerPanel.OffsetTop));
		}
	}

	private void _dragOver(object sender, DragEventArgs e)
	{
		Point position = e.GetPosition(adornerPanel.WorkAreaElement);
		double offsetLeft = subAdornerPanel.OffsetLeft;
		double offsetTop = subAdornerPanel.OffsetTop;
		double left = offsetLeft;
		double top = offsetTop;
		bool flag = false;
		isDragOvered = true;
		if (_offset.X == 0.0)
		{
			_offset = new Point(grid.ActualWidth / 2.0, grid.ActualHeight / 2.0);
		}
		if (Math.Abs(position.X - _offset.X - offsetLeft) > 3.0)
		{
			left = Math.Round((position.X - _offset.X) / 5.0) * 5.0;
			flag = true;
		}
		if (Math.Abs(position.Y - _offset.Y - offsetTop) > 3.0)
		{
			top = Math.Round((position.Y - _offset.Y) / 5.0) * 5.0;
			flag = true;
		}
		if (flag)
		{
			subAdornerPanel.SetOffsets(left, top);
		}
	}

	protected override void OnRemove()
	{
		DragDrop.RemovePreviewDragOverHandler(context, _dragOver);
		DragDrop.RemovePreviewDropHandler(context, _dragDrop);
		base.OnRemove();
	}
}
