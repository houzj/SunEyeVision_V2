using System.Windows;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Helper Class for the Markup Compatibility Properties used by VS and Blend
/// </summary>
public class XamlNamespaceProperties : FrameworkElement
{
	/// <summary>
	/// Class-Name Property
	/// </summary>
	public static readonly DependencyProperty ClassProperty = DependencyProperty.RegisterAttached("Class", typeof(string), typeof(XamlNamespaceProperties));

	/// <summary>
	/// Class Modifier Property
	/// </summary>
	public static readonly DependencyProperty ClassModifierProperty = DependencyProperty.RegisterAttached("ClassModifier", typeof(string), typeof(XamlNamespaceProperties));

	/// <summary>
	/// Type Arguments Property
	/// </summary>
	public static readonly DependencyProperty TypeArgumentsProperty = DependencyProperty.RegisterAttached("TypeArguments", typeof(string), typeof(XamlNamespaceProperties));

	/// <summary>
	/// Getter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.ClassProperty" />
	/// </summary>
	public static string GetClass(DependencyObject obj)
	{
		return (string)obj.GetValue(ClassProperty);
	}

	/// <summary>
	/// Setter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.ClassProperty" />
	/// </summary>
	public static void SetClass(DependencyObject obj, string value)
	{
		obj.SetValue(ClassProperty, value);
	}

	/// <summary>
	/// Getter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.ClassModifierProperty" />
	/// </summary>
	public static string GetClassModifier(DependencyObject obj)
	{
		return (string)obj.GetValue(ClassModifierProperty);
	}

	/// <summary>
	/// Setter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.ClassModifierProperty" />
	/// </summary>
	public static void SetClassModifier(DependencyObject obj, string value)
	{
		obj.SetValue(ClassModifierProperty, value);
	}

	/// <summary>
	/// Getter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.TypeArgumentsProperty" />
	/// </summary>
	public static string GetTypeArguments(DependencyObject obj)
	{
		return (string)obj.GetValue(TypeArgumentsProperty);
	}

	/// <summary>
	/// Getter for the <see cref="F:ICSharpCode.WpfDesign.XamlDom.XamlNamespaceProperties.TypeArgumentsProperty" />
	/// </summary>
	public static void SetTypeArguments(DependencyObject obj, string value)
	{
		obj.SetValue(TypeArgumentsProperty, value);
	}
}
