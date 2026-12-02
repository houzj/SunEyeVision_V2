using System;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public class InjectionField : MemberInfoBase<FieldInfo>
{
	protected override Type MemberType => Selection.FieldType;

	public InjectionField(string name, ResolutionOption option = ResolutionOption.Required)
		: base(name, (object)((ResolutionOption.Optional == option) ? ((DependencyResolutionAttribute)OptionalDependencyAttribute.Instance) : ((DependencyResolutionAttribute)DependencyAttribute.Instance)))
	{
	}

	public InjectionField(string name, object value)
		: base(name, value)
	{
	}

	protected override FieldInfo DeclaredMember(Type type, string name)
	{
		return type.GetField(Selection.Name);
	}

	public override IEnumerable<FieldInfo> DeclaredMembers(Type type)
	{
		foreach (FieldInfo declaredField in type.GetDeclaredFields())
		{
			if (!declaredField.IsFamily && !declaredField.IsPrivate && !declaredField.IsInitOnly && !declaredField.IsStatic)
			{
				yield return declaredField;
			}
		}
	}

	protected override string ToString(bool debug = false)
	{
		if (debug)
		{
			return base.ToString(debug);
		}
		if (!(Data is DependencyResolutionAttribute))
		{
			if (!(null == Selection))
			{
				return $"Inject: '{Selection.DeclaringType}.{Name}' with '{Data}'";
			}
			return $"Inject.Field('{Name}', {Data})";
		}
		if (!(null == Selection))
		{
			return $"Resolve: '{Selection.DeclaringType}.{Name}'";
		}
		return $"Resolve.Field('{Name}')";
	}
}
