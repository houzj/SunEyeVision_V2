using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SunEyeVision.Frontend.Controls;

public partial class ProgressMask : UserControl, IComponentConnector
{
	public static readonly DependencyProperty IsShowProgressBarProperty = DependencyProperty.Register("IsShowProgressBar", typeof(bool), typeof(ProgressMask), new PropertyMetadata(true));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(ProgressMask), new PropertyMetadata(0.0));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(ProgressMask), new PropertyMetadata(null));

	public bool IsShowProgressBar
	{
		get
		{
			return (bool)GetValue(IsShowProgressBarProperty);
		}
		set
		{
			SetValue(IsShowProgressBarProperty, value);
		}
	}

	public double Value
	{
		get
		{
			return (double)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public string Message
	{
		get
		{
			return (string)GetValue(MessageProperty);
		}
		set
		{
			SetValue(MessageProperty, value);
		}
	}

	public ProgressMask()
	{
		InitializeComponent();
		IsVisibleChanged += ProgressMask_IsVisibleChanged;
	}

	private void ProgressMask_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (Visibility == Visibility.Visible)
		{
			trans.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation
			{
				From = 0.0,
				To = 360.0,
				RepeatBehavior = RepeatBehavior.Forever,
				Duration = TimeSpan.FromSeconds(1.0)
			});
		}
		else
		{
			trans.BeginAnimation(RotateTransform.AngleProperty, null);
		}
	}
}
