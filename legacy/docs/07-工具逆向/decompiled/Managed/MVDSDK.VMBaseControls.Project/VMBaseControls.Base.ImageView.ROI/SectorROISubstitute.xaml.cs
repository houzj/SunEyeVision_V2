using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class SectorROISubstitute : ROISubstitute, IComponentConnector
{
	public static readonly DependencyProperty CenterPointProperty = DependencyProperty.Register("CenterPoint", typeof(Point), typeof(SectorROISubstitute), new PropertyMetadata(default(Point)));

	public static readonly DependencyProperty RadiusProperty = DependencyProperty.Register("Radius", typeof(double), typeof(SectorROISubstitute), new PropertyMetadata(OnRadiusChanged));

	public Point CenterPoint
	{
		get
		{
			return (Point)GetValue(CenterPointProperty);
		}
		set
		{
			SetValue(CenterPointProperty, value);
		}
	}

	public double Radius
	{
		get
		{
			return (double)GetValue(RadiusProperty);
		}
		set
		{
			SetValue(RadiusProperty, value);
		}
	}

	public Point RightPoint => new Point(CenterPoint.X + Radius, CenterPoint.Y);

	public Point BottomPoint => new Point(CenterPoint.X, CenterPoint.Y + Radius);

	public Size ArcSize => new Size(Radius, Radius);

	private static void OnRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SectorROISubstitute obj = d as SectorROISubstitute;
		obj.OnPropertyChanged("RightPoint");
		obj.OnPropertyChanged("BottomPoint");
		obj.OnPropertyChanged("ArcSize");
	}

	public SectorROISubstitute()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
