using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace SunEyeVision.Frontend.Data;

public class ResourceBinding : MarkupExtension
{
	private class HelperConverter : IMultiValueConverter
	{
		public static readonly HelperConverter Current = new HelperConverter();

		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			return Tuple.Create(values[0], (DependencyProperty)parameter);
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}

	public static readonly DependencyProperty ResourceBindingKeyHelperProperty = DependencyProperty.RegisterAttached("ResourceBindingKeyHelper", typeof(object), typeof(ResourceBinding), new PropertyMetadata(null, ResourceKeyChanged));

	public object Source { get; set; }

	public PropertyPath Path { get; set; }

	[DefaultValue(null)]
	public string XPath { get; set; }

	[DefaultValue(BindingMode.Default)]
	public BindingMode Mode { get; set; }

	[DefaultValue(UpdateSourceTrigger.Default)]
	public UpdateSourceTrigger UpdateSourceTrigger { get; set; }

	[DefaultValue(null)]
	public IValueConverter Converter { get; set; }

	[DefaultValue(null)]
	public object ConverterParameter { get; set; }

	[DefaultValue(null)]
	[TypeConverter(typeof(CultureInfoIetfLanguageTagConverter))]
	public CultureInfo ConverterCulture { get; set; }

	[DefaultValue(null)]
	public RelativeSource RelativeSource { get; set; }

	[DefaultValue(null)]
	public string ElementName { get; set; }

	public object FallbackValue { get; set; }

	public static object GetResourceBindingKeyHelper(DependencyObject obj)
	{
		return obj.GetValue(ResourceBindingKeyHelperProperty);
	}

	public static void SetResourceBindingKeyHelper(DependencyObject obj, object value)
	{
		obj.SetValue(ResourceBindingKeyHelperProperty, value);
	}

	private static void ResourceKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement target = d as FrameworkElement;
		Tuple<object, DependencyProperty> newVal = e.NewValue as Tuple<object, DependencyProperty>;
		if (target == null || newVal == null)
		{
			return;
		}
		DependencyProperty dp = newVal.Item2;
		if (newVal.Item1 == null)
		{
			target.SetValue(dp, dp.GetMetadata(target).DefaultValue);
			return;
		}
		target.Dispatcher.Invoke(() =>
		{
			object obj = target.TryFindResource(newVal.Item1);
			if (obj != null)
			{
				target.SetValue(dp, obj);
			}
			else
			{
				target.SetValue(dp, newVal.Item1);
			}
		});
	}

	public ResourceBinding()
	{
	}

	public ResourceBinding(string path)
	{
		Path = new PropertyPath(path);
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		IProvideValueTarget provideValueTarget = (IProvideValueTarget)serviceProvider.GetService(typeof(IProvideValueTarget));
		if (provideValueTarget == null)
		{
			return null;
		}
		if (provideValueTarget.TargetObject != null && provideValueTarget.TargetObject.GetType().FullName == "System.Windows.SharedDp")
		{
			return this;
		}
		FrameworkElement frameworkElement = provideValueTarget.TargetObject as FrameworkElement;
		DependencyProperty dependencyProperty = provideValueTarget.TargetProperty as DependencyProperty;
		if (frameworkElement == null || dependencyProperty == null)
		{
			return null;
		}
		Binding binding = new Binding();
		binding.Path = Path;
		binding.XPath = XPath;
		binding.Mode = Mode;
		binding.UpdateSourceTrigger = UpdateSourceTrigger;
		binding.Converter = Converter;
		binding.ConverterParameter = ConverterParameter;
		binding.ConverterCulture = ConverterCulture;
		if (RelativeSource != null)
		{
			binding.RelativeSource = RelativeSource;
		}
		if (ElementName != null)
		{
			binding.ElementName = ElementName;
		}
		if (Source != null)
		{
			binding.Source = Source;
		}
		binding.FallbackValue = FallbackValue;
		MultiBinding multiBinding = new MultiBinding();
		multiBinding.Converter = HelperConverter.Current;
		multiBinding.ConverterParameter = dependencyProperty;
		multiBinding.Bindings.Add(binding);
		multiBinding.NotifyOnSourceUpdated = true;
		frameworkElement.SetBinding(ResourceBindingKeyHelperProperty, multiBinding);
		return null;
	}
}
