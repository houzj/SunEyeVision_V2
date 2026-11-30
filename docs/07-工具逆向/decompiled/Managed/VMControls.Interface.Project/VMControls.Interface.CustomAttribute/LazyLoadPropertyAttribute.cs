using System;

namespace VMControls.Interface.CustomAttribute;

public class LazyLoadPropertyAttribute : Attribute
{
	public string LoadMethodName { get; set; }
}
