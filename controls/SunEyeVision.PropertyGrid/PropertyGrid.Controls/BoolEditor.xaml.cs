using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SunEyeVision.PropertyGrid.Controls;

public partial class BoolEditor : UserControl, IComponentConnector
{
	public static readonly DependencyProperty BoolProperty = DependencyProperty.Register("IsCheck", typeof(bool), typeof(BoolEditor), new PropertyMetadata(false, CheckDataChanged));

	public bool IsCheck
	{
		get
		{
			return (bool)GetValue(BoolProperty);
		}
		set
		{
			SetValue(BoolProperty, value);
		}
	}

	public BoolEditor()
	{
		InitializeComponent();
	}

	private static void CheckDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}
}
