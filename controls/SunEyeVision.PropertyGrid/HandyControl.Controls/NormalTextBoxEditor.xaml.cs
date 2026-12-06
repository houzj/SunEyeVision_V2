using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class NormalTextBoxEditor : UserControl, IComponentConnector
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(NormalTextBoxEditor), new PropertyMetadata(""));

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public NormalTextBoxEditor()
	{
		InitializeComponent();
	}
}
