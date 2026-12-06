using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace SunEyeVision.Frontend.Controls;

public class ButtonControl : FWButton
{
	public static readonly DependencyProperty DataNameProperty = DependencyProperty.Register("DataName", typeof(string), typeof(ButtonControl), new UIPropertyMetadata(null, OnDataNamePropertyChanged));

	public static readonly DependencyProperty VisibleNameProperty = DependencyProperty.Register("VisibleName", typeof(string), typeof(ButtonControl), new UIPropertyMetadata(null, OnVisibleNamePropertyChanged));

	public string DataName
	{
		get
		{
			return (string)GetValue(DataNameProperty);
		}
		set
		{
			SetValue(DataNameProperty, value);
		}
	}

	public string VisibleName
	{
		get
		{
			return (string)GetValue(VisibleNameProperty);
		}
		set
		{
			SetValue(VisibleNameProperty, value);
		}
	}

	private static void OnDataNamePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			ButtonControl buttonControl = d as ButtonControl;
			Binding binding = new Binding();
			binding.RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ParamsUserControl), 1);
			binding.Path = new PropertyPath("DataContext." + e.NewValue.ToString());
			buttonControl.SetBinding(ButtonBase.CommandProperty, binding);
		}
	}

	private static void OnVisibleNamePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ButtonControl buttonControl = d as ButtonControl;
		Binding binding = new Binding();
		if (Application.Current.TryFindResource("bool2VisibilityConverter") != null)
		{
			IValueConverter converter = (IValueConverter)Application.Current.FindResource("bool2VisibilityConverter");
			binding.Converter = converter;
		}
		binding.RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ParamsUserControl), 1);
		binding.Path = new PropertyPath("DataContext." + e.NewValue.ToString());
		buttonControl.SetBinding(UIElement.VisibilityProperty, binding);
	}
}
