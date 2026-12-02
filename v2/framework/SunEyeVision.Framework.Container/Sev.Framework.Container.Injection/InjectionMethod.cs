using System;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public class InjectionMethod : MethodBase<MethodInfo>
{
	public InjectionMethod(string name, params object[] arguments)
		: base(name, arguments)
	{
	}

	protected override MethodInfo SelectMember(Type type, InjectionMember _)
	{
		bool flag = (Data?.Length ?? 0) == 0;
		foreach (MethodInfo item in DeclaredMembers(type))
		{
			if (Name != null)
			{
				if (Name != item.Name)
				{
					continue;
				}
				if (flag)
				{
					return item;
				}
			}
			if (Data.MatchMemberInfo(item))
			{
				return item;
			}
		}
		throw new ArgumentException("No member matching data has been found.");
	}

	public override IEnumerable<MethodInfo> DeclaredMembers(Type type)
	{
		foreach (MethodInfo declaredMethod in type.GetDeclaredMethods())
		{
			if (!declaredMethod.IsFamily && !declaredMethod.IsPrivate && !declaredMethod.IsStatic && declaredMethod.Name == Name)
			{
				yield return declaredMethod;
			}
		}
	}

	protected override string ToString(bool debug = false)
	{
		if (debug)
		{
			if (!(null == Selection))
			{
				return $"{GetType().Name}: {Selection.DeclaringType}.{Name}({Selection.Signature()})";
			}
			return $"{GetType().Name}: {Name}({Data.Signature()})";
		}
		if (!(null == Selection))
		{
			return $"Invoke: {Selection.DeclaringType}.{Name}({Selection.Signature()})";
		}
		return $"Invoke.Method('{Name}', {Data.Signature()})";
	}
}
