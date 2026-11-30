using System.Windows;
using System.Windows.Data;

namespace SunEyeVision.SourceCommon.VMUtility;

public static class BindingHelper
{
	public static bool Binding(this FrameworkElement targetElement, object model, string dependencyProperty, string path, BindingMode mode)
	{
		return Binding(path, dependencyProperty, model, mode, targetElement);
	}

	public static bool Binding(this FrameworkElement targetElement, object model, string dependencyProperty, string path)
	{
		return Binding(path, dependencyProperty, model, BindingMode.TwoWay, targetElement);
	}

	public static bool Binding(string path, string dpName, object model, BindingMode bindingMode, FrameworkElement targetElement)
	{
		DependencyProperty dependencyProperty = targetElement.GetDependencyProperty(dpName + "Property");
		if (dependencyProperty == null)
		{
			return false;
		}
		Binding binding = new Binding();
		binding.Source = model;
		binding.Path = new PropertyPath(path);
		binding.Mode = bindingMode;
		Binding binding2 = binding;
		targetElement.SetBinding(dependencyProperty, binding2);
		return true;
	}
}
