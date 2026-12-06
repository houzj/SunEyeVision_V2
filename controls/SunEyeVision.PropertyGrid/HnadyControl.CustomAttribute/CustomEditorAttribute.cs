using System;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class CustomEditorAttribute : Attribute
{
	public Type CustomEditorTypeA { get; set; }

	public CustomEditorAttribute(Type customEditorType)
	{
		CustomEditorTypeA = customEditorType;
	}
}
