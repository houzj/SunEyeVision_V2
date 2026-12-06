using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Adorner that displays the margin of a control in a Grid.
/// </summary>
public class MarginHandle : Control
{
	/// <summary>
	/// Places the Handle with a certain offset so the Handle does not interfere with selection outline.
	/// </summary>
	public static double HandleLengthOffset;

	/// <summary>
	/// Dependency property for <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.MarginHandle.HandleLength" />.
	/// </summary>
	public static readonly DependencyProperty HandleLengthProperty;

	private readonly Grid grid;

	private readonly DesignItem adornedControlItem;

	private readonly AdornerPanel adornerPanel;

	private readonly HandleOrientation orientation;

	private readonly FrameworkElement adornedControl;

	/// <summary> This grid contains the handle line and the endarrow.</summary>
	private Grid lineArrow;

	/// <summary>
	/// Gets/Sets the length of Margin Handle.
	/// </summary>
	public double HandleLength
	{
		get
		{
			return (double)GetValue(HandleLengthProperty);
		}
		set
		{
			SetValue(HandleLengthProperty, value);
		}
	}

	/// <summary>
	/// Gets the Stub for this handle
	/// </summary>
	public MarginStub Stub { get; protected set; }

	/// <summary>
	/// Gets/Sets the angle by which handle rotates.
	/// </summary>
	public double Angle { get; set; }

	/// <summary>
	/// Gets/Sets the angle by which the Margin display has to be rotated
	/// </summary>
	public virtual double TextTransform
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

	/// <summary>
	/// Decides whether to permanently display the handle or not.
	/// </summary>
	public bool ShouldBeVisible { get; set; }

	/// <summary>
	/// Decides whether stub has to be only displayed.
	/// </summary>
	public bool DisplayOnlyStub { get; set; }

	/// <summary>
	/// Gets the orientation of the handle.
	/// </summary>
	public HandleOrientation Orientation => orientation;

	static MarginHandle()
	{
		HandleLengthProperty = DependencyProperty.Register("HandleLength", typeof(double), typeof(MarginHandle), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnHandleLengthChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MarginHandle), new FrameworkPropertyMetadata(typeof(MarginHandle)));
		HandleLengthOffset = 2.0;
	}

	/// <summary>
	/// Decides the visiblity of handle/stub when <see cref="P:ICSharpCode.WpfDesign.Designer.Controls.MarginHandle.HandleLength" /> changes
	/// </summary>
	/// <param name="d"></param>
	/// <param name="e"></param>
	public static void OnHandleLengthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MarginHandle marginHandle = (MarginHandle)d;
		marginHandle.DecideVisiblity((double)e.NewValue);
	}

	protected MarginHandle()
	{
	}

	public MarginHandle(DesignItem adornedControlItem, AdornerPanel adornerPanel, HandleOrientation orientation)
	{
		this.adornedControlItem = adornedControlItem;
		this.adornerPanel = adornerPanel;
		this.orientation = orientation;
		Angle = (double)orientation;
		grid = (Grid)(adornedControlItem.Parent?.Component);
		adornedControl = (FrameworkElement)adornedControlItem.Component;
		Stub = new MarginStub(this);
		ShouldBeVisible = true;
		BindAndPlaceHandle();
		adornedControlItem.PropertyChanged += OnPropertyChanged;
		OnPropertyChanged(this.adornedControlItem, new PropertyChangedEventArgs("HorizontalAlignment"));
		OnPropertyChanged(this.adornedControlItem, new PropertyChangedEventArgs("VerticalAlignment"));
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
		Binding binding = new Binding();
		binding.Source = adornedControl;
		switch (orientation)
		{
		case HandleOrientation.Left:
			binding.Path = new PropertyPath("Margin.Left");
			relativePlacement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Center);
			relativePlacement.XOffset = 0.0 - HandleLengthOffset;
			break;
		case HandleOrientation.Top:
			binding.Path = new PropertyPath("Margin.Top");
			relativePlacement = new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Top);
			relativePlacement.YOffset = 0.0 - HandleLengthOffset;
			break;
		case HandleOrientation.Right:
			binding.Path = new PropertyPath("Margin.Right");
			relativePlacement = new RelativePlacement(HorizontalAlignment.Right, VerticalAlignment.Center);
			relativePlacement.XOffset = HandleLengthOffset;
			break;
		case HandleOrientation.Bottom:
			binding.Path = new PropertyPath("Margin.Bottom");
			relativePlacement = new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Bottom);
			relativePlacement.YOffset = HandleLengthOffset;
			break;
		}
		binding.Mode = BindingMode.TwoWay;
		SetBinding(HandleLengthProperty, binding);
		AdornerPanel.SetPlacement(this, relativePlacement);
		AdornerPanel.SetPlacement(Stub, relativePlacement);
		DecideVisiblity(HandleLength);
	}

	/// <summary>
	/// Decides the visibllity of Handle or stub,whichever is set and hides the line-endarrow if the control is near the Grid or goes out of it.
	/// </summary>		
	public void DecideVisiblity(double handleLength)
	{
		if (ShouldBeVisible)
		{
			if (!DisplayOnlyStub)
			{
				Visibility = ((handleLength == 0.0) ? Visibility.Hidden : Visibility.Visible);
				if (lineArrow != null)
				{
					lineArrow.Visibility = ((handleLength < 25.0) ? Visibility.Hidden : Visibility.Visible);
				}
				Stub.Visibility = ((Visibility == Visibility.Visible) ? Visibility.Hidden : Visibility.Visible);
			}
			else
			{
				Visibility = Visibility.Hidden;
				Stub.Visibility = Visibility.Visible;
			}
		}
		else
		{
			Visibility = Visibility.Hidden;
			Stub.Visibility = Visibility.Hidden;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HorizontalAlignment" && (orientation == HandleOrientation.Left || orientation == HandleOrientation.Right))
		{
			HorizontalAlignment horizontalAlignment = (HorizontalAlignment)adornedControlItem.Properties[FrameworkElement.HorizontalAlignmentProperty].ValueOnInstance;
			switch (horizontalAlignment)
			{
			case HorizontalAlignment.Stretch:
				DisplayOnlyStub = false;
				break;
			case HorizontalAlignment.Center:
				DisplayOnlyStub = true;
				break;
			default:
				DisplayOnlyStub = horizontalAlignment.ToString() != orientation.ToString();
				break;
			}
		}
		if (e.PropertyName == "VerticalAlignment" && (orientation == HandleOrientation.Top || orientation == HandleOrientation.Bottom))
		{
			VerticalAlignment verticalAlignment = (VerticalAlignment)adornedControlItem.Properties[FrameworkElement.VerticalAlignmentProperty].ValueOnInstance;
			switch (verticalAlignment)
			{
			case VerticalAlignment.Stretch:
				DisplayOnlyStub = false;
				break;
			case VerticalAlignment.Center:
				DisplayOnlyStub = true;
				break;
			default:
				DisplayOnlyStub = verticalAlignment.ToString() != orientation.ToString();
				break;
			}
		}
		DecideVisiblity(HandleLength);
	}

	protected override void OnMouseEnter(MouseEventArgs e)
	{
		base.OnMouseEnter(e);
		Cursor = Cursors.Hand;
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		Cursor = Cursors.Arrow;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		lineArrow = new Grid();
		lineArrow = (Grid)Template.FindName("lineArrow", this);
	}
}
