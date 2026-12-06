using System.Windows;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Controls;

public partial class ImageButton : FWButton, IComponentConnector
{
	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(string), typeof(ImageButton), new PropertyMetadata(""));

	public string Source
	{
		get
		{
			return (string)GetValue(SourceProperty);
		}
		set
		{
			SetValue(SourceProperty, value);
		}
	}

	public ImageButton()
	{
		InitializeComponent();
	}
}
