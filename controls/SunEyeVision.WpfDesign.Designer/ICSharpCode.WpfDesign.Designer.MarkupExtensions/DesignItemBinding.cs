using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.MarkupExtensions;

/// <summary>
/// A Binding to a DesignItem of Object
///
/// This can be used for Example your own Property Pages for Designer Objects
/// </summary>
public class DesignItemBinding : MarkupExtension
{
	private class DesignItemSetConverter : IValueConverter
	{
		private DesignItem _designItem;

		private string _propertyName;

		private DependencyProperty _property;

		private bool _singleItemProperty;

		private bool _askWhenMultipleItemsSelected;

		private IValueConverter _converter;

		public DesignItemSetConverter(DesignItem desigItem, string propertyName, bool singleItemProperty, bool askWhenMultipleItemsSelected, IValueConverter converter)
		{
			_designItem = desigItem;
			_propertyName = propertyName;
			_singleItemProperty = singleItemProperty;
			_converter = converter;
			_askWhenMultipleItemsSelected = askWhenMultipleItemsSelected;
		}

		public DesignItemSetConverter(DesignItem desigItem, DependencyProperty property, bool singleItemProperty, bool askWhenMultipleItemsSelected, IValueConverter converter)
		{
			_designItem = desigItem;
			_property = property;
			_propertyName = property.Name;
			_singleItemProperty = singleItemProperty;
			_converter = converter;
			_askWhenMultipleItemsSelected = askWhenMultipleItemsSelected;
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (_converter != null)
			{
				return _converter.Convert(value, targetType, parameter, culture);
			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			object obj = value;
			if (_converter != null)
			{
				obj = _converter.ConvertBack(value, targetType, parameter, culture);
			}
			ChangeGroup changeGroup = _designItem.OpenGroup("Property: " + _propertyName);
			try
			{
				DesignItemProperty designItemProperty = null;
				if (_property != null)
				{
					try
					{
						designItemProperty = _designItem.Properties.GetProperty(_property);
					}
					catch (Exception)
					{
						designItemProperty = _designItem.Properties.GetAttachedProperty(_property);
					}
				}
				else
				{
					designItemProperty = _designItem.Properties.GetProperty(_propertyName);
				}
				designItemProperty.SetValue(obj);
				if (!_singleItemProperty && _designItem.Services.Selection.SelectedItems.Count > 1)
				{
					MessageBoxResult messageBoxResult = MessageBoxResult.Yes;
					if (_askWhenMultipleItemsSelected)
					{
						messageBoxResult = MessageBox.Show("Apply changes to all selected Items", "", MessageBoxButton.YesNo);
					}
					if (messageBoxResult == MessageBoxResult.Yes)
					{
						foreach (DesignItem selectedItem in _designItem.Services.Selection.SelectedItems)
						{
							try
							{
								designItemProperty = ((_property == null) ? selectedItem.Properties.GetProperty(_propertyName) : selectedItem.Properties.GetProperty(_property));
							}
							catch (Exception)
							{
							}
							designItemProperty?.SetValue(obj);
						}
					}
				}
				changeGroup.Commit();
			}
			catch (Exception)
			{
				changeGroup.Abort();
			}
			return obj;
		}
	}

	private string _propertyName;

	private DependencyProperty _property;

	private Binding _binding;

	private DesignItemSetConverter _converter;

	private DependencyProperty _targetProperty;

	private FrameworkElement _targetObject;

	public bool SingleItemProperty { get; set; }

	public bool AskWhenMultipleItemsSelected { get; set; }

	public IValueConverter Converter { get; set; }

	public object ConverterParameter { get; set; }

	public UpdateSourceTrigger UpdateSourceTrigger { get; set; }

	public UpdateSourceTrigger? UpdateSourceTriggerMultipleSelected { get; set; }

	public DesignItemBinding(string path)
	{
		_propertyName = path;
		UpdateSourceTrigger = UpdateSourceTrigger.Default;
		AskWhenMultipleItemsSelected = true;
	}

	public DesignItemBinding(DependencyProperty property)
	{
		_property = property;
		UpdateSourceTrigger = UpdateSourceTrigger.Default;
		AskWhenMultipleItemsSelected = true;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		IProvideValueTarget provideValueTarget = (IProvideValueTarget)serviceProvider.GetService(typeof(IProvideValueTarget));
		if (provideValueTarget != null)
		{
			_targetObject = provideValueTarget.TargetObject as FrameworkElement;
			_targetProperty = provideValueTarget.TargetProperty as DependencyProperty;
		}
		if (_targetObject != null)
		{
			_targetObject.DataContextChanged += targetObject_DataContextChanged;
		}
		return null;
	}

	public void CreateBindingOnProperty(DependencyProperty targetProperty, FrameworkElement targetObject)
	{
		_targetProperty = targetProperty;
		_targetObject = targetObject;
		_targetObject.DataContextChanged += targetObject_DataContextChanged;
		targetObject_DataContextChanged(_targetObject, default);
	}

	private void targetObject_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		object dataContext = ((FrameworkElement)sender).DataContext;
		DesignContext designContext = null;
		FrameworkElement frameworkElement = null;
		DesignItem designItem = null;
		if (dataContext is DesignItem)
		{
			designItem = (DesignItem)dataContext;
			designContext = designItem.Context;
			frameworkElement = designItem.View as FrameworkElement;
		}
		else if (dataContext is FrameworkElement)
		{
			frameworkElement = (FrameworkElement)dataContext;
			DesignSurface designSurface = frameworkElement.TryFindParent<DesignSurface>();
			if (designSurface != null)
			{
				designContext = designSurface.DesignContext;
				designItem = designContext.Services.Component.GetDesignItem(frameworkElement);
			}
		}
		if (designContext != null)
		{
			if (_property != null)
			{
				_binding = new Binding();
				_binding.Path = new PropertyPath(_property);
				_binding.Source = frameworkElement;
				_binding.UpdateSourceTrigger = UpdateSourceTrigger;
				if (designItem.Services.Selection.SelectedItems.Count > 1 && UpdateSourceTriggerMultipleSelected.HasValue)
				{
					_binding.UpdateSourceTrigger = UpdateSourceTriggerMultipleSelected.Value;
				}
				_binding.Mode = BindingMode.TwoWay;
				_binding.ConverterParameter = ConverterParameter;
				_converter = new DesignItemSetConverter(designItem, _property, SingleItemProperty, AskWhenMultipleItemsSelected, Converter);
				_binding.Converter = _converter;
				_targetObject.SetBinding(_targetProperty, _binding);
			}
			else
			{
				_binding = new Binding(_propertyName);
				_binding.Source = frameworkElement;
				_binding.UpdateSourceTrigger = UpdateSourceTrigger;
				if (designItem.Services.Selection.SelectedItems.Count > 1 && UpdateSourceTriggerMultipleSelected.HasValue)
				{
					_binding.UpdateSourceTrigger = UpdateSourceTriggerMultipleSelected.Value;
				}
				_binding.Mode = BindingMode.TwoWay;
				_binding.ConverterParameter = ConverterParameter;
				_converter = new DesignItemSetConverter(designItem, _propertyName, SingleItemProperty, AskWhenMultipleItemsSelected, Converter);
				_binding.Converter = _converter;
				_targetObject.SetBinding(_targetProperty, _binding);
			}
		}
		else
		{
			_targetObject.ClearValue(_targetProperty);
		}
	}
}
