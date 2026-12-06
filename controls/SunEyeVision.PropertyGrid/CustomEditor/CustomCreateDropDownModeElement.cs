using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools;
using SunEyeVision.PropertyGrid.Tools.Helper;

namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomCreateDropDownModeElement : CustomCreateElementBase, ICreateElement
{
	public Popup _popUp;

	private TextToogleButton _toogleButton;

	public CustomCreateDropDownModeElement(CustomEditorBase customEditorBase)
		: base(customEditorBase)
	{
	}

	public FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		_toogleButton = new TextToogleButton
		{
			Style = HResourceHelper.GetResourceInternal<Style>("ArrawToogleButton"),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			Height = 28.0
		};
		_toogleButton.SetBinding(TextToogleButton.TextProperty, new Binding(propertyItem.PropertyName)
		{
			Source = propertyItem.DataSourceObj,
			Mode = BindingMode.OneWay,
			Converter = CustomEditorA?.GetShowValueConverter()
		});
		_toogleButton.SetBinding(FrameworkElement.ToolTipProperty, new Binding(propertyItem.PropertyName)
		{
			Source = propertyItem.DataSourceObj,
			Mode = BindingMode.OneWay,
			Converter = CustomEditorA?.GetShowValueConverter()
		});
		if (_popUp == null)
		{
			_popUp = new DropdownPopup
			{
				AllowsTransparency = CustomEditorA.AllowsTransparency,
				StaysOpen = CustomEditorA.StaysOpen,
				Placement = PlacementMode.Bottom,
				PlacementTarget = _toogleButton,
				VerticalOffset = 5.0
			};
			_popUp.PopupAnimation = PopupAnimation.Slide;
			_popUp.Closed += _popUp_Closed;
		}
		else
		{
			_popUp.PlacementTarget = _toogleButton;
		}
		_popUp.SetBinding(Popup.IsOpenProperty, new Binding("IsChecked")
		{
			Source = _toogleButton,
			Mode = BindingMode.OneWay
		});
		FrameworkElement frameworkElement = CustomEditorA.CustomEditUI(propertyItem);
		if (frameworkElement != null)
		{
			_popUp.Child = frameworkElement;
			if (frameworkElement.Width == double.NaN || frameworkElement.Height == double.NaN)
			{
				_popUp.Width = 200.0;
				_popUp.Height = 200.0;
			}
		}
		return _toogleButton;
	}

	private void _popUp_Closed(object sender, System.EventArgs e)
	{
		object obj = CustomEditorA?.GetResult();
		if (obj != null && CustomEditorA?.PropertyItemA != null)
		{
			CustomEditorA?.ValueChanged(obj);
			PropertyItem propertyItem = CustomEditorA?.PropertyItemA;
			ReflectionHelper.SetPropertyValue(CustomEditorA.PropertyItemA.DataSourceObj, CustomEditorA.PropertyItemA.PropertyDescriptorA.Name, obj);
			_toogleButton.SetBinding(TextToogleButton.TextProperty, new Binding(propertyItem.PropertyName)
			{
				Source = propertyItem.DataSourceObj,
				Mode = BindingMode.OneWay,
				Converter = CustomEditorA?.GetShowValueConverter()
			});
			_toogleButton.SetBinding(FrameworkElement.ToolTipProperty, new Binding(propertyItem.PropertyName)
			{
				Source = propertyItem.DataSourceObj,
				Mode = BindingMode.OneWay,
				Converter = CustomEditorA?.GetShowValueConverter()
			});
		}
		_toogleButton.IsChecked = false;
	}

	public override void Dispose()
	{
		_toogleButton.IsChecked = false;
		_popUp.Closed -= _popUp_Closed;
	}
}
