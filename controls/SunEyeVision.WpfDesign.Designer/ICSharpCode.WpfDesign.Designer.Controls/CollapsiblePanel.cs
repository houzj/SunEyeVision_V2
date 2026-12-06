using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Allows animated collapsing of the content of this panel.
/// </summary>
public class CollapsiblePanel : ContentControl
{
	public static readonly DependencyProperty IsCollapsedProperty;

	public static readonly DependencyProperty CollapseOrientationProperty;

	public static readonly DependencyProperty DurationProperty;

	protected internal static readonly DependencyProperty AnimationProgressProperty;

	protected internal static readonly DependencyProperty AnimationProgressXProperty;

	protected internal static readonly DependencyProperty AnimationProgressYProperty;

	public bool IsCollapsed
	{
		get
		{
			return (bool)GetValue(IsCollapsedProperty);
		}
		set
		{
			SetValue(IsCollapsedProperty, value);
		}
	}

	public Orientation CollapseOrientation
	{
		get
		{
			return (Orientation)GetValue(CollapseOrientationProperty);
		}
		set
		{
			SetValue(CollapseOrientationProperty, value);
		}
	}

	/// <summary>
	/// The duration in milliseconds of the animation.
	/// </summary>
	public TimeSpan Duration
	{
		get
		{
			return (TimeSpan)GetValue(DurationProperty);
		}
		set
		{
			SetValue(DurationProperty, value);
		}
	}

	/// <summary>
	/// Value between 0 and 1 specifying how far the animation currently is.
	/// </summary>
	protected internal double AnimationProgress
	{
		get
		{
			return (double)GetValue(AnimationProgressProperty);
		}
		set
		{
			SetValue(AnimationProgressProperty, value);
		}
	}

	/// <summary>
	/// Value between 0 and 1 specifying how far the animation currently is.
	/// </summary>
	protected internal double AnimationProgressX
	{
		get
		{
			return (double)GetValue(AnimationProgressXProperty);
		}
		set
		{
			SetValue(AnimationProgressXProperty, value);
		}
	}

	/// <summary>
	/// Value between 0 and 1 specifying how far the animation currently is.
	/// </summary>
	protected internal double AnimationProgressY
	{
		get
		{
			return (double)GetValue(AnimationProgressYProperty);
		}
		set
		{
			SetValue(AnimationProgressYProperty, value);
		}
	}

	static CollapsiblePanel()
	{
		IsCollapsedProperty = DependencyProperty.Register("IsCollapsed", typeof(bool), typeof(CollapsiblePanel), new UIPropertyMetadata(false, OnIsCollapsedChanged));
		CollapseOrientationProperty = DependencyProperty.Register("CollapseOrientation", typeof(Orientation), typeof(CollapsiblePanel), new FrameworkPropertyMetadata(Orientation.Vertical));
		DurationProperty = DependencyProperty.Register("Duration", typeof(TimeSpan), typeof(CollapsiblePanel), new UIPropertyMetadata(TimeSpan.FromMilliseconds(250.0)));
		AnimationProgressProperty = DependencyProperty.Register("AnimationProgress", typeof(double), typeof(CollapsiblePanel), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble1));
		AnimationProgressXProperty = DependencyProperty.Register("AnimationProgressX", typeof(double), typeof(CollapsiblePanel), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble1));
		AnimationProgressYProperty = DependencyProperty.Register("AnimationProgressY", typeof(double), typeof(CollapsiblePanel), new FrameworkPropertyMetadata(SharedInstances.BoxedDouble1));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CollapsiblePanel), new FrameworkPropertyMetadata(typeof(CollapsiblePanel)));
		UIElement.FocusableProperty.OverrideMetadata(typeof(CollapsiblePanel), new FrameworkPropertyMetadata(SharedInstances.BoxedFalse));
	}

	private static void OnIsCollapsedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((CollapsiblePanel)d).SetupAnimation((bool)e.NewValue);
	}

	private void SetupAnimation(bool isCollapsed)
	{
		if (IsLoaded)
		{
			double num = AnimationProgress;
			if (!isCollapsed)
			{
				num = 1.0 - num;
			}
			DoubleAnimation doubleAnimation = new DoubleAnimation();
			doubleAnimation.To = (isCollapsed ? 0.0 : 1.0);
			doubleAnimation.Duration = TimeSpan.FromSeconds(Duration.TotalSeconds * num);
			doubleAnimation.FillBehavior = FillBehavior.HoldEnd;
			BeginAnimation(AnimationProgressProperty, doubleAnimation);
			if (CollapseOrientation == Orientation.Horizontal)
			{
				BeginAnimation(AnimationProgressXProperty, doubleAnimation);
				AnimationProgressY = 1.0;
			}
			else
			{
				AnimationProgressX = 1.0;
				BeginAnimation(AnimationProgressYProperty, doubleAnimation);
			}
		}
		else
		{
			AnimationProgress = (isCollapsed ? 0.0 : 1.0);
			AnimationProgressX = ((CollapseOrientation == Orientation.Horizontal) ? AnimationProgress : 1.0);
			AnimationProgressY = ((CollapseOrientation == Orientation.Vertical) ? AnimationProgress : 1.0);
		}
	}
}
