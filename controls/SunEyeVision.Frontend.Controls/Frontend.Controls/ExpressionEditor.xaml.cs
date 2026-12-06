using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Controls;

public partial class ExpressionEditor : TextBox, IComponentConnector
{
	public static readonly DependencyProperty ExpressionAProperty = DependencyProperty.Register("ExpressionA", typeof(string), typeof(ExpressionEditor), new PropertyMetadata((object)null));

	public string ExpressionA
	{
		get
		{
			return (string)GetValue(ExpressionAProperty);
		}
		set
		{
			SetValue(ExpressionAProperty, value);
		}
	}

	public ExpressionEditor()
	{
		InitializeComponent();
	}
}
