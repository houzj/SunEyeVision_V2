using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Tools;
using SunEyeVision.PropertyGrid.Tools.Helper;

namespace SunEyeVision.PropertyGrid.CustomEditor;

public class CustomCreatePopUpModeElemnt : CustomCreateElementBase, ICreateElement
{
	private Button _btn;

	public CustomCreatePopUpModeElemnt(CustomEditorBase customEditorBase)
		: base(customEditorBase)
	{
	}

	public FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		if (CustomEditorA.IsOnlyShowBtn)
		{
			_btn = new FWButton
			{
				Style = HResourceHelper.GetResourceInternal<Style>("IsOnlyShowBtnStyle"),
				Height = 28.0,
				Content = CustomEditorA.ButtonTextA,
				Width = double.NaN,
				VerticalAlignment = VerticalAlignment.Stretch,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				HorizontalContentAlignment = HorizontalAlignment.Center,
				VerticalContentAlignment = VerticalAlignment.Center
			};
			_btn.Click += Btn_Click;
		}
		else
		{
			_btn = new TextButton
			{
				Height = 28.0
			};
			FrameworkElement frameworkElement = CustomEditorA?.CreateShowValueControl(propertyItem);
			if (frameworkElement == null)
			{
				_btn.SetBinding(TextButton.TextProperty, new Binding(propertyItem.PropertyName)
				{
					Source = propertyItem.DataSourceObj,
					Mode = BindingMode.OneWay,
					Converter = CustomEditorA?.GetShowValueConverter()
				});
				_btn.SetBinding(FrameworkElement.ToolTipProperty, new Binding(propertyItem.PropertyName)
				{
					Source = propertyItem.DataSourceObj,
					Mode = BindingMode.OneWay,
					Converter = CustomEditorA?.GetShowValueConverter()
				});
			}
			else
			{
				_btn.Content = frameworkElement;
			}
			(_btn as TextButton).ClickEvent += Btn_ClickEvent;
			(_btn as TextButton).DeleteClickEvent += DeleteBtn_ClickEvent;
		}
		return _btn;
	}

	private void DeleteBtn_ClickEvent(object sender, RoutedEventArgs e)
	{
		PropertyItem propertyItemA = CustomEditorA.PropertyItemA;
		if (propertyItemA != null)
		{
			CustomEditorA?.ValueChanged(null);
			ReflectionHelper.SetPropertyValue(propertyItemA.DataSourceObj, propertyItemA.PropertyDescriptorA.Name, null);
		}
	}

	private void Btn_ClickEvent(object s, RoutedEventArgs e)
	{
		PropertyItem propertyItemA = CustomEditorA.PropertyItemA;
		FrameworkElement frameworkElement = CustomEditorA.CustomEditUI(propertyItemA);
		if (frameworkElement != null)
		{
			if (frameworkElement is BaseWindow baseWindow)
			{
				baseWindow.ShowDialog();
			}
			else if (frameworkElement is Window window)
			{
				window.ShowDialog();
			}
			object obj = CustomEditorA?.GetResult();
			if (obj != null)
			{
				ReflectionHelper.SetPropertyValue(propertyItemA.DataSourceObj, propertyItemA.PropertyDescriptorA.Name, obj);
				_btn.SetBinding(TextButton.TextProperty, new Binding(propertyItemA.PropertyName)
				{
					Source = propertyItemA.DataSourceObj,
					Mode = BindingMode.OneWay,
					Converter = CustomEditorA?.GetShowValueConverter()
				});
				_btn.SetBinding(FrameworkElement.ToolTipProperty, new Binding(propertyItemA.PropertyName)
				{
					Source = propertyItemA.DataSourceObj,
					Mode = BindingMode.OneWay,
					Converter = CustomEditorA?.GetShowValueConverter()
				});
			}
		}
		CustomEditorA?.OnBtnClick(s, e);
	}

	private void Btn_Click(object s, RoutedEventArgs e)
	{
		FrameworkElement frameworkElement = CustomEditorA.CustomEditUI(CustomEditorA.PropertyItemA);
		if (frameworkElement != null && frameworkElement is Window window)
		{
			window.ShowDialog();
		}
		CustomEditorA?.OnBtnClick(s, e);
	}

	public override void Dispose()
	{
		_btn.Click -= Btn_Click;
		_btn.Click -= Btn_ClickEvent;
	}
}
