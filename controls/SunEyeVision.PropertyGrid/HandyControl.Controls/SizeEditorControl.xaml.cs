using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class SizeEditorControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(SizeEditorControl), new PropertyMetadata(new Size(0.0, 0.0), MySizeDataChanged));

	public static readonly DependencyProperty SizeWidthProperty = DependencyProperty.Register("SizeWidth", typeof(double), typeof(SizeEditorControl), new PropertyMetadata(0.0, SizeWidthChanged));

	public static readonly DependencyProperty SizeHeightProperty = DependencyProperty.Register("SizeHeight", typeof(double), typeof(SizeEditorControl), new PropertyMetadata(0.0, SizeHeightChanged));

	public Size Size
	{
		get
		{
			return (Size)GetValue(SizeProperty);
		}
		set
		{
			SetValue(SizeProperty, value);
		}
	}

	public double SizeWidth
	{
		get
		{
			return (double)GetValue(SizeWidthProperty);
		}
		set
		{
			SetValue(SizeWidthProperty, value);
		}
	}

	public double SizeHeight
	{
		get
		{
			return (double)GetValue(SizeHeightProperty);
		}
		set
		{
			SetValue(SizeHeightProperty, value);
		}
	}

	public SizeEditorControl()
	{
		InitializeComponent();
	}

	private static void MySizeDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is SizeEditorControl sizeEditorControl)
		{
			sizeEditorControl.SizeWidth = sizeEditorControl.Size.Width;
			sizeEditorControl.SizeHeight = sizeEditorControl.Size.Height;
		}
	}

	private static void SizeWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is SizeEditorControl sizeEditorControl)
		{
			sizeEditorControl.Size = new Size(sizeEditorControl.SizeWidth, sizeEditorControl.Size.Height);
		}
	}

	private static void SizeHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is SizeEditorControl sizeEditorControl)
		{
			sizeEditorControl.Size = new Size(sizeEditorControl.Size.Width, sizeEditorControl.SizeHeight);
		}
	}
}
