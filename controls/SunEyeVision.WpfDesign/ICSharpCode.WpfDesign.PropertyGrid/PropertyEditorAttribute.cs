using System;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// Attribute to specify that the decorated class is a editor for the specified property.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class PropertyEditorAttribute : Attribute
{
	private readonly Type propertyDeclaringType;

	private readonly string propertyName;

	/// <summary>
	/// Gets the type that declares the property that the decorated editor supports.
	/// </summary>
	public Type PropertyDeclaringType => propertyDeclaringType;

	/// <summary>
	/// Gets the name of the property that the decorated editor supports.
	/// </summary>
	public string PropertyName => propertyName;

	/// <summary>
	/// Creates a new PropertyEditorAttribute that specifies that the decorated class is a editor
	/// for the "<paramref name="propertyDeclaringType" />.<paramref name="propertyName" />".
	/// </summary>
	public PropertyEditorAttribute(Type propertyDeclaringType, string propertyName)
	{
		if (propertyDeclaringType == null)
		{
			throw new ArgumentNullException("propertyDeclaringType");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		this.propertyDeclaringType = propertyDeclaringType;
		this.propertyName = propertyName;
	}
}
