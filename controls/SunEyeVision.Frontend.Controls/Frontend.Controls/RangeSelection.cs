using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SunEyeVision.Frontend.Controls;

public class RangeSelection : Control
{
	private double _leftX = 0.0;

	private double _rightX = 0.0;

	private Thumb _leftThumb;

	private Thumb _rightThumb;

	private Thumb _currentThumb;

	private Thumb _leftThumbPART;

	private Thumb _rightThumbPART;

	private Canvas _cavasThumb;

	private Path _rangePath;

	private TextBox _textBoxMax;

	private TextBox _textBoxMin;

	public static readonly DependencyProperty TextBoxWidthProperty;

	public static readonly DependencyProperty MinValueProperty;

	public static readonly DependencyProperty MaxValueProperty;

	public static readonly DependencyProperty MinimumProperty;

	public static readonly DependencyProperty MaximumProperty;

	public double TextBoxWidth
	{
		get
		{
			return (double)GetValue(TextBoxWidthProperty);
		}
		set
		{
			SetValue(TextBoxWidthProperty, value);
		}
	}

	public double MinValue
	{
		get
		{
			return (double)GetValue(MinValueProperty);
		}
		set
		{
			SetValue(MinValueProperty, value);
		}
	}

	public double MaxValue
	{
		get
		{
			return (double)GetValue(MaxValueProperty);
		}
		set
		{
			SetValue(MaxValueProperty, value);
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

	static RangeSelection()
	{
		TextBoxWidthProperty = DependencyProperty.Register("TextBoxWidth", typeof(double), typeof(RangeSelection), new PropertyMetadata(42.0));
		MinValueProperty = DependencyProperty.Register("MinValue", typeof(double), typeof(RangeSelection), new PropertyMetadata(double.MinValue, ValueChangedCallback, CoerceMinValue));
		MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(double), typeof(RangeSelection), new PropertyMetadata(double.MaxValue, ValueChangedCallback, CoerceMaxValue));
		MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(RangeSelection), new PropertyMetadata(double.MinValue, ValueChangedCallback, CoerceMinimum));
		MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(RangeSelection), new PropertyMetadata(double.MaxValue, ValueChangedCallback, CoerceMaximum));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RangeSelection), new FrameworkPropertyMetadata(typeof(RangeSelection)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_leftThumbPART = Template.FindName("PART_LeftThumb", this) as Thumb;
		if (_leftThumbPART == null)
		{
			throw new Exception("PART_LeftThumb template is missing!");
		}
		_leftThumb = _leftThumbPART;
		_leftThumbPART.DragDelta += Thumb_DragDelta;
		_leftThumbPART.DragStarted += Thumb_DragStarted;
		_leftThumbPART.DragCompleted += Thumb_DragCompleted;
		_rightThumbPART = Template.FindName("PART_RightThumb", this) as Thumb;
		if (_rightThumbPART == null)
		{
			throw new Exception("PART_RightThumb template is missing!");
		}
		_rightThumb = _rightThumbPART;
		_rightThumbPART.DragDelta += Thumb_DragDelta;
		_rightThumbPART.DragStarted += Thumb_DragStarted;
		_rightThumbPART.DragCompleted += Thumb_DragCompleted;
		_cavasThumb = Template.FindName("PART_CanvasThumb", this) as Canvas;
		if (_cavasThumb == null)
		{
			throw new Exception("PART_CanvasThumb template is missing!");
		}
		_rangePath = Template.FindName("PART_RangePath", this) as Path;
		if (_rangePath == null)
		{
			throw new Exception("PART_RangePath template is missing!");
		}
		_textBoxMax = Template.FindName("PART_TextBoxMax", this) as TextBox;
		if (_textBoxMax == null)
		{
			throw new Exception("PART_TextBoxMax template is missing!");
		}
		_textBoxMax.LostFocus += TextBoxMax_LostFocus;
		_textBoxMin = Template.FindName("PART_TextBoxMin", this) as TextBox;
		if (_textBoxMin == null)
		{
			throw new Exception("PART_TextBoxMin template is missing!");
		}
		_textBoxMin.LostFocus += TextBoxMin_LostFocus;
		if (Template.FindName("PART_GridBar", this) is Grid grid)
		{
			grid.MouseLeftButtonUp += Bar_MouseLeftButtonUp;
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		ValueChangedCallBack();
		Canvas.SetLeft(_leftThumb, _leftX);
		Canvas.SetLeft(_rightThumb, _rightX);
	}

	private static void ValueChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
	{
		RangeSelection rangeSelection = (RangeSelection)dependencyObject;
		rangeSelection.ValueChangedCallBack();
	}

	private static void ResetThumbStation(Thumb leftThumb, double leftX, Thumb rightThumb, double rightX)
	{
		if (leftThumb != null)
		{
			Canvas.SetLeft(leftThumb, leftX);
		}
		if (rightThumb != null)
		{
			Canvas.SetLeft(rightThumb, rightX);
		}
	}

	private static object CoerceMinValue(DependencyObject d, object value)
	{
		RangeSelection rangeSelection = d as RangeSelection;
		double num = (double)value;
		if (num > rangeSelection.MaxValue)
		{
			num = rangeSelection.MaxValue;
		}
		if (num < rangeSelection.Minimum)
		{
			num = rangeSelection.Minimum;
		}
		return num;
	}

	private static object CoerceMaxValue(DependencyObject d, object value)
	{
		RangeSelection rangeSelection = d as RangeSelection;
		double num = (double)value;
		if (num < rangeSelection.MinValue)
		{
			num = rangeSelection.MinValue;
		}
		if (num > rangeSelection.Maximum)
		{
			num = rangeSelection.Maximum;
		}
		return num;
	}

	private static object CoerceMinimum(DependencyObject d, object value)
	{
		RangeSelection rangeSelection = d as RangeSelection;
		double num = (double)value;
		if (num > rangeSelection.Maximum)
		{
			num = rangeSelection.Maximum;
		}
		if (rangeSelection.MinValue < num)
		{
			rangeSelection.MinValue = num;
		}
		return num;
	}

	private static object CoerceMaximum(DependencyObject d, object value)
	{
		RangeSelection rangeSelection = d as RangeSelection;
		double num = (double)value;
		if (num < rangeSelection.Minimum)
		{
			num = rangeSelection.Minimum;
		}
		if (rangeSelection.MaxValue > num)
		{
			rangeSelection.MaxValue = num;
		}
		return num;
	}

	private void Thumb_DragDelta(object sender, DragDeltaEventArgs e)
	{
		Thumb thumb = e.Source as Thumb;
		double num = Canvas.GetLeft(thumb) + e.HorizontalChange;
		if (!(num < -5.0) && !(num > _cavasThumb.ActualWidth - 5.0))
		{
			double valueX = Canvas.GetLeft(thumb) + e.HorizontalChange;
			UpdateThumbStation(thumb, valueX);
		}
	}

	private void Thumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		_leftThumb = null;
		_rightThumb = null;
	}

	private void Thumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		if (Canvas.GetLeft(_leftThumbPART) <= Canvas.GetLeft(_rightThumbPART))
		{
			_leftThumb = _leftThumbPART;
			_rightThumb = _rightThumbPART;
		}
		else
		{
			_leftThumb = _rightThumbPART;
			_rightThumb = _leftThumbPART;
		}
		_currentThumb = sender as Thumb;
	}

	private void Bar_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Point position = e.GetPosition(_cavasThumb);
		if (_currentThumb != null)
		{
			UpdateThumbStation(_currentThumb, position.X);
		}
		else if (Math.Abs(position.X - Canvas.GetLeft(_leftThumb)) > Math.Abs(position.X - Canvas.GetLeft(_rightThumb)))
		{
			UpdateThumbStation(_rightThumb, position.X);
		}
		else
		{
			UpdateThumbStation(_leftThumb, position.X);
		}
	}

	private void TextBoxMin_LostFocus(object sender, RoutedEventArgs e)
	{
		if (TimeSpan.TryParse(_textBoxMin.Text, out var result))
		{
			MinValue = result.TotalSeconds;
		}
		else
		{
			MinValue = Minimum;
		}
	}

	private void TextBoxMax_LostFocus(object sender, RoutedEventArgs e)
	{
		if (TimeSpan.TryParse(_textBoxMax.Text, out var result))
		{
			MaxValue = result.TotalSeconds;
		}
		else
		{
			MaxValue = Maximum;
		}
	}

	private void ChangeValueRange(double leftX, double rightX)
	{
		if (leftX > rightX)
		{
			ChangeValueRange(rightX, leftX);
			return;
		}
		double num = ConvertStationToValue(leftX);
		if (num != MinValue)
		{
			MinValue = num;
		}
		double num2 = ConvertStationToValue(rightX);
		if (num2 != MaxValue)
		{
			MaxValue = num2;
		}
	}

	private double ConvertStationToValue(double valueX)
	{
		double actualWidth = _cavasThumb.ActualWidth;
		if (actualWidth <= 0.0)
		{
			return 0.0;
		}
		double value = Minimum + (Maximum - Minimum) * (valueX + 5.0) / actualWidth;
		return Math.Round(value, 0);
	}

	private void UpdateThumbStation(Thumb thumb, double valueX)
	{
		if (thumb != null)
		{
			Canvas.SetLeft(thumb, valueX);
			if (thumb.Name == "PART_LeftThumb")
			{
				_leftX = valueX;
				ChangeValueRange(_leftX, _rightX);
			}
			else if (thumb.Name == "PART_RightThumb")
			{
				_rightX = valueX;
				ChangeValueRange(_leftX, _rightX);
			}
		}
	}

	private void ValueChangedCallBack()
	{
		if (_cavasThumb == null)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = Maximum - Minimum;
		if (num3 <= 0.0)
		{
			num = _cavasThumb.ActualWidth / 2.0;
			ResetThumbStation(_leftThumb, num, _rightThumb, num);
		}
		else
		{
			num = _cavasThumb.ActualWidth * (MaxValue - MinValue) / num3;
			num2 = _cavasThumb.ActualWidth * (MinValue - Minimum) / num3 - 5.0;
			if (_leftThumb != null)
			{
				_leftX = num2;
				_rightX = num2 + num;
			}
			ResetThumbStation(_leftThumb, num2, _rightThumb, num2 + num);
		}
		_rangePath.Data = ((num != 0.0) ? new RectangleGeometry(new Rect(num2 + 5.0, 0.0, num, 6.0)) : null);
	}
}
