using System;

namespace SunEyeVision.Controls.Interface.CustomAttribute;

public class LazyLoadPropertyAttribute : Attribute
{
	public string LoadMethodName { get; set; }
}
