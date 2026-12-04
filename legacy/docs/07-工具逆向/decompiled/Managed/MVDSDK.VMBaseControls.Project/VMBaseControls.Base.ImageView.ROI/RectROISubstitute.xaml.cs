using System.Windows;
using System.Windows.Markup;

namespace VMBaseControls.Base.ImageView.ROI;

public partial class RectROISubstitute : ROISubstitute, IComponentConnector
{
	public static readonly DependencyProperty SubstituteRectProperty = DependencyProperty.Register("SubstituteRect", typeof(Rect), typeof(RectROISubstitute), new PropertyMetadata(default(Rect)));

	public Rect SubstituteRect
	{
		get
		{
			return (Rect)GetValue(SubstituteRectProperty);
		}
		set
		{
			SetValue(SubstituteRectProperty, value);
		}
	}

	public RectROISubstitute()
	{
		InitializeComponent();
	}
}
