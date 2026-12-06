using System;
using System.ComponentModel;
using System.Windows;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Helper Class for the Design Time Properties used by VS and Blend
/// </summary>
public static class DesignTimeProperties
{
	/// <summary>
	/// Design-time IsHidden property
	/// </summary>
	public static readonly DependencyProperty IsHiddenProperty = DependencyProperty.RegisterAttached("IsHidden", typeof(bool), typeof(DesignTimeProperties), new PropertyMetadata(OnIsHiddenPropertyChanged));

	/// <summary>
	/// Design-time IsLocked property.
	/// </summary>
	public static readonly DependencyProperty IsLockedProperty = DependencyProperty.RegisterAttached("IsLocked", typeof(bool), typeof(DesignTimeProperties));

	/// <summary>
	/// Design-time data context
	/// </summary>
	public static readonly DependencyProperty DataContextProperty = DependencyProperty.RegisterAttached("DataContext", typeof(object), typeof(DesignTimeProperties));

	/// <summary>
	/// Design-time design source
	/// </summary>
	public static readonly DependencyProperty DesignSourceProperty = DependencyProperty.RegisterAttached("DesignSource", typeof(object), typeof(DesignTimeProperties));

	/// <summary>
	/// Design-time width
	/// </summary>
	public static readonly DependencyProperty DesignWidthProperty = DependencyProperty.RegisterAttached("DesignWidth", typeof(double), typeof(DesignTimeProperties));

	/// <summary>
	/// Design-time height
	/// </summary>
	public static readonly DependencyProperty DesignHeightProperty = DependencyProperty.RegisterAttached("DesignHeight", typeof(double), typeof(DesignTimeProperties));

	/// <summary>
	/// Layout-Overrides
	/// </summary>
	public static readonly DependencyProperty LayoutOverridesProperty = DependencyProperty.RegisterAttached("LayoutOverrides", typeof(string), typeof(DesignTimeProperties));

	/// <summary>
	/// Design-time layout rounding
	/// </summary>
	public static readonly DependencyProperty LayoutRoundingProperty = DependencyProperty.RegisterAttached("LayoutRounding", typeof(bool), typeof(DesignTimeProperties));

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.IsHiddenProperty" />
	/// </summary>
	public static bool GetIsHidden(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsHiddenProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.IsHiddenProperty" />
	/// </summary>
	public static void SetIsHidden(DependencyObject obj, bool value)
	{
		obj.SetValue(IsHiddenProperty, value);
	}

	private static void OnIsHiddenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(UIElement.VisibilityProperty, d.GetType());
		if ((bool)e.NewValue)
		{
			EnsureHidden(d);
			dependencyPropertyDescriptor.AddValueChanged(d, OnVisibilityPropertyChanged);
		}
		else
		{
			dependencyPropertyDescriptor.RemoveValueChanged(d, OnVisibilityPropertyChanged);
			d.InvalidateProperty(UIElement.VisibilityProperty);
		}
	}

	private static void OnVisibilityPropertyChanged(object sender, EventArgs e)
	{
		if (sender is DependencyObject dependencyObject && GetIsHidden(dependencyObject))
		{
			EnsureHidden(dependencyObject);
		}
	}

	private static void EnsureHidden(DependencyObject d)
	{
		if (Visibility.Visible.Equals(d.GetValue(UIElement.VisibilityProperty)))
		{
			d.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
		}
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.IsLockedProperty" />
	/// </summary>
	public static bool GetIsLocked(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsLockedProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.IsLockedProperty" />
	/// </summary>
	public static void SetIsLocked(DependencyObject obj, bool value)
	{
		obj.SetValue(IsLockedProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DataContextProperty" />
	/// </summary>
	public static object GetDataContext(DependencyObject obj)
	{
		return obj.GetValue(DataContextProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DataContextProperty" />
	/// </summary>
	public static void SetDataContext(DependencyObject obj, bool value)
	{
		obj.SetValue(DataContextProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignSourceProperty" />
	/// </summary>
	public static object GetDesignSource(DependencyObject obj)
	{
		return obj.GetValue(DesignSourceProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignSourceProperty" />
	/// </summary>
	public static void SetDesignSource(DependencyObject obj, bool value)
	{
		obj.SetValue(DesignSourceProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignWidthProperty" />
	/// </summary>
	public static double GetDesignWidth(DependencyObject obj)
	{
		return (double)obj.GetValue(DesignWidthProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignWidthProperty" />
	/// </summary>
	public static void SetDesignWidth(DependencyObject obj, double value)
	{
		obj.SetValue(DesignWidthProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignHeightProperty" />
	/// </summary>
	public static double GetDesignHeight(DependencyObject obj)
	{
		return (double)obj.GetValue(DesignHeightProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.DesignHeightProperty" />
	/// </summary>
	public static void SetDesignHeight(DependencyObject obj, double value)
	{
		obj.SetValue(DesignHeightProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.LayoutOverridesProperty" />
	/// </summary>
	public static string GetLayoutOverrides(DependencyObject obj)
	{
		return (string)obj.GetValue(LayoutOverridesProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.LayoutOverridesProperty" />
	/// </summary>
	public static void SetLayoutOverrides(DependencyObject obj, string value)
	{
		obj.SetValue(LayoutOverridesProperty, value);
	}

	/// <summary>
	/// Getter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.LayoutRoundingProperty" />
	/// </summary>
	public static bool GetLayoutRounding(DependencyObject obj)
	{
		return (bool)obj.GetValue(LayoutRoundingProperty);
	}

	/// <summary>
	/// Setter for <see cref="F:ICSharpCode.WpfDesign.XamlDom.DesignTimeProperties.LayoutRoundingProperty" />
	/// </summary>
	public static void SetLayoutRounding(DependencyObject obj, bool value)
	{
		obj.SetValue(LayoutRoundingProperty, value);
	}
}
