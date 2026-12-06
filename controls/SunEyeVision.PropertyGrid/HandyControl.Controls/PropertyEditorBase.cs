using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.Converter;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using SunEyeVision.Controls;

namespace SunEyeVision.PropertyGrid.Controls;

public abstract class PropertyEditorBase : DependencyObject
{
	public abstract FrameworkElement CreateElement(PropertyItem propertyItem);

	public virtual void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
		Binding binding = new Binding($"{propertyItem.PropertyName}")
		{
			Source = propertyItem.DataSourceObj,
			Mode = GetBindingMode(propertyItem),
			UpdateSourceTrigger = GetUpdateSourceTrigger(propertyItem),
			Converter = GetConverter(propertyItem),
			NotifyOnValidationError = true
		};
		ValidateRuleCheck(propertyItem, binding, element as FrameworkElement);
		BindingOperations.SetBinding(element, GetDependencyProperty(), binding);
	}

	protected void ValidateRuleCheck(PropertyItem propertyItem, Binding binding, FrameworkElement monitorFe)
	{
		if (monitorFe != null)
		{
			ValidationRule validationRule = GetValidationRule(propertyItem);
			if (validationRule != null)
			{
				binding.NotifyOnValidationError = true;
				validationRule.ValidatesOnTargetUpdated = false;
				binding.ValidationRules.Add(validationRule);
				monitorFe.AddHandler(Validation.ErrorEvent, new EventHandler<ValidationErrorEventArgs>(OnValidationError));
			}
		}
	}

	private void OnValidationError(object sender, ValidationErrorEventArgs e)
	{
		if (e.Action == ValidationErrorEventAction.Added)
		{
			SevMessageBox.Show(e.Error.ErrorContent.ToString(), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
		}
	}

	public virtual void Dispose()
	{
	}

	public abstract DependencyProperty GetDependencyProperty();

	public virtual BindingMode GetBindingMode(PropertyItem propertyItem)
	{
		return propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay;
	}

	public virtual UpdateSourceTrigger GetUpdateSourceTrigger(PropertyItem propertyItem)
	{
		return UpdateSourceTrigger.PropertyChanged;
	}

	protected virtual IValueConverter GetConverter(PropertyItem propertyItem)
	{
		return new ValueChangedBaseConverter
		{
			PropertyItemA = propertyItem
		};
	}

	protected virtual ValidationRule GetDefaultValidationRule(PropertyItem propertyItem)
	{
		return null;
	}

	protected ValidationRule GetValidationRule(PropertyItem propertyItem)
	{
		if (propertyItem == null)
		{
			return null;
		}
		if (propertyItem.DataSourceObj is IShowPropertyFilter { ShowPropertyLstA: not null } showPropertyFilter)
		{
			CustomValidationRuleBase customValidationRuleBase = showPropertyFilter.ShowPropertyLstA.FirstOrDefault((FilterProperty t) => t.PropertyNameA == propertyItem.PropertyName)?.ValidationRuleA;
			if (customValidationRuleBase != null)
			{
				customValidationRuleBase.PropertyItemA = propertyItem;
				return customValidationRuleBase;
			}
		}
		return (propertyItem.CustomValidationRuleA != null) ? propertyItem.CustomValidationRuleA : GetDefaultValidationRule(propertyItem);
	}
}
