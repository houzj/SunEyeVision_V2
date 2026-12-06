using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// View-Model class for the property grid.
/// </summary>
public class PropertyNode : INotifyPropertyChanged
{
	private static object Unset = new object();

	private bool raiseEvents = true;

	private bool hasStringConverter;

	private bool isExpanded;

	private bool isVisible;

	/// <summary>
	/// Gets the properties that are presented by this node.
	/// This might be multiple properties if multiple controls are selected.
	/// </summary>
	public ReadOnlyCollection<DesignItemProperty> Properties { get; private set; }

	/// <summary>
	/// Gets the name of the property.
	/// </summary>
	public string Name
	{
		get
		{
			DependencyProperty dependencyProperty = FirstProperty.DependencyProperty;
			if (dependencyProperty != null)
			{
				DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(dependencyProperty, FirstProperty.DesignItem.ComponentType);
				if (dependencyPropertyDescriptor.IsAttached)
				{
					return dependencyPropertyDescriptor.Name;
				}
			}
			return FirstProperty.Name;
		}
	}

	/// <summary>
	/// Gets if this property node represents an event.
	/// </summary>
	public bool IsEvent => FirstProperty.IsEvent;

	/// <summary>
	/// Gets the design context associated with this set of properties.
	/// </summary>
	public DesignContext Context => FirstProperty.DesignItem.Context;

	/// <summary>
	/// Gets the service container associated with this set of properties.
	/// </summary>
	public ServiceContainer Services => FirstProperty.DesignItem.Services;

	/// <summary>
	/// Gets the editor control that edits this property.
	/// </summary>
	public FrameworkElement Editor { get; private set; }

	/// <summary>
	/// Gets the first property (equivalent to Properties[0])
	/// </summary>
	public DesignItemProperty FirstProperty => Properties[0];

	/// <summary>
	/// For nested property nodes, gets the parent node.
	/// </summary>
	public PropertyNode Parent { get; private set; }

	/// <summary>
	/// For nested property nodes, gets the level of this node.
	/// </summary>
	public int Level { get; private set; }

	/// <summary>
	/// Gets the category of this node.
	/// </summary>
	public Category Category { get; set; }

	/// <summary>
	/// Gets the list of child nodes.
	/// </summary>
	public ObservableCollection<PropertyNode> Children { get; private set; }

	/// <summary>
	/// Gets the list of advanced child nodes (not visible by default).
	/// </summary>
	public ObservableCollection<PropertyNode> MoreChildren { get; private set; }

	/// <summary>
	/// Gets whether this property node is currently expanded.
	/// </summary>
	public bool IsExpanded
	{
		get
		{
			return isExpanded;
		}
		set
		{
			isExpanded = value;
			UpdateChildren();
			RaisePropertyChanged("IsExpanded");
		}
	}

	/// <summary>
	/// Gets whether this property node has children.
	/// </summary>
	public bool HasChildren => Children.Count > 0 || MoreChildren.Count > 0;

	/// <summary>
	/// Gets the description object using the IPropertyDescriptionService.
	/// </summary>
	public object Description => Services.GetService<IPropertyDescriptionService>()?.GetDescription(FirstProperty);

	/// <summary>
	/// Gets/Sets the value of this property.
	/// </summary>
	public object Value
	{
		get
		{
			if (IsAmbiguous)
			{
				return null;
			}
			object valueOnInstance = FirstProperty.ValueOnInstance;
			if (valueOnInstance == DependencyProperty.UnsetValue)
			{
				return null;
			}
			return valueOnInstance;
		}
		set
		{
			SetValueCore(value);
		}
	}

	/// <summary>
	/// Gets/Sets the value of this property in string form
	/// </summary>
	public string ValueString
	{
		get
		{
			if (ValueItem == null || ValueItem.Component is MarkupExtension)
			{
				if (Value == null)
				{
					return null;
				}
				if (hasStringConverter)
				{
					return FirstProperty.TypeConverter.ConvertToInvariantString(Value);
				}
				return "(" + Value.GetType().Name + ")";
			}
			return "(" + ValueItem.ComponentType.Name + ")";
		}
		set
		{
			Value = FirstProperty.TypeConverter.ConvertFromInvariantString(value);
		}
	}

	/// <summary>
	/// Gets whether the property node is enabled for editing.
	/// </summary>
	public bool IsEnabled => ValueItem == null && hasStringConverter;

	/// <summary>
	/// Gets whether this property was set locally.
	/// </summary>
	public bool IsSet
	{
		get
		{
			foreach (DesignItemProperty property in Properties)
			{
				if (property.IsSet)
				{
					return true;
				}
			}
			return false;
		}
	}

	/// <summary>
	/// Gets the color of the name.
	/// Depends on the type of the value (binding/resource/etc.)
	/// </summary>
	public Brush NameForeground
	{
		get
		{
			if (ValueItem != null)
			{
				object component = ValueItem.Component;
				if (component is BindingBase)
				{
					return Brushes.DarkGoldenrod;
				}
				if (component is StaticResourceExtension || component is DynamicResourceExtension)
				{
					return Brushes.DarkGreen;
				}
			}
			return SystemColors.WindowTextBrush;
		}
	}

	/// <summary>
	/// Returns the DesignItem that owns the property (= the DesignItem that is currently selected).
	/// Returns null if multiple DesignItems are selected.
	/// </summary>
	public DesignItem ValueItem
	{
		get
		{
			if (Properties.Count == 1)
			{
				return FirstProperty.Value;
			}
			return null;
		}
	}

	/// <summary>
	/// Gets whether the property value is ambiguous (multiple controls having different values are selected).
	/// </summary>
	public bool IsAmbiguous
	{
		get
		{
			foreach (DesignItemProperty property in Properties)
			{
				if (!object.Equals(property.ValueOnInstance, FirstProperty.ValueOnInstance))
				{
					return true;
				}
			}
			return false;
		}
	}

	/// <summary>
	/// Gets/Sets whether the property is visible.
	/// </summary>
	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			isVisible = value;
			RaisePropertyChanged("IsVisible");
		}
	}

	/// <summary>
	/// Gets whether resetting the property is possible.
	/// </summary>
	public bool CanReset => IsSet;

	/// <summary>
	/// Occurs when a property has changed. Used to support WPF data binding.
	/// </summary>
	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>
	/// Resets the property.
	/// </summary>
	public void Reset()
	{
		SetValueCore(Unset);
	}

	/// <summary>
	/// Replaces the value of this node with a new binding.
	/// </summary>
	public void CreateBinding()
	{
		Value = new Binding();
		IsExpanded = true;
	}

	private void SetValueCore(object value)
	{
		raiseEvents = false;
		if (value == Unset)
		{
			foreach (DesignItemProperty property in Properties)
			{
				property.Reset();
			}
		}
		else
		{
			foreach (DesignItemProperty property2 in Properties)
			{
				if (property2.DesignItem.Component is TextBlock && property2.DependencyProperty == TextBlock.TextProperty)
				{
					property2.DesignItem.ContentProperty.CollectionElements.Clear();
				}
				property2.SetValue(value);
			}
		}
		raiseEvents = true;
		OnValueChanged();
	}

	private void OnValueChanged()
	{
		RaisePropertyChanged("IsSet");
		RaisePropertyChanged("Value");
		RaisePropertyChanged("ValueString");
		RaisePropertyChanged("IsAmbiguous");
		RaisePropertyChanged("FontWeight");
		RaisePropertyChanged("IsEnabled");
		RaisePropertyChanged("NameForeground");
		UpdateChildren();
	}

	private void OnValueOnInstanceChanged()
	{
		RaisePropertyChanged("Value");
		RaisePropertyChanged("ValueString");
	}

	/// <summary>
	/// Creates a new PropertyNode instance.
	/// </summary>
	public PropertyNode()
	{
		Children = new ObservableCollection<PropertyNode>();
		MoreChildren = new ObservableCollection<PropertyNode>();
	}

	private PropertyNode(DesignItemProperty[] properties, PropertyNode parent)
		: this()
	{
		Parent = parent;
		Level = ((parent != null) ? (parent.Level + 1) : 0);
		Load(properties);
	}

	/// <summary>
	/// Initializes this property node with the specified properties.
	/// </summary>
	public void Load(DesignItemProperty[] properties)
	{
		if (Properties != null)
		{
			foreach (DesignItemProperty property in Properties)
			{
				property.ValueChanged -= property_ValueChanged;
				property.ValueOnInstanceChanged -= property_ValueOnInstanceChanged;
			}
		}
		Properties = new ReadOnlyCollection<DesignItemProperty>(properties);
		if (Editor == null)
		{
			Editor = EditorManager.CreateEditor(FirstProperty);
		}
		foreach (DesignItemProperty designItemProperty in properties)
		{
			designItemProperty.ValueChanged += property_ValueChanged;
			designItemProperty.ValueOnInstanceChanged += property_ValueOnInstanceChanged;
		}
		hasStringConverter = FirstProperty.TypeConverter.CanConvertFrom(typeof(string)) && FirstProperty.TypeConverter.CanConvertTo(typeof(string));
		OnValueChanged();
	}

	private void property_ValueOnInstanceChanged(object sender, EventArgs e)
	{
		if (raiseEvents)
		{
			OnValueOnInstanceChanged();
		}
	}

	private void property_ValueChanged(object sender, EventArgs e)
	{
		if (raiseEvents)
		{
			OnValueChanged();
		}
	}

	private void UpdateChildren()
	{
		Children.Clear();
		MoreChildren.Clear();
		if ((Parent == null || Parent.IsExpanded) && ValueItem != null)
		{
			IEnumerable<PropertyNode> enumerable = from d in TypeHelper.GetAvailableProperties(ValueItem.Component)
				orderby d.Name
				select new PropertyNode(new DesignItemProperty[1] { ValueItem.Properties.GetProperty(d) }, this);
			foreach (PropertyNode item in enumerable)
			{
				if (Metadata.IsBrowsable(item.FirstProperty))
				{
					item.IsVisible = true;
					if (Metadata.IsPopularProperty(item.FirstProperty))
					{
						Children.Add(item);
					}
					else
					{
						MoreChildren.Add(item);
					}
				}
			}
		}
		RaisePropertyChanged("HasChildren");
	}

	private void RaisePropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}
