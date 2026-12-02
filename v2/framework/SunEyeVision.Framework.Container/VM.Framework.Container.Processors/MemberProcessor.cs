using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public abstract class MemberProcessor<TMemberInfo, TData> : MemberProcessor, ISelect<TMemberInfo> where TMemberInfo : MemberInfo
{
	public struct AttributeFactoryNode(Type type, Func<Attribute, string> getName, Func<Attribute, object, object, ResolveDelegate<BuilderContext>> factory)
	{
		public readonly Type Type = type;

		public Func<Attribute, object, object, ResolveDelegate<BuilderContext>> Factory = factory;

		public Func<Attribute, string> Name = getName;
	}

	private readonly IPolicySet _policySet;

	protected AttributeFactoryNode[] AttributeFactories;

	protected virtual IEnumerable<Expression> ExpressionsFromSelection(Type type, IEnumerable<object> members)
	{
		HashSet<TMemberInfo> memberSet = new HashSet<TMemberInfo>();
		foreach (object member in members)
		{
			if (member != null)
			{
				if (member is TMemberInfo val)
				{
					TMemberInfo val2 = val;
					if (!memberSet.Add(val2))
					{
						continue;
					}
					object resolver = DependencyAttribute.Instance;
					AttributeFactoryNode[] attributeFactories = AttributeFactories;
					for (int i = 0; i < attributeFactories.Length; i++)
					{
						AttributeFactoryNode attributeFactoryNode = attributeFactories[i];
						Attribute customAttribute = GetCustomAttribute(val2, attributeFactoryNode.Type);
						if (customAttribute != null)
						{
							resolver = ((attributeFactoryNode.Factory == null) ? ((object)customAttribute) : ((object)attributeFactoryNode.Factory(customAttribute, val2, null)));
							break;
						}
					}
					yield return GetResolverExpression(val2, resolver);
					continue;
				}
				if (member is InjectionMember<TMemberInfo, TData> injectionMember)
				{
					InjectionMember<TMemberInfo, TData> injectionMember2 = injectionMember;
					TMemberInfo val3 = injectionMember2.MemberInfo(type);
					if (memberSet.Add(val3))
					{
						yield return GetResolverExpression(val3, injectionMember2.Data);
					}
					continue;
				}
			}
			throw new InvalidOperationException($"Unknown MemberInfo<{typeof(TMemberInfo)}> type");
		}
	}

	protected abstract Expression GetResolverExpression(TMemberInfo info, object resolver);

	protected MemberProcessor(IPolicySet policySet)
	{
		AttributeFactories = new AttributeFactoryNode[2]
		{
			new AttributeFactoryNode(typeof(DependencyAttribute), (Attribute a) => ((DependencyResolutionAttribute)a).Name, DependencyResolverFactory),
			new AttributeFactoryNode(typeof(OptionalDependencyAttribute), (Attribute a) => ((DependencyResolutionAttribute)a).Name, OptionalDependencyResolverFactory)
		};
		_policySet = policySet;
	}

	protected MemberProcessor(IPolicySet policySet, Type attribute)
	{
		AttributeFactories = new AttributeFactoryNode[3]
		{
			new AttributeFactoryNode(attribute, (Attribute a) => (a as DependencyResolutionAttribute)?.Name, null),
			new AttributeFactoryNode(typeof(DependencyAttribute), (Attribute a) => ((DependencyResolutionAttribute)a).Name, DependencyResolverFactory),
			new AttributeFactoryNode(typeof(OptionalDependencyAttribute), (Attribute a) => ((DependencyResolutionAttribute)a).Name, OptionalDependencyResolverFactory)
		};
		_policySet = policySet;
	}

	public void Add(Type type, Func<Attribute, string> getName, Func<Attribute, object, object, ResolveDelegate<BuilderContext>> resolutionFactory)
	{
		for (int i = 0; i < AttributeFactories.Length; i++)
		{
			if (!(AttributeFactories[i].Type != type))
			{
				AttributeFactories[i].Factory = resolutionFactory;
				return;
			}
		}
		AttributeFactoryNode[] array = new AttributeFactoryNode[AttributeFactories.Length + 1];
		Array.Copy(AttributeFactories, array, AttributeFactories.Length);
		array[AttributeFactories.Length] = new AttributeFactoryNode(type, getName, resolutionFactory);
		AttributeFactories = array;
	}

	public override IEnumerable<Expression> GetExpressions(Type type, IPolicySet registration)
	{
		IEnumerable<object> members = GetPolicy<ISelect<TMemberInfo>>(registration).Select(type, registration);
		return ExpressionsFromSelection(type, members);
	}

	public override ResolveDelegate<BuilderContext> GetResolver(Type type, IPolicySet registration, ResolveDelegate<BuilderContext> seed)
	{
		IEnumerable<object> members = GetPolicy<ISelect<TMemberInfo>>(registration).Select(type, registration);
		ResolveDelegate<BuilderContext>[] resolvers = ResolversFromSelection(type, members).Distinct().ToArray();
		return delegate(ref BuilderContext c)
		{
			object obj = (c.Existing = seed(ref c));
			if (obj == null)
			{
				return (object)null;
			}
			ResolveDelegate<BuilderContext>[] array = resolvers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i](ref c);
			}
			return c.Existing;
		};
	}

	public virtual IEnumerable<object> Select(Type type, IPolicySet registration)
	{
		if (((InternalRegistration)registration).InjectionMembers != null)
		{
			InjectionMember[] injectionMembers = ((InternalRegistration)registration).InjectionMembers;
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				if (injectionMember is InjectionMember<TMemberInfo, TData>)
				{
					yield return injectionMember;
				}
			}
		}
		IEnumerable<TMemberInfo> enumerable = DeclaredMembers(type);
		if (enumerable == null)
		{
			yield break;
		}
		foreach (TMemberInfo item in enumerable)
		{
			for (int j = 0; j < AttributeFactories.Length; j++)
			{
				if (item.IsDefined(AttributeFactories[j].Type))
				{
					yield return item;
					break;
				}
			}
		}
	}

	protected abstract Type MemberType(TMemberInfo info);

	protected abstract IEnumerable<TMemberInfo> DeclaredMembers(Type type);

	protected object PreProcessResolver(TMemberInfo info, object resolver)
	{
		if (resolver != null)
		{
			if (resolver is IResolve resolve)
			{
				return new ResolveDelegate<BuilderContext>(resolve.Resolve);
			}
			if (resolver is IResolverFactory<Type> resolverFactory)
			{
				return resolverFactory.GetResolver<BuilderContext>(MemberType(info));
			}
			if (resolver is Type type)
			{
				Type result = type;
				if (!(typeof(Type) == MemberType(info)))
				{
					return info;
				}
				return result;
			}
		}
		return resolver;
	}

	protected Attribute GetCustomAttribute(TMemberInfo info, Type type)
	{
		return info.GetCustomAttribute(type);
	}

	public TPolicyInterface GetPolicy<TPolicyInterface>(IPolicySet registration)
	{
		return (TPolicyInterface)(registration.Get(typeof(TPolicyInterface)) ?? _policySet.Get(typeof(TPolicyInterface)));
	}

	protected virtual ResolveDelegate<BuilderContext> DependencyResolverFactory(Attribute attribute, object info, object value = null)
	{
		Type type = MemberType((TMemberInfo)info);
		return delegate(ref BuilderContext context)
		{
			return context.Resolve(type, ((DependencyResolutionAttribute)attribute).Name);
		};
	}

	protected virtual ResolveDelegate<BuilderContext> OptionalDependencyResolverFactory(Attribute attribute, object info, object value = null)
	{
		Type type = MemberType((TMemberInfo)info);
		return delegate(ref BuilderContext context)
		{
			try
			{
				return context.Resolve(type, ((DependencyResolutionAttribute)attribute).Name);
			}
			catch (Exception ex) when (!(ex.InnerException is CircularDependencyException))
			{
				return value;
			}
		};
	}

	protected virtual IEnumerable<ResolveDelegate<BuilderContext>> ResolversFromSelection(Type type, IEnumerable<object> members)
	{
		HashSet<TMemberInfo> memberSet = new HashSet<TMemberInfo>();
		foreach (object member in members)
		{
			if (member != null)
			{
				if (member is TMemberInfo val)
				{
					TMemberInfo val2 = val;
					if (!memberSet.Add(val2))
					{
						continue;
					}
					object resolver = DependencyAttribute.Instance;
					AttributeFactoryNode[] attributeFactories = AttributeFactories;
					for (int i = 0; i < attributeFactories.Length; i++)
					{
						AttributeFactoryNode attributeFactoryNode = attributeFactories[i];
						Attribute customAttribute = GetCustomAttribute(val2, attributeFactoryNode.Type);
						if (customAttribute != null)
						{
							resolver = ((attributeFactoryNode.Factory == null) ? ((object)customAttribute) : ((object)attributeFactoryNode.Factory(customAttribute, val2, null)));
							break;
						}
					}
					yield return GetResolverDelegate(val2, resolver);
					continue;
				}
				if (member is InjectionMember<TMemberInfo, TData> injectionMember)
				{
					InjectionMember<TMemberInfo, TData> injectionMember2 = injectionMember;
					TMemberInfo val3 = injectionMember2.MemberInfo(type);
					if (memberSet.Add(val3))
					{
						yield return GetResolverDelegate(val3, injectionMember2.Data);
					}
					continue;
				}
			}
			throw new InvalidOperationException($"Unknown MemberInfo<{typeof(TMemberInfo)}> type");
		}
	}

	protected abstract ResolveDelegate<BuilderContext> GetResolverDelegate(TMemberInfo info, object resolver);
}
public abstract class MemberProcessor
{
	protected static readonly MethodInfo StringFormat = typeof(string).GetTypeInfo().DeclaredMethods.First((MethodInfo m) =>
	{
		ParameterInfo[] parameters = m.GetParameters();
		return m.Name == "Format" && m.GetParameters().Length == 2 && typeof(object) == parameters[1].ParameterType;
	});

	protected static readonly Expression InvalidRegistrationExpression = Expression.New(typeof(InvalidRegistrationException));

	protected static readonly Expression NewGuid = Expression.Call(typeof(Guid).GetTypeInfo().GetDeclaredMethod("NewGuid"));

	protected static readonly PropertyInfo DataProperty = typeof(Exception).GetTypeInfo().GetDeclaredProperty("Data");

	protected static readonly MethodInfo AddMethod = typeof(IDictionary).GetTypeInfo().GetDeclaredMethod("Add");

	public abstract IEnumerable<Expression> GetExpressions(Type type, IPolicySet registration);

	public abstract ResolveDelegate<BuilderContext> GetResolver(Type type, IPolicySet registration, ResolveDelegate<BuilderContext> seed);
}
