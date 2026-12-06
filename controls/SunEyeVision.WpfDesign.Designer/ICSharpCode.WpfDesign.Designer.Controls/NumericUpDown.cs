using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class NumericUpDown : Control
{
	private TextBox textBox;

	private DragRepeatButton upButton;

	private DragRepeatButton downButton;

	public static readonly DependencyProperty DecimalPlacesProperty;

	public static readonly DependencyProperty MinimumProperty;

	public static readonly DependencyProperty MaximumProperty;

	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty SmallChangeProperty;

	public static readonly DependencyProperty LargeChangeProperty;

	public int DecimalPlaces
	{
		get
		{
			return (int)GetValue(DecimalPlacesProperty);
		}
		set
		{
			SetValue(DecimalPlacesProperty, value);
		}
	}

	public double Minimum
	{
		get
		{
			return (double)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	public double Maximum
	{
		get
		{
			return (double)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
		}
	}

	public double? Value
	{
		get
		{
			return (double?)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public double SmallChange
	{
		get
		{
			return (double)GetValue(SmallChangeProperty);
		}
		set
		{
			SetValue(SmallChangeProperty, value);
		}
	}

	public double LargeChange
	{
		get
		{
			return (double)GetValue(LargeChangeProperty);
		}
		set
		{
			SetValue(LargeChangeProperty, value);
		}
	}

	private bool IsDragging
	{
		get
		{
			return upButton.IsDragging;
		}
		set
		{
			upButton.IsDragging = value;
			downButton.IsDragging = value;
		}
	}

	static NumericUpDown()
	{
		DecimalPlacesProperty = DependencyProperty.Register("DecimalPlaces", typeof(int), typeof(NumericUpDown));
		MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(NumericUpDown));
		MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(100.0));
		ValueProperty = DependencyProperty.Register("Value", typeof(double?), typeof(NumericUpDown), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
		SmallChangeProperty = DependencyProperty.Register("SmallChange", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble1));
		LargeChangeProperty = DependencyProperty.Register("LargeChange", typeof(double), typeof(NumericUpDown), new FrameworkPropertyMetadata(10.0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(typeof(NumericUpDown)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		upButton = (DragRepeatButton)Template.FindName("PART_UpButton", this);
		downButton = (DragRepeatButton)Template.FindName("PART_DownButton", this);
		textBox = (TextBox)Template.FindName("PART_TextBox", this);
		upButton.Click += upButton_Click;
		downButton.Click += downButton_Click;
		textBox.LostFocus += (object sender, RoutedEventArgs e) =>
		{
			OnLostFocus(e);
		};
		DragListener dragListener = new DragListener(upButton);
		DragListener dragListener2 = new DragListener(downButton);
		dragListener.Started += drag_Started;
		dragListener.Changed += drag_Changed;
		dragListener.Completed += drag_Completed;
		dragListener2.Started += drag_Started;
		dragListener2.Changed += drag_Changed;
		dragListener2.Completed += drag_Completed;
		Print();
	}

	private void drag_Started(DragListener drag)
	{
		OnDragStarted();
	}

	private void drag_Changed(DragListener drag)
	{
		IsDragging = true;
		MoveValue((0.0 - drag.DeltaDelta.Y) * SmallChange);
	}

	private void drag_Completed(DragListener drag)
	{
		IsDragging = false;
		OnDragCompleted();
	}

	private void downButton_Click(object sender, RoutedEventArgs e)
	{
		if (!IsDragging)
		{
			SmallDown();
		}
	}

	private void upButton_Click(object sender, RoutedEventArgs e)
	{
		if (!IsDragging)
		{
			SmallUp();
		}
	}

	protected virtual void OnDragStarted()
	{
	}

	protected virtual void OnDragCompleted()
	{
	}

	public void SmallUp()
	{
		MoveValue(SmallChange);
	}

	public void SmallDown()
	{
		MoveValue(0.0 - SmallChange);
	}

	public void LargeUp()
	{
		MoveValue(LargeChange);
	}

	public void LargeDown()
	{
		MoveValue(0.0 - LargeChange);
	}

	private void MoveValue(double delta)
	{
		if (Value.HasValue)
		{
			double result;
			if (double.IsNaN(Value.Value) || double.IsInfinity(Value.Value))
			{
				SetValue(delta);
			}
			else if (double.TryParse(textBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				SetValue(result + delta);
			}
			else
			{
				SetValue(Value.Value + delta);
			}
		}
	}

	private void Print()
	{
		if (textBox != null)
		{
			textBox.Text = ((!Value.HasValue) ? null : Value.Value.ToString("F" + DecimalPlaces, CultureInfo.InvariantCulture));
			textBox.CaretIndex = int.MaxValue;
		}
	}

	private void SetValue(double? newValue)
	{
		newValue = CoerceValue(newValue);
		if (Value != newValue && (!Value.HasValue || !double.IsNaN(Value.Value) || !newValue.HasValue || !double.IsNaN(newValue.Value)))
		{
			Value = newValue;
		}
	}

	private double? CoerceValue(double? newValue)
	{
		if (!newValue.HasValue)
		{
			return null;
		}
		return Math.Max(Minimum, Math.Min(newValue.Value, Maximum));
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		switch (e.Key)
		{
		case Key.Return:
			SetInputValue();
			textBox.SelectAll();
			e.Handled = true;
			break;
		case Key.Up:
			SmallUp();
			e.Handled = true;
			break;
		case Key.Down:
			SmallDown();
			e.Handled = true;
			break;
		case Key.Prior:
			LargeUp();
			e.Handled = true;
			break;
		case Key.Next:
			LargeDown();
			e.Handled = true;
			break;
		}
	}

	private void SetInputValue()
	{
		if (double.TryParse(textBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			SetValue(result);
		}
		else
		{
			Print();
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		SetInputValue();
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == ValueProperty)
		{
			Value = CoerceValue((double?)e.NewValue);
			Print();
		}
		else if (e.Property == SmallChangeProperty && ReadLocalValue(LargeChangeProperty) == DependencyProperty.UnsetValue)
		{
			LargeChange = SmallChange * 10.0;
		}
	}
}
