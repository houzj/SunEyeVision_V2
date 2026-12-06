namespace ICSharpCode.WpfDesign;

/// <summary>
/// Used to get a description for properties.
/// </summary>
public interface IPropertyDescriptionService
{
	/// <summary>
	/// Gets a WPF object representing a graphical description of the property.
	/// </summary>
	object GetDescription(DesignItemProperty designProperty);
}
