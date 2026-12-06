using System;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ShowInGroupGridAttribute : Attribute
{
	public string GroupName { get; set; }

	public int GroupIndex { get; set; }

	public ShowInGroupGridAttribute(string groupName, int groupIndex)
	{
		GroupName = groupName;
		GroupIndex = groupIndex;
	}
}
