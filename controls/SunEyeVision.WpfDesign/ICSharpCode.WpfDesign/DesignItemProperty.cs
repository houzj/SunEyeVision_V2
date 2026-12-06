using System;
using System.ComponentModel;
using System.Windows;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Represents a property of a DesignItem.
/// All changes done via the DesignItemProperty class are represented in the underlying model (e.g. XAML).
/// All such changes are recorded in the currently running designer transaction (<see cref="T:ICSharpCode.WpfDesign.ChangeGroup" />),
/// enabling Undo/Redo support.
/// Warning: Changes directly done to control instances might not be reflected in the model.
/// </summary>
public abstract class DesignItemProperty : INotifyPropertyChanged
{
	/// <summary>
	/// Gets the property name.
	/// </summary>
	public abstract string Name { get; }

	/// <summary>
	/// Gets the return type of the property.
	/// </summary>
	public abstract Type ReturnType { get; }

	/// <summary>
	/// Gets the type that declares the property.
	/// </summary>
	public abstract Type DeclaringType { get; }

	/// <summary>
	/// Gets the category of the property.
	/// </summary>
	public abstract string Category { get; }

	/// <summary>
	/// Gets the type converter used to convert property values to/from string.
	/// </summary>
	public virtual TypeConverter TypeConverter => TypeDescriptor.GetConverter(ReturnType);

	/// <summary>
	/// Gets if the property represents a collection.
	/// </summary>
	public abstract bool IsCollection { get; }

	/// <summary>
	/// Gets if the property represents an event.
	/// </summary>
	public abstract bool IsEvent { get; }

	/// <summary>
	/// Gets the elements represented by the collection.
	/// </summary>
	public abstract IObservableList<DesignItem> CollectionElements { get; }

	/// <summary>
	/// Gets the value of the property. This property returns null if the value is not set,
	/// or if the value is set to a primitive value.
	/// </summary>
	public abstract DesignItem Value { get; }

	/// <summary>
	/// Gets the string value of the property. This property returns null if the value is not set,
	/// or if the value is set to a non-primitive value (i.e. represented by a <see cref="P:ICSharpCode.WpfDesign.DesignItemProperty.DesignItem" />, accessible through <see cref="P:ICSharpCode.WpfDesign.DesignItemProperty.Value" /> property).
	/// </summary>
	public abstract string TextValue { get; }

	/// <summary>
	/// Gets/Sets the value of the property on the designed instance.
	/// If the property is not set, this returns the default value.
	/// </summary>
	public abstract object ValueOnInstance { get; }

	/// <summary>
	/// Gets if the property is set on the design item.
	/// </summary>
	public abstract bool IsSet { get; }

	/// <summary>
	/// Gets the parent design item.
	/// </summary>
	public abstract DesignItem DesignItem { get; }

	/// <summary>
	/// Gets the dependency property, or null if this property does not represent a dependency property.
	/// </summary>
	public abstract DependencyProperty DependencyProperty { get; }

	/// <summary>
	/// Gets if this property is considered "advanced" and should be hidden by default in a property grid.
	/// </summary>
	public virtual bool IsAdvanced => false;

	/// <summary>
	/// Gets the full name of the property (DeclaringType.FullName + "." + Name).
	/// </summary>
	public string FullName => DeclaringType.FullName + "." + Name;

	/// <summary>
	/// Gets the View of the Value or the ValueOnInstance 
	/// (e.g. a Content Property has a DesignItem if it's a Complex Object, if it's only a Text it only has ValueOnInstance)
	/// </summary>		
	public object ValueOnInstanceOrView => (Value == null) ? ValueOnInstance : Value.View;

	/// <summary>
	/// Gets the full name of the dependency property. Returns the normal FullName if the property
	/// isn't a dependency property.
	/// </summary>
	public string DependencyFullName
	{
		get
		{
			if (DependencyProperty != null)
			{
				return DependencyProperty.GetFullName();
			}
			return FullName;
		}
	}

	/// <summary>
	/// Is raised when the value of the property changes (by calling <see cref="M:ICSharpCode.WpfDesign.DesignItemProperty.SetValue(System.Object)" /> or <see cref="M:ICSharpCode.WpfDesign.DesignItemProperty.Reset" />).
	/// </summary>
	public abstract event EventHandler ValueChanged;

	/// <summary>
	/// Is raised when the <see cref="P:ICSharpCode.WpfDesign.DesignItemProperty.ValueOnInstance" /> property changes.
	/// This event is not raised when the value is changed without going through the designer infrastructure.
	/// </summary>
	public abstract event EventHandler ValueOnInstanceChanged;

	/// <summary>
	/// Occurs when the value of the IsSet property changes.
	/// </summary>
	public abstract event EventHandler IsSetChanged;

	/// <summary>
	/// It's raised when a property value changes.
	/// </summary>
	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>
	/// Sets the value of the property.
	/// </summary>
	public abstract void SetValue(object value);

	/// <summary>
	/// Resets the property value to the default, possibly removing it from the list of properties.
	/// </summary>
	public abstract void Reset();

	/// <summary>
	/// Raises the Property changed Event for the speciefied Property
	/// </summary>
	/// <param name="propertyName"></param>
	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public virtual void CreatePropertyValue(object instanc)
	{
	}
}
