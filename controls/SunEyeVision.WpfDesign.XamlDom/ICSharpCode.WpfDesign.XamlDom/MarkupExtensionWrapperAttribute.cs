using System;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Apply this to markup extensions that needs custom behavior of <see cref="M:System.Windows.Markup.MarkupExtension.ProvideValue(System.IServiceProvider)" /> in the designer.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class MarkupExtensionWrapperAttribute : Attribute
{
	/// <summary>
	/// Gets the wrapper type.
	/// </summary>
	public Type MarkupExtensionWrapperType { get; private set; }

	/// <summary>
	/// Initializes a new instance of <see cref="T:ICSharpCode.WpfDesign.XamlDom.MarkupExtensionWrapperAttribute" />.
	/// </summary>
	/// <param name="markupExtensionWrapperType">The wrapper type.</param>
	public MarkupExtensionWrapperAttribute(Type markupExtensionWrapperType)
	{
		MarkupExtensionWrapperType = markupExtensionWrapperType;
	}
}
