using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class MemberInfoBase<TMemberInfo> : InjectionMember<TMemberInfo, object> where TMemberInfo : MemberInfo
{
	protected abstract Type MemberType { get; }

	protected MemberInfoBase(string name, object data)
		: base(name, data)
	{
	}

	public override TMemberInfo MemberInfo(Type type)
	{
		if (Selection.DeclaringType != null && !Selection.DeclaringType.IsGenericType && !Selection.DeclaringType.ContainsGenericParameters)
		{
			return Selection;
		}
		return DeclaredMember(type, Selection.Name);
	}

	protected override TMemberInfo SelectMember(Type type, InjectionMember _)
	{
		foreach (TMemberInfo item in DeclaredMembers(type))
		{
			if (!(item.Name != Name))
			{
				return item;
			}
		}
		throw new ArgumentException("No member matching data has been found.");
	}

	protected abstract TMemberInfo DeclaredMember(Type type, string name);

	protected override string ToString(bool debug = false)
	{
		if (!(null == Selection))
		{
			return $"{GetType().Name}: {Selection.DeclaringType}.{Name}";
		}
		return $"{GetType().Name}: {Name}";
	}
}
