using System;
using System.ComponentModel;
using System.Windows;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Represents a property assignable in XAML.
/// This can be a normal .NET property or an attached property.
/// </summary>
internal abstract class XamlPropertyInfo
{
	public abstract TypeConverter TypeConverter { get; }

	public abstract Type TargetType { get; }

	public abstract Type ReturnType { get; }

	public abstract string Name { get; }

	public abstract string FullyQualifiedName { get; }

	public abstract bool IsAttached { get; }

	public abstract bool IsCollection { get; }

	public virtual bool IsEvent => false;

	public virtual bool IsAdvanced => false;

	public virtual DependencyProperty DependencyProperty => null;

	public abstract string Category { get; }

	public abstract object GetValue(object instance);

	public abstract void SetValue(object instance, object value);

	public abstract void ResetValue(object instance);
}
