using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace VMBaseControls.Base.ImageView.ROI;

public class RotateArea : UserControl
{
	private static Bitmap image;

	public static readonly DependencyProperty RectAngleProperty = DependencyProperty.Register("RectAngle", typeof(double), typeof(RotateArea), new PropertyMetadata(0.0, OnRectAngleChanged));

	public double RectAngle
	{
		get
		{
			return (double)GetValue(RectAngleProperty);
		}
		set
		{
			SetValue(RectAngleProperty, value);
		}
	}

	public RotateArea()
	{
		Loaded += RotateArea_Loaded;
	}

	private void RotateArea_Loaded(object sender, RoutedEventArgs e)
	{
		SetCursor();
	}

	public static Bitmap GetBiArrowImage()
	{
		if (image == null)
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("VMBaseControls.Resources.旋转光标.png");
			image = (Bitmap)System.Drawing.Image.FromStream(manifestResourceStream);
			manifestResourceStream.Dispose();
		}
		return image;
	}

	private static void OnRectAngleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as RotateArea).SetCursor();
	}

	protected virtual void SetCursor()
	{
	}
}
