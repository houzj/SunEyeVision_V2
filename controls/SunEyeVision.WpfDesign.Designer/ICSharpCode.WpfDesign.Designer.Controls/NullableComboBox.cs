using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A ComboBox wich is Nullable
/// </summary>
public class NullableComboBox : ComboBox
{
	public static readonly DependencyProperty IsNullableProperty;

	public bool IsNullable
	{
		get
		{
			return (bool)GetValue(IsNullableProperty);
		}
		set
		{
			SetValue(IsNullableProperty, value);
		}
	}

	static NullableComboBox()
	{
		IsNullableProperty = DependencyProperty.Register("IsNullable", typeof(bool), typeof(NullableComboBox), new PropertyMetadata(true));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NullableComboBox), new FrameworkPropertyMetadata(typeof(NullableComboBox)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Button button = GetTemplateChild("PART_ClearButton") as Button;
		button.Click += btn_Click;
	}

	private void btn_Click(object sender, RoutedEventArgs e)
	{
		Button reference = (Button)sender;
		DependencyObject parent = VisualTreeHelper.GetParent(reference);
		while (!(parent is ComboBox))
		{
			parent = VisualTreeHelper.GetParent(parent);
		}
		ComboBox comboBox = (ComboBox)parent;
		comboBox.SelectedIndex = -1;
	}
}
