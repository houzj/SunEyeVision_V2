using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign;

/// <summary>Supports adding and removing components</summary>
public interface IComponentService
{
	/// <summary>Called when a component is registered and added to a container.</summary>
	event EventHandler<DesignItemEventArgs> ComponentRegisteredAndAddedToContainer;

	/// <summary>Event raised whenever a component is registered</summary>
	event EventHandler<DesignItemEventArgs> ComponentRegistered;

	/// <summary>Event raised whenever a component is removed</summary>
	event EventHandler<DesignItemEventArgs> ComponentRemoved;

	/// <summary>Property Changed</summary>
	event EventHandler<DesignItemPropertyChangedEventArgs> PropertyChanged;

	/// <summary>
	/// Gets the site of an existing, registered component.
	/// </summary>
	/// <returns>
	/// The site of the component, or null if the component is not registered.
	/// </returns>
	DesignItem GetDesignItem(object component);

	/// <summary>
	/// Gets the site of an existing, registered component.
	/// </summary>
	/// <returns>
	/// The site of the component, or null if the component is not registered.
	/// </returns>
	DesignItem GetDesignItem(object component, bool findByView);

	List<DesignItem> GetAllDesignItems();

	/// <summary>Registers a component for usage in the designer.</summary>
	DesignItem RegisterComponentForDesigner(object component);

	/// <summary>Registers a component for usage in the designer.</summary>
	DesignItem RegisterComponentForDesignerRecursiveUsingXaml(object component);

	/// <summary> Set's default Property Values as defined in Metadata </summary>
	void SetDefaultPropertyValues(DesignItem designItem);
}
