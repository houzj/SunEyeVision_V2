using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using SunEyeVision.Controls.Core;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// The resize thumb around a component.
/// </summary>
[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
[ExtensionFor(typeof(FrameworkElement))]
public sealed class ResizeThumbExtension : SelectionAdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	private readonly DesignerThumb[] _designerThumbs;

	/// <summary>An array containing this.ExtendedItem as only element</summary>
	private readonly DesignItem[] extendedItemArray = new DesignItem[1];

	private IPlacementBehavior resizeBehavior;

	private PlacementOperation operation;

	private ChangeGroup changeGroup;

	private bool _isResizing;

	private Size oldSize;

	/// <summary>
	/// Gets whether this extension is resizing any element.
	/// </summary>
	public bool IsResizing => _isResizing;

	public ResizeThumbExtension()
	{
		adornerPanel = new AdornerPanel();
		adornerPanel.Order = AdornerOrder.Foreground;
		Adorners.Add(adornerPanel);
		_designerThumbs = new DesignerThumb[8]
		{
			CreateThumb(PlacementAlignment.TopLeft, Cursors.SizeNWSE),
			CreateThumb(PlacementAlignment.Top, Cursors.SizeNS),
			CreateThumb(PlacementAlignment.TopRight, Cursors.SizeNESW),
			CreateThumb(PlacementAlignment.Left, Cursors.SizeWE),
			CreateThumb(PlacementAlignment.Right, Cursors.SizeWE),
			CreateThumb(PlacementAlignment.BottomLeft, Cursors.SizeNESW),
			CreateThumb(PlacementAlignment.Bottom, Cursors.SizeNS),
			CreateThumb(PlacementAlignment.BottomRight, Cursors.SizeNWSE)
		};
	}

	private DesignerThumb CreateThumb(PlacementAlignment alignment, Cursor cursor)
	{
		DesignerThumb designerThumb = new ResizeThumb(cursor == Cursors.SizeNS, cursor == Cursors.SizeWE);
		designerThumb.Cursor = cursor;
		designerThumb.Alignment = alignment;
		AdornerPanel.SetPlacement(designerThumb, Place(ref designerThumb, alignment));
		adornerPanel.Children.Add(designerThumb);
		DragListener dragListener = new DragListener(designerThumb);
		dragListener.Started += drag_Started;
		dragListener.Changed += drag_Changed;
		dragListener.Completed += drag_Completed;
		return designerThumb;
	}

	/// <summary>
	/// Places resize thumbs at their respective positions
	/// and streches out thumbs which are at the center of outline to extend resizability across the whole outline
	/// </summary>
	/// <param name="designerThumb"></param>
	/// <param name="alignment"></param>
	/// <returns></returns>
	private RelativePlacement Place(ref DesignerThumb designerThumb, PlacementAlignment alignment)
	{
		RelativePlacement relativePlacement = new RelativePlacement(alignment.Horizontal, alignment.Vertical);
		if (alignment.Horizontal == HorizontalAlignment.Center)
		{
			relativePlacement.WidthRelativeToContentWidth = 1.0;
			relativePlacement.HeightOffset = 6.0;
			designerThumb.Opacity = 0.0;
			return relativePlacement;
		}
		if (alignment.Vertical == VerticalAlignment.Center)
		{
			relativePlacement.HeightRelativeToContentHeight = 1.0;
			relativePlacement.WidthOffset = 6.0;
			designerThumb.Opacity = 0.0;
			return relativePlacement;
		}
		relativePlacement.WidthOffset = 6.0;
		relativePlacement.HeightOffset = 6.0;
		return relativePlacement;
	}

	private void drag_Started(DragListener drag)
	{
		drag.Transform = ExtendedItem.GetCompleteAppliedTransformationToView();
		oldSize = new Size(ModelTools.GetWidth(ExtendedItem.View), ModelTools.GetHeight(ExtendedItem.View));
		if (resizeBehavior != null)
		{
			operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
		}
		else
		{
			changeGroup = ExtendedItem.Context.OpenGroup("Resize", extendedItemArray);
		}
		_isResizing = true;
		ShowSizeAndHideHandles();
	}

	private void drag_Changed(DragListener drag)
	{
		double num = 0.0;
		double num2 = 0.0;
		PlacementAlignment alignment = (drag.Target as DesignerThumb).Alignment;
		Vector delta = drag.Delta;
		if (alignment.Horizontal == HorizontalAlignment.Left)
		{
			num = 0.0 - delta.X;
		}
		if (alignment.Horizontal == HorizontalAlignment.Right)
		{
			num = delta.X;
		}
		if (alignment.Vertical == VerticalAlignment.Top)
		{
			num2 = 0.0 - delta.Y;
		}
		if (alignment.Vertical == VerticalAlignment.Bottom)
		{
			num2 = delta.Y;
		}
		if ((Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)) && alignment.Horizontal != HorizontalAlignment.Center && alignment.Vertical != VerticalAlignment.Center)
		{
			if (num > num2)
			{
				num = num2;
			}
			else
			{
				num2 = num;
			}
		}
		double num3 = Math.Max(0.0, oldSize.Width + num);
		double num4 = Math.Max(0.0, oldSize.Height + num2);
		if (ExtendedItem.Component is IAspectRatio)
		{
			double aspectRatio = ((IAspectRatio)ExtendedItem.Component).AspectRatio;
			bool flag = false;
			double num5 = Math.Abs(num3 - oldSize.Width) / oldSize.Width;
			double num6 = Math.Abs(num4 - oldSize.Height) / oldSize.Height;
			if (num5 > num6)
			{
				flag = true;
			}
			if (flag)
			{
				num4 = num3 / aspectRatio;
			}
			else
			{
				num3 = num4 * aspectRatio;
			}
		}
		if (operation == null)
		{
			return;
		}
		if (operation.CurrentContainerBehavior is GridPlacementSupport)
		{
			HorizontalAlignment horizontalAlignment = (HorizontalAlignment)ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
			VerticalAlignment verticalAlignment = (VerticalAlignment)ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
			if (horizontalAlignment == HorizontalAlignment.Stretch && verticalAlignment == VerticalAlignment.Stretch)
			{
				return;
			}
			if (horizontalAlignment == HorizontalAlignment.Stretch)
			{
				ExtendedItem.Properties.GetProperty(FrameworkElement.WidthProperty).SetValue(double.NaN);
			}
			else
			{
				ExtendedItem.Properties.GetProperty(FrameworkElement.WidthProperty).SetValue(num3);
			}
			if (verticalAlignment == VerticalAlignment.Stretch)
			{
				ExtendedItem.Properties.GetProperty(FrameworkElement.HeightProperty).SetValue(double.NaN);
			}
			else
			{
				ExtendedItem.Properties.GetProperty(FrameworkElement.HeightProperty).SetValue(num4);
			}
		}
		else
		{
			ModelTools.Resize(ExtendedItem, num3, num4);
		}
		PlacementInformation placementInformation = operation.PlacedItems[0];
		Rect originalBounds = placementInformation.OriginalBounds;
		if (alignment.Horizontal == HorizontalAlignment.Left)
		{
			originalBounds.X = Math.Min(originalBounds.Right, originalBounds.X - num);
		}
		if (alignment.Vertical == VerticalAlignment.Top)
		{
			originalBounds.Y = Math.Min(originalBounds.Bottom, originalBounds.Y - num2);
		}
		originalBounds.Width = num3;
		originalBounds.Height = num4;
		placementInformation.Bounds = originalBounds.Round();
		placementInformation.ResizeThumbAlignment = alignment;
		operation.CurrentContainerBehavior.BeforeSetPosition(operation);
		operation.CurrentContainerBehavior.SetPosition(placementInformation);
	}

	private void drag_Completed(DragListener drag)
	{
		if (operation != null)
		{
			if (drag.IsCanceled)
			{
				operation.Abort();
			}
			else
			{
				operation.Commit();
			}
			operation = null;
		}
		else
		{
			if (drag.IsCanceled)
			{
				changeGroup.Abort();
			}
			else
			{
				changeGroup.Commit();
			}
			changeGroup = null;
		}
		_isResizing = false;
		HideSizeAndShowHandles();
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		extendedItemArray[0] = ExtendedItem;
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		Services.Selection.PrimarySelectionChanged += OnPrimarySelectionChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		UpdateAdornerVisibility();
		OnPrimarySelectionChanged(null, null);
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		UpdateAdornerVisibility();
	}

	protected override void OnRemove()
	{
		ExtendedItem.PropertyChanged -= OnPropertyChanged;
		Services.Selection.PrimarySelectionChanged -= OnPrimarySelectionChanged;
		base.OnRemove();
	}

	private void OnPrimarySelectionChanged(object sender, EventArgs e)
	{
		bool isPrimarySelection = Services.Selection.PrimarySelection == ExtendedItem;
		foreach (DesignerThumb child in adornerPanel.Children)
		{
			child.IsPrimarySelection = isPrimarySelection;
		}
	}

	private void UpdateAdornerVisibility()
	{
		FrameworkElement frameworkElement = ExtendedItem.View as FrameworkElement;
		DesignerThumb[] designerThumbs = _designerThumbs;
		foreach (DesignerThumb designerThumb in designerThumbs)
		{
			bool flag = resizeBehavior != null && resizeBehavior.CanPlace(extendedItemArray, PlacementType.Resize, designerThumb.Alignment);
			designerThumb.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
		}
	}

	private void ShowSizeAndHideHandles()
	{
		SizeDisplayExtension sizeDisplayExtension = null;
		MarginHandleExtension marginHandleExtension = null;
		foreach (Extension extension in ExtendedItem.Extensions)
		{
			if (extension is SizeDisplayExtension)
			{
				sizeDisplayExtension = extension as SizeDisplayExtension;
			}
			if (extension is MarginHandleExtension)
			{
				marginHandleExtension = extension as MarginHandleExtension;
			}
		}
		if (sizeDisplayExtension != null)
		{
			sizeDisplayExtension.HeightDisplay.Visibility = Visibility.Visible;
			sizeDisplayExtension.WidthDisplay.Visibility = Visibility.Visible;
		}
		marginHandleExtension?.HideHandles();
	}

	private void HideSizeAndShowHandles()
	{
		SizeDisplayExtension sizeDisplayExtension = null;
		MarginHandleExtension marginHandleExtension = null;
		foreach (Extension extension in ExtendedItem.Extensions)
		{
			if (extension is SizeDisplayExtension)
			{
				sizeDisplayExtension = extension as SizeDisplayExtension;
			}
			if (extension is MarginHandleExtension)
			{
				marginHandleExtension = extension as MarginHandleExtension;
			}
		}
		if (sizeDisplayExtension != null)
		{
			sizeDisplayExtension.HeightDisplay.Visibility = Visibility.Hidden;
			sizeDisplayExtension.WidthDisplay.Visibility = Visibility.Hidden;
		}
		marginHandleExtension?.ShowHandles();
	}
}
