using System.Collections.Generic;
using System.ComponentModel;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Used to get properties for a Design Item.
/// </summary>
public interface IComponentPropertyService
{
	/// <summary>
	/// Get all Properties for a DesignItem
	/// </summary>
	/// <param name="designItem"></param>
	/// <returns></returns>
	IEnumerable<MemberDescriptor> GetAvailableProperties(DesignItem designItem);

	/// <summary>
	/// Get all possible Events for a DesignItem
	/// </summary>
	/// <param name="designItem"></param>
	/// <returns></returns>
	IEnumerable<MemberDescriptor> GetAvailableEvents(DesignItem designItem);

	/// <summary>
	/// Get all Properties for multiple Design Items 
	/// </summary>
	/// <param name="designItems"></param>
	/// <returns></returns>
	IEnumerable<MemberDescriptor> GetCommonAvailableProperties(IEnumerable<DesignItem> designItems);
}
