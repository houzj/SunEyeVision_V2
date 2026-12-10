using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// The resize thumb around a component.
/// </summary>
public sealed class RotateThumbExtension : SelectionAdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	private readonly Thumb thumb;

	/// <summary>An array containing this.ExtendedItem as only element</summary>
	private readonly DesignItem[] extendedItemArray = new DesignItem[1];

	private IPlacementBehavior resizeBehavior;

	private PlacementOperation operation;

	private Point centerPoint;

	private UIElement parent;

	private Vector startVector;

	private RotateTransform rotateTransform;

	private double initialAngle;

	private DesignItem rtTransform;

	public RotateThumbExtension()
	{
		adornerPanel = new AdornerPanel();
		adornerPanel.Order = AdornerOrder.Foreground;
		Adorners.Add(adornerPanel);
		thumb = CreateRotateThumb();
	}

	private DesignerThumb CreateRotateThumb()
	{
		DesignerThumb designerThumb = new RotateThumb();
		designerThumb.Cursor = Cursors.Hand;
		designerThumb.Cursor = ZoomControl.GetCursor("pack://application:,,,/SunEyeVision.Frontend.Resources;component/ImageResources/rotate.cur");
		designerThumb.Alignment = PlacementAlignment.Top;
		AdornerPanel.SetPlacement(designerThumb, new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Top)
		{
			WidthRelativeToContentWidth = 1.0,
			HeightOffset = 0.0
		});
		adornerPanel.Children.Add(designerThumb);
		DragListener dragListener = new DragListener(designerThumb);
		dragListener.Started += drag_Rotate_Started;
		dragListener.Changed += drag_Rotate_Changed;
		dragListener.Completed += drag_Rotate_Completed;
		return designerThumb;
	}

	private void drag_Rotate_Started(DragListener drag)
	{
		FrameworkElement frameworkElement = ExtendedItem.Component as FrameworkElement;
		parent = VisualTreeHelper.GetParent(frameworkElement) as UIElement;
		centerPoint = frameworkElement.TranslatePoint(new Point(frameworkElement.ActualWidth * frameworkElement.RenderTransformOrigin.X, frameworkElement.ActualHeight * frameworkElement.RenderTransformOrigin.Y), parent);
		Point position = Mouse.GetPosition(parent);
		startVector = Point.Subtract(position, centerPoint);
		if (rotateTransform == null)
		{
			initialAngle = 0.0;
		}
		else
		{
			initialAngle = rotateTransform.Angle;
		}
		rtTransform = ExtendedItem.Properties[UIElement.RenderTransformProperty].Value;
		operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
	}

	private void drag_Rotate_Changed(DragListener drag)
	{
		Point position = Mouse.GetPosition(parent);
		Vector vector = Point.Subtract(position, centerPoint);
		double value = Vector.AngleBetween(startVector, vector);
		double num = initialAngle + Math.Round(value, 0);
		if (!Keyboard.IsKeyDown(Key.LeftCtrl))
		{
			num = (int)num / 15 * 15;
		}
		ModelTools.ApplyTransform(ExtendedItem, new RotateTransform
		{
			Angle = num
		}, relative: false);
	}

	private void drag_Rotate_Completed(DragListener drag)
	{
		operation.Commit();
	}

	protected override void OnInitialized()
	{
		if (ExtendedItem.Component is WindowClone)
		{
			return;
		}
		base.OnInitialized();
		extendedItemArray[0] = ExtendedItem;
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		Services.Selection.PrimarySelectionChanged += OnPrimarySelectionChanged;
		resizeBehavior = PlacementOperation.GetPlacementBehavior(extendedItemArray);
		OnPrimarySelectionChanged(null, null);
		FrameworkElement frameworkElement = ExtendedItem.Component as FrameworkElement;
		rotateTransform = frameworkElement.RenderTransform as RotateTransform;
		if (rotateTransform == null && frameworkElement.RenderTransform is TransformGroup transformGroup)
		{
			rotateTransform = transformGroup.Children.FirstOrDefault((Transform x) => x is RotateTransform) as RotateTransform;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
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
		foreach (RotateThumb child in adornerPanel.Children)
		{
			child.IsPrimarySelection = isPrimarySelection;
		}
	}
}
