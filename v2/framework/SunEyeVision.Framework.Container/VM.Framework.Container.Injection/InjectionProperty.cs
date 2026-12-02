using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public class InjectionProperty : MemberInfoBase<PropertyInfo>
{
	protected override Type MemberType => Selection.PropertyType;

	public InjectionProperty(string name, ResolutionOption option = ResolutionOption.Required)
		: base(name, (object)((ResolutionOption.Optional == option) ? ((DependencyResolutionAttribute)OptionalDependencyAttribute.Instance) : ((DependencyResolutionAttribute)DependencyAttribute.Instance)))
	{
	}

	public InjectionProperty(string name, object value)
		: base(name, value)
	{
	}

	protected override PropertyInfo DeclaredMember(Type type, string name)
	{
		return DeclaredMembers(type).FirstOrDefault((PropertyInfo p) => p.Name == Selection.Name);
	}

	public override IEnumerable<PropertyInfo> DeclaredMembers(Type type)
	{
		foreach (PropertyInfo declaredProperty in type.GetDeclaredProperties())
		{
			if (declaredProperty.CanWrite && declaredProperty.GetIndexParameters().Length == 0)
			{
				MethodInfo setMethod = declaredProperty.GetSetMethod(nonPublic: true);
				if (!setMethod.IsPrivate && !setMethod.IsFamily)
				{
					yield return declaredProperty;
				}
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
				return $"Inject: '{Selection.DeclaringType}.{Name}' with {Data})";
			}
			return $"Inject.Property('{Name}', {Data})";
		}
		if (!(null == Selection))
		{
			return $"Resolve: '{Selection.DeclaringType}.{Name}'";
		}
		return $"Resolve.Property('{Name}')";
	}
}
