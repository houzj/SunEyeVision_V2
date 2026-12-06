using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SunEyeVision.PropertyGrid.Controls;

public class ImagePropertyEditor : PropertyEditorBase
{
	internal static readonly DependencyProperty UriProperty = DependencyProperty.Register("Uri", typeof(Uri), typeof(ImagePropertyEditor), new PropertyMetadata(null, OnUriChangedCallback));

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(ImageSource), typeof(ImagePropertyEditor), new PropertyMetadata((object)null));

	internal Uri Uri
	{
		get
		{
			return (Uri)GetValue(UriProperty);
		}
		set
		{
			SetValue(UriProperty, value);
		}
	}

	public ImageSource Source
	{
		get
		{
			return (ImageSource)GetValue(SourceProperty);
		}
		set
		{
			SetValue(SourceProperty, value);
		}
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		ImageSelector imageSelector = new ImageSelector
		{
			IsEnabled = !propertyItem.IsReadOnly,
			Width = 50.0,
			Height = 50.0,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		BindingOperations.SetBinding(this, UriProperty, new Binding(ImageSelector.UriProperty.Name)
		{
			Source = imageSelector,
			Mode = BindingMode.OneWay
		});
		return imageSelector;
	}

	private static void OnUriChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ImagePropertyEditor)d).Source = ((e.NewValue is Uri bitmapUri) ? BitmapFrame.Create(bitmapUri) : null);
	}

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
		BindingOperations.SetBinding(this, GetDependencyProperty(), new Binding($"({propertyItem.PropertyName})")
		{
			Source = propertyItem.DataSourceObj,
			Mode = GetBindingMode(propertyItem),
			UpdateSourceTrigger = GetUpdateSourceTrigger(propertyItem),
			Converter = GetConverter(propertyItem)
		});
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return SourceProperty;
	}
}
