using System.Windows;
using System.Windows.Data;
using SunEyeVision.Localization;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.EventArgs;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.Tools.Converter;

namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomEditorBase : PropertyEditorBase
{
	public PropertyItem PropertyItemA;

	private ICreateElement _createElementTool;

	private FrameworkElement _createFe;

	public virtual CustomEditorType CustomEditorTypeA { get; } = CustomEditorType.Insert;

	public virtual bool IsOnlyShowBtn { get; } = false;

	public ICreateElement CreateElementToolA => _createElementTool;

	public virtual bool StaysOpen { get; } = false;

	public virtual bool AllowsTransparency { get; } = true;

	public virtual string ButtonTextA { get; } = AppLocalizationService.GetLang("Lang_SetCnfg");

	public bool IsOpen
	{
		set
		{
			if (CustomEditorTypeA == CustomEditorType.DropDown && _createElementTool is CustomCreateDropDownModeElement { _popUp: not null } && _createFe is TextToogleButton)
			{
				(_createFe as TextToogleButton).IsChecked = value;
			}
		}
	}

	public event RoutedEventHandler BtnClickEvent;

	public virtual FrameworkElement CreateShowValueControl(PropertyItem propertyItem)
	{
		return null;
	}

	public void OnBtnClick(object sender, RoutedEventArgs e)
	{
		if (BtnClickEvent != null)
		{
			BtnClickEvent(sender, e);
		}
	}

	public void UpdateNewValue(object newValue)
	{
		if (PropertyItemA != null)
		{
			ValueChanged(newValue);
			ReflectionHelper.SetPropertyValue(PropertyItemA.DataSourceObj, PropertyItemA.PropertyDescriptorA.Name, newValue);
		}
	}

	public void ValueChanged(object newValue)
	{
		if (PropertyItemA != null && ((PropertyItemA.Value == null && newValue != null) || (PropertyItemA.Value != null && !PropertyItemA.Value.Equals(newValue))))
		{
			PropertyValueChangedEventArgs e = new PropertyValueChangedEventArgs(PropertyItemA.DataSourceObj, PropertyItemA.PropertyDescriptorA, PropertyItemA.Value, newValue);
			PropertyItemA.PropertyValueChangedA?.NotifyPropertyChanged(e);
		}
	}

	public override void Dispose()
	{
		_createElementTool.Dispose();
	}

	public virtual IValueConverter GetShowValueConverter()
	{
		return new ShowValueConverter();
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		PropertyItemA = propertyItem;
		if (_createElementTool == null)
		{
			_createElementTool = CustomCreateElementToolFactory.CreateTool(CustomEditorTypeA, this);
		}
		_createFe = _createElementTool.CreateElement(propertyItem);
		return _createFe;
	}

	public virtual FrameworkElement CustomEditUI(PropertyItem pi)
	{
		return null;
	}

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
	}

	public virtual object GetResult()
	{
		return null;
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return null;
	}
}
