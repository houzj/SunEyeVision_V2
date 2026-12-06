using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.Tools.Converter;

namespace SunEyeVision.PropertyGrid.Controls;

public class BorderElement
{
	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(BorderElement), new FrameworkPropertyMetadata(default(CornerRadius), FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty CircularProperty = DependencyProperty.RegisterAttached("Circular", typeof(bool), typeof(BorderElement), new PropertyMetadata(ValueBoxes.FalseBox, OnCircularChanged));

	public static void SetCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(CornerRadiusProperty, value);
	}

	public static CornerRadius GetCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(CornerRadiusProperty);
	}

	private static void OnCircularChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Border border)
		{
			if ((bool)e.NewValue)
			{
				MultiBinding multiBinding = new MultiBinding
				{
					Converter = new BorderCircularConverter()
				};
				multiBinding.Bindings.Add(new Binding(FrameworkElement.ActualWidthProperty.Name)
				{
					Source = border
				});
				multiBinding.Bindings.Add(new Binding(FrameworkElement.ActualHeightProperty.Name)
				{
					Source = border
				});
				border.SetBinding(Border.CornerRadiusProperty, multiBinding);
			}
			else
			{
				BindingOperations.ClearBinding(border, FrameworkElement.ActualWidthProperty);
				BindingOperations.ClearBinding(border, FrameworkElement.ActualHeightProperty);
				BindingOperations.ClearBinding(border, Border.CornerRadiusProperty);
			}
		}
	}

	public static void SetCircular(DependencyObject element, bool value)
	{
		element.SetValue(CircularProperty, ValueBoxes.BooleanBox(value));
	}

	public static bool GetCircular(DependencyObject element)
	{
		return (bool)element.GetValue(CircularProperty);
	}
}
