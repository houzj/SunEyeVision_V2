using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.FrontendUI.Design.Controls;

public partial class ImageWordRadioButton : RadioButton, IComponentConnector
{
	public static readonly DependencyProperty NormalImage2Property = DependencyProperty.Register("NormalImage2", typeof(object), typeof(ImageWordRadioButton), new PropertyMetadata(null));

	public static readonly DependencyProperty CheckedImage2Property = DependencyProperty.Register("CheckedImage2", typeof(object), typeof(ImageWordRadioButton), new PropertyMetadata(null));

	public static readonly DependencyProperty Word2Property = DependencyProperty.Register("Word2", typeof(string), typeof(ImageWordRadioButton), new PropertyMetadata(null));

	public static readonly DependencyProperty CheckedBorderBackground2Property = DependencyProperty.Register("CheckedBorderBackground2", typeof(object), typeof(ImageWordRadioButton), new PropertyMetadata(null));

	public object NormalImage2
	{
		get
		{
			return GetValue(NormalImage2Property);
		}
		set
		{
			SetValue(NormalImage2Property, value);
		}
	}

	public object CheckedImage2
	{
		get
		{
			return GetValue(CheckedImage2Property);
		}
		set
		{
			SetValue(CheckedImage2Property, value);
		}
	}

	public string Word2
	{
		get
		{
			return (string)GetValue(Word2Property);
		}
		set
		{
			SetValue(Word2Property, value);
		}
	}

	public object CheckedBorderBackground2
	{
		get
		{
			return GetValue(CheckedBorderBackground2Property);
		}
		set
		{
			SetValue(CheckedBorderBackground2Property, value);
		}
	}

	public ImageWordRadioButton()
	{
		InitializeComponent();
	}
}
