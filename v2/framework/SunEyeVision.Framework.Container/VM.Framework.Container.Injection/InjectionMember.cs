using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

public abstract class InjectionMember
{
	public virtual bool BuildRequired => false;

	public virtual void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies) where TContext : IResolveContext where TPolicySet : IPolicySet
	{
	}

	protected virtual string ToString(bool debug = false)
	{
		return ToString();
	}
}
[DebuggerDisplay("{ToString(true)}")]
public abstract class InjectionMember<TMemberInfo, TData> : InjectionMember, IEquatable<TMemberInfo> where TMemberInfo : MemberInfo
{
	protected const string NoMatchFound = "No member matching data has been found.";

	protected TMemberInfo Selection { get; set; }

	public string Name { get; }

	public virtual TData Data { get; }

	public bool IsInitialized => null != Selection;

	public override bool BuildRequired => true;

	protected InjectionMember(string name, TData data)
	{
		Name = name;
		Data = data;
	}

	protected InjectionMember(TMemberInfo info, TData data)
	{
		Selection = info;
		Name = info.Name;
		Data = data;
	}

	public abstract TMemberInfo MemberInfo(Type type);

	public abstract IEnumerable<TMemberInfo> DeclaredMembers(Type type);

	public virtual bool Equals(TMemberInfo other)
	{
		return Selection?.Equals(other) ?? false;
	}

	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			if (obj is TMemberInfo val)
			{
				TMemberInfo other = val;
				return Equals(other);
			}
			if (obj is IEquatable<TMemberInfo> equatable)
			{
				return equatable.Equals(Selection);
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Selection?.GetHashCode() ?? 0;
	}

	public override void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies)
	{
		Func<Type, InjectionMember, TMemberInfo> func = policies.Get<Func<Type, InjectionMember, TMemberInfo>>() ?? new Func<Type, InjectionMember, TMemberInfo>(SelectMember);
		Selection = func(mappedToType, this);
	}

	public override string ToString()
	{
		return ToString();
	}

	protected virtual TMemberInfo SelectMember(Type type, InjectionMember member)
	{
		throw new NotImplementedException();
	}
}
