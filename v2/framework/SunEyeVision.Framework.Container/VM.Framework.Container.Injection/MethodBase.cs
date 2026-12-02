using System;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class MethodBase<TMemberInfo> : InjectionMember<TMemberInfo, object[]> where TMemberInfo : MethodBase
{
	protected MethodBase(string name, params object[] arguments)
		: base(name, arguments)
	{
	}

	protected MethodBase(TMemberInfo info, params object[] arguments)
		: base(info, arguments)
	{
	}

	public override TMemberInfo MemberInfo(Type type)
	{
		bool flag = (from p in Selection.GetParameters()
			select p.ParameterType.GetTypeInfo()).Any((TypeInfo i) => i.IsGenericType && i.ContainsGenericParameters);
		TypeInfo typeInfo = Selection.DeclaringType.GetTypeInfo();
		if (!flag && (!typeInfo.IsGenericType || !typeInfo.ContainsGenericParameters))
		{
			return Selection;
		}
		foreach (TMemberInfo item in DeclaredMembers(type))
		{
			if (item.MetadataToken == Selection.MetadataToken)
			{
				return item;
			}
		}
		throw new InvalidOperationException($"Error selecting member on type {type}");
	}
}
