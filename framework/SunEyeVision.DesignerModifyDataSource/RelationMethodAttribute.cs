using System;

namespace SunEyeVision.DesignerModifyDataSource;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false)]
public sealed class RelationMethodAttribute : Attribute
{
	public string[] RelationMethodName { get; set; }

	public RelationMethodAttribute(params string[] methodNames)
	{
		RelationMethodName = methodNames;
	}
}
