using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.SourceCommon.PcUI.Common;

public partial class ImageRadioButton : RadioButton, IComponentConnector
{
	public static readonly DependencyProperty NormalImageProperty = DependencyProperty.Register("NormalImage", typeof(object), typeof(ImageRadioButton), new PropertyMetadata(null));

	public static readonly DependencyProperty CheckedImageProperty = DependencyProperty.Register("CheckedImage", typeof(object), typeof(ImageRadioButton), new PropertyMetadata(null));

	public object NormalImage
	{
		get
		{
			return GetValue(NormalImageProperty);
		}
		set
		{
			SetValue(NormalImageProperty, value);
		}
	}

	public object CheckedImage
	{
		get
		{
			return GetValue(CheckedImageProperty);
		}
		set
		{
			SetValue(CheckedImageProperty, value);
		}
	}

	public ImageRadioButton()
	{
		InitializeComponent();
	}
}
