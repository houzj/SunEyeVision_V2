using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Adorner that displays the margin of a control in a Grid.
/// </summary>
public class CanvasPositionHandle : MarginHandle
{
	private Path line1;

	private Path line2;

	private readonly Canvas canvas;

	private readonly DesignItem adornedControlItem;

	private readonly AdornerPanel adornerPanel;

	private readonly HandleOrientation orientation;

	private readonly FrameworkElement adornedControl;

	/// <summary> This grid contains the handle line and the endarrow.</summary>
	private DependencyPropertyDescriptor leftDescriptor;

	private DependencyPropertyDescriptor rightDescriptor;

	private DependencyPropertyDescriptor topDescriptor;

	private DependencyPropertyDescriptor bottomDescriptor;

	private DependencyPropertyDescriptor widthDescriptor;

	private DependencyPropertyDescriptor heightDescriptor;

	/// <summary>
	/// Gets/Sets the angle by which the Canvas display has to be rotated
	/// </summary>
	public override double TextTransform
	{
		get
		{
			if ((double)orientation == 90.0 || (double)orientation == 180.0)
			{
				return 180.0;
			}
			if ((double)orientation == 270.0)
			{
				return 0.0;
			}
			return (double)orientation;
		}
		set
		{
		}
	}

	static CanvasPositionHandle()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CanvasPositionHandle), new FrameworkPropertyMetadata(typeof(CanvasPositionHandle)));
		MarginHandle.HandleLengthOffset = 2.0;
	}

	public override void OnApplyTemplate()
	{
		line1 = GetTemplateChild("line1") as Path;
		line2 = GetTemplateChild("line2") as Path;
		base.OnApplyTemplate();
	}

	public CanvasPositionHandle(DesignItem adornedControlItem, AdornerPanel adornerPanel, HandleOrientation orientation)
	{
		this.adornedControlItem = adornedControlItem;
		this.adornerPanel = adornerPanel;
		this.orientation = orientation;
		Angle = (double)orientation;
		canvas = (Canvas)(adornedControlItem.Parent?.Component);
		adornedControl = (FrameworkElement)adornedControlItem.Component;
		Stub = new MarginStub(this);
		ShouldBeVisible = true;
		leftDescriptor = DependencyPropertyDescriptor.FromProperty(Canvas.LeftProperty, adornedControlItem.Component.GetType());
		leftDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		rightDescriptor = DependencyPropertyDescriptor.FromProperty(Canvas.RightProperty, adornedControlItem.Component.GetType());
		rightDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		topDescriptor = DependencyPropertyDescriptor.FromProperty(Canvas.TopProperty, adornedControlItem.Component.GetType());
		topDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		bottomDescriptor = DependencyPropertyDescriptor.FromProperty(Canvas.BottomProperty, adornedControlItem.Component.GetType());
		bottomDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		widthDescriptor = DependencyPropertyDescriptor.FromProperty(FrameworkElement.WidthProperty, adornedControlItem.Component.GetType());
		widthDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		heightDescriptor = DependencyPropertyDescriptor.FromProperty(FrameworkElement.WidthProperty, adornedControlItem.Component.GetType());
		heightDescriptor.AddValueChanged(adornedControl, OnPropertyChanged);
		BindAndPlaceHandle();
	}

	private void OnPropertyChanged(object sender, EventArgs e)
	{
		BindAndPlaceHandle();
	}

	/// <summary>
	/// Binds the <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.MarginHandle.HandleLength" /> to the margin and place the handles.
	/// </summary>
	private void BindAndPlaceHandle()
	{
		if (!adornerPanel.Children.Contains(this))
		{
			adornerPanel.Children.Add(this);
		}
		if (!adornerPanel.Children.Contains(Stub))
		{
			adornerPanel.Children.Add(Stub);
		}
		RelativePlacement relativePlacement = new RelativePlacement();
		switch (orientation)
		{
		case HandleOrientation.Left:
		{
			double num3 = (double)leftDescriptor.GetValue(adornedControl);
			if (double.IsNaN(num3))
			{
				num3 = (double)rightDescriptor.GetValue(adornedControl);
				num3 = canvas.ActualWidth - (PlacementOperation.GetRealElementSize(adornedControl).Width + num3);
			}
			else if (line1 != null)
			{
				line1.StrokeDashArray.Clear();
				line2.StrokeDashArray.Clear();
			}
			HandleLength = num3;
			relativePlacement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Center);
			relativePlacement.XOffset = 0.0 - MarginHandle.HandleLengthOffset;
			break;
		}
		case HandleOrientation.Top:
		{
			double num4 = (double)topDescriptor.GetValue(adornedControl);
			if (double.IsNaN(num4))
			{
				num4 = (double)bottomDescriptor.GetValue(adornedControl);
				num4 = canvas.ActualHeight - (PlacementOperation.GetRealElementSize(adornedControl).Height + num4);
			}
			else if (line1 != null)
			{
				line1.StrokeDashArray.Clear();
				line2.StrokeDashArray.Clear();
			}
			HandleLength = num4;
			relativePlacement = new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Top);
			relativePlacement.YOffset = 0.0 - MarginHandle.HandleLengthOffset;
			break;
		}
		case HandleOrientation.Right:
		{
			double num2 = (double)rightDescriptor.GetValue(adornedControl);
			if (double.IsNaN(num2))
			{
				num2 = (double)leftDescriptor.GetValue(adornedControl);
				num2 = canvas.ActualWidth - (PlacementOperation.GetRealElementSize(adornedControl).Width + num2);
			}
			else if (line1 != null)
			{
				line1.StrokeDashArray.Clear();
				line2.StrokeDashArray.Clear();
			}
			HandleLength = num2;
			relativePlacement = new RelativePlacement(HorizontalAlignment.Right, VerticalAlignment.Center);
			relativePlacement.XOffset = MarginHandle.HandleLengthOffset;
			break;
		}
		case HandleOrientation.Bottom:
		{
			double num = (double)bottomDescriptor.GetValue(adornedControl);
			if (double.IsNaN(num))
			{
				num = (double)topDescriptor.GetValue(adornedControl);
				num = canvas.ActualHeight - (PlacementOperation.GetRealElementSize(adornedControl).Height + num);
			}
			else if (line1 != null)
			{
				line1.StrokeDashArray.Clear();
				line2.StrokeDashArray.Clear();
			}
			HandleLength = num;
			relativePlacement = new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Bottom);
			relativePlacement.YOffset = MarginHandle.HandleLengthOffset;
			break;
		}
		}
		AdornerPanel.SetPlacement(this, relativePlacement);
		Visibility = Visibility.Visible;
	}
}
