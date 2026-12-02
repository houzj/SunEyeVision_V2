using System.Windows;
using SunEyeVision.Controls.RenderInterface;

namespace SunEyeVision.BaseControls.Base.ImageView.Shape;

[ShapeDisplayForInterfaceType(typeof(ICross))]
public class CrossShape : ShapeContainer
{
	static CrossShape()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(CrossShape), new FrameworkPropertyMetadata(typeof(CrossShape)));
	}
}
