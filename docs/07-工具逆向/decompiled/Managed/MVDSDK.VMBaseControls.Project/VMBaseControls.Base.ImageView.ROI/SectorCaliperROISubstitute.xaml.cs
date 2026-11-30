using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class SectorCaliperROISubstitute : ROISubstitute, IComponentConnector
{
	public static readonly DependencyProperty StartProperty = DependencyProperty.Register("Start", typeof(Point), typeof(SectorCaliperROISubstitute), new PropertyMetadata(default(Point)));

	public static readonly DependencyProperty EndProperty = DependencyProperty.Register("End", typeof(Point), typeof(SectorCaliperROISubstitute), new PropertyMetadata(default(Point)));

	public static readonly DependencyProperty RadiusProperty = DependencyProperty.Register("Radius", typeof(double), typeof(SectorCaliperROISubstitute), new PropertyMetadata(OnRadiusChanged));

	public Point Start
	{
		get
		{
			return (Point)GetValue(StartProperty);
		}
		set
		{
			SetValue(StartProperty, value);
		}
	}

	public Point End
	{
		get
		{
			return (Point)GetValue(EndProperty);
		}
		set
		{
			SetValue(EndProperty, value);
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

	public Size ArcSize => new Size(Radius, Radius);

	private static void OnRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as SectorCaliperROISubstitute).OnPropertyChanged("ArcSize");
	}

	public SectorCaliperROISubstitute()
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
