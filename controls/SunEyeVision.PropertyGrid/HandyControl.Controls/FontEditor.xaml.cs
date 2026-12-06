using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class FontEditor : UserControl, IComponentConnector
{
	public static readonly DependencyProperty FontProperty = DependencyProperty.Register("Font", typeof(Font), typeof(FontEditor), new PropertyMetadata((object)null));

	public Font Font
	{
		get
		{
			return (Font)GetValue(FontProperty);
		}
		set
		{
			SetValue(FontProperty, value);
		}
	}

	public FontEditor()
	{
		InitializeComponent();
	}
}
