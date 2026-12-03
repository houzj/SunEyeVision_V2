using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SunEyeVision.PcUi.ImageView;

public partial class SevCross : UserControl, IDisposable, IComponentConnector
{
	private SevImageView owner;

	private static double width = 2.0;

	private static double size = 30.0;

	public static readonly DependencyProperty ThickProperty = DependencyProperty.Register("Thick", typeof(Thickness), typeof(SevCross), new PropertyMetadata(new Thickness(width)));

	public static readonly DependencyProperty PointSizeProperty = DependencyProperty.Register("PointSize", typeof(double), typeof(SevCross), new PropertyMetadata(width));

	public static readonly DependencyProperty XProperty = DependencyProperty.Register("X", typeof(double), typeof(SevCross), new PropertyMetadata(double.MinValue, OnXChanged));

	public static readonly DependencyProperty YProperty = DependencyProperty.Register("Y", typeof(double), typeof(SevCross), new PropertyMetadata(double.MinValue, OnYChanged));

	private bool IsAdded = false;

	public Thickness Thick
	{
		get
		{
			return (Thickness)GetValue(ThickProperty);
		}
		set
		{
			SetValue(ThickProperty, value);
		}
	}

	public double PointSize
	{
		get
		{
			return (double)GetValue(PointSizeProperty);
		}
		set
		{
			SetValue(PointSizeProperty, value);
		}
	}

	public double X
	{
		get
		{
			return (double)GetValue(XProperty);
		}
		set
		{
			SetValue(XProperty, value);
		}
	}

	public double Y
	{
		get
		{
			return (double)GetValue(YProperty);
		}
		set
		{
			SetValue(YProperty, value);
		}
	}

	public void Dispose()
	{
		if (owner != null)
		{
			SevImageView sevImageView = owner;
			sevImageView.OnScaleChange = (SevImageView.ScaleChanged)Delegate.Remove(sevImageView.OnScaleChange, new SevImageView.ScaleChanged(owner_OnScaleChange));
		}
	}

	public SevCross()
	{
		InitializeComponent();
		Width = size;
		Height = size;
	}

	private static void OnXChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SevCross).ChangeX();
	}

	private void ChangeX()
	{
		double num = X * owner.Radio - Width / 2.0;
		if (!double.IsInfinity(num))
		{
			SetValue(Canvas.LeftProperty, num);
		}
	}

	private static void OnYChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SevCross).ChangeY();
	}

	private void ChangeY()
	{
		double num = Y * owner.Radio - Height / 2.0;
		if (!double.IsInfinity(num))
		{
			SetValue(Canvas.TopProperty, num);
		}
	}

	public void RegisterRoi(SevImageView imageView)
	{
		owner = imageView;
		if (owner != null)
		{
			owner.PrepareRawRoi(RoiUIType.SevTool);
			owner.MouseLeftButtonDown += owner_MouseLeftButtonDown;
			SevImageView sevImageView = owner;
			sevImageView.OnDrawRoi_MouseUpChange = (SevImageView.DrawRoi_MouseUpChange)Delegate.Combine(sevImageView.OnDrawRoi_MouseUpChange, new SevImageView.DrawRoi_MouseUpChange(owner_OnDrawRoi_MouseUpChange));
			SevImageView sevImageView2 = owner;
			sevImageView2.OnScaleChange = (SevImageView.ScaleChanged)Delegate.Combine(sevImageView2.OnScaleChange, new SevImageView.ScaleChanged(owner_OnScaleChange));
		}
		if (!IsAdded)
		{
			owner?.AddChild(this);
			IsAdded = true;
		}
	}

	private void owner_OnScaleChange(object sender, object Tag)
	{
		double num = 1.0;
		if (Tag is double)
		{
			num = (double)Tag;
		}
		double num2 = (sender as ScaleTransform).ScaleX * num;
		Thick = new Thickness(width / num2);
		PointSize = width / num2;
		Width = size / num2;
		Height = size / num2;
		ChangeX();
		ChangeY();
	}

	private void owner_OnDrawRoi_MouseUpChange(object sender, MouseEventArgs e)
	{
		owner.SourceImage.ReleaseMouseCapture();
	}

	private void owner_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (!IsAdded)
		{
			owner.AddChild(this);
			IsAdded = true;
		}
		if (owner.SourceImage.Source != null)
		{
			Point position = e.GetPosition(owner.SourceImage);
			if (position.X < 0.0)
			{
				position.X = 0.0;
			}
			if (position.Y < 0.0)
			{
				position.Y = 0.0;
			}
			if (position.X > owner.SourceImage.Width)
			{
				position.X = owner.SourceImage.Width;
			}
			if (position.Y > owner.SourceImage.ActualHeight)
			{
				position.Y = owner.SourceImage.ActualHeight;
			}
			X = position.X / owner.Radio;
			Y = position.Y / owner.Radio;
			SevCrossParameter sevCrossParameter = owner.DoGetExtendROIParam(RoiUIType.SevTool) as SevCrossParameter;
			if (sevCrossParameter == null)
			{
				sevCrossParameter = new SevCrossParameter();
			}
			sevCrossParameter.PointX = X;
			sevCrossParameter.PointY = Y;
			owner.ChangeRoiCount(sevCrossParameter);
		}
	}

	public void UnRegisterRoi()
	{
		if (owner != null)
		{
			owner.UnPrepareRawRoi();
			owner.MouseLeftButtonDown -= owner_MouseLeftButtonDown;
			SevImageView sevImageView = owner;
			sevImageView.OnDrawRoi_MouseUpChange = (SevImageView.DrawRoi_MouseUpChange)Delegate.Remove(sevImageView.OnDrawRoi_MouseUpChange, new SevImageView.DrawRoi_MouseUpChange(owner_OnDrawRoi_MouseUpChange));
		}
	}
}
