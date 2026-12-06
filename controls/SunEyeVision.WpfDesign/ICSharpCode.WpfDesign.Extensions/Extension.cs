using System.Windows;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Base class for all Extensions.
/// </summary>
/// <remarks>
/// The class design in the ICSharpCode.WpfDesign.Extensions namespace was made to match that of Cider
/// as described in the blog posts:
/// http://blogs.msdn.com/jnak/archive/2006/04/24/580393.aspx
/// http://blogs.msdn.com/jnak/archive/2006/08/04/687166.aspx
/// </remarks>
public abstract class Extension
{
	/// <summary>
	/// Gets or sets a semicolon-separated list with extension names that is disabled for a component's view.
	/// </summary>
	public static readonly DependencyProperty DisabledExtensionsProperty = DependencyProperty.RegisterAttached("DisabledExtensions", typeof(string), typeof(Extension), new PropertyMetadata(null));

	/// <summary>
	/// Disables the mouse over Extension for this Element
	/// </summary>
	public static readonly DependencyProperty DisableMouseOverExtensionsProperty = DependencyProperty.RegisterAttached("DisableMouseOverExtensions", typeof(bool), typeof(Extension), new PropertyMetadata(false));

	/// <summary>
	/// Gets the value of the <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty" /> attached property for an object.
	/// </summary>
	/// <param name="obj">The object from which the property value is read.</param>
	/// <returns>The object's <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty" /> property value.</returns>
	public static string GetDisabledExtensions(DependencyObject obj)
	{
		if (obj != null)
		{
			return (string)obj.GetValue(DisabledExtensionsProperty);
		}
		return null;
	}

	/// <summary>
	/// Sets the value of the <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty" /> attached property for an object. 
	/// </summary>
	/// <param name="obj">The object to which the attached property is written.</param>
	/// <param name="value">The value to set.</param>
	public static void SetDisabledExtensions(DependencyObject obj, string value)
	{
		obj.SetValue(DisabledExtensionsProperty, value);
	}

	/// <summary>
	/// Gets the value of the <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisableMouseOverExtensionsProperty" /> attached property for an object.
	/// </summary>
	/// <param name="obj">The object from which the property value is read.</param>
	/// <returns>The object's <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisableMouseOverExtensionsProperty" /> property value.</returns>
	public static bool GetDisableMouseOverExtensions(DependencyObject obj)
	{
		return (bool)obj.GetValue(DisableMouseOverExtensionsProperty);
	}

	/// <summary>
	/// Sets the value of the <see cref="F:ICSharpCode.WpfDesign.Extensions.Extension.DisableMouseOverExtensionsProperty" /> attached property for an object. 
	/// </summary>
	/// <param name="obj">The object to which the attached property is written.</param>
	/// <param name="value">The value to set.</param>
	public static void SetDisableMouseOverExtensions(DependencyObject obj, bool value)
	{
		obj.SetValue(DisableMouseOverExtensionsProperty, value);
	}
}
