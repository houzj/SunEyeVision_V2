using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Injection;

public class InjectionConstructor : MethodBase<ConstructorInfo>
{
	public InjectionConstructor(params object[] arguments)
		: base((string)null, arguments)
	{
	}

	public InjectionConstructor(ConstructorInfo info, params object[] arguments)
		: base((string)null, arguments)
	{
		Selection = info;
	}

	protected override ConstructorInfo SelectMember(Type type, InjectionMember _)
	{
		foreach (ConstructorInfo item in DeclaredMembers(type))
		{
			if (Data.MatchMemberInfo(item))
			{
				return item;
			}
		}
		throw new ArgumentException("No member matching data has been found.");
	}

	public override IEnumerable<ConstructorInfo> DeclaredMembers(Type type)
	{
		return type.GetTypeInfo().DeclaredConstructors.Where((ConstructorInfo ctor) => !ctor.IsFamily && !ctor.IsPrivate && !ctor.IsStatic);
	}

	protected override string ToString(bool debug = false)
	{
		if (debug)
		{
			if (!(null == Selection))
			{
				return $"{GetType().Name}: {Selection.DeclaringType}({Selection.Signature()})";
			}
			return $"{GetType().Name}: ctor({Data.Signature()})";
		}
		if (!(null == Selection))
		{
			return $"Invoke {Selection.DeclaringType}({Selection.Signature()})";
		}
		return $"Invoke.Constructor({Data.Signature()})";
	}
}
