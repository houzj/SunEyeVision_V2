using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Builder;

[SecuritySafeCritical]
[DebuggerDisplay("Resolving: {Type},  Name: {Name}")]
public struct BuilderContext : IResolveContext, IPolicyList
{
	public delegate object ExecutePlanDelegate(BuilderStrategy[] chain, ref BuilderContext context);

	public delegate object ResolvePlanDelegate(ref BuilderContext context, ResolveDelegate<BuilderContext> resolver);

	public ResolverOverride[] Overrides;

	public IPolicyList List;

	public ILifetimeContainer Lifetime;

	public SynchronizedLifetimeManager RequiresRecovery;

	public bool BuildComplete;

	public Type DeclaringType;

	public IntPtr Parent;

	public ExecutePlanDelegate ExecutePlan;

	public ResolvePlanDelegate ResolvePlan;

	public IUnityContainer Container => Lifetime?.Container;

	public Type Type { get; set; }

	public string Name { get; set; }

	public Type RegistrationType { get; set; }

	public IPolicySet Registration { get; set; }

	public object Existing { get; set; }

	public object Resolve(Type type, string name)
	{
		if (Overrides != null)
		{
			NamedType other = new NamedType
			{
				Type = type,
				Name = name
			};
			for (int num = Overrides.Length - 1; num >= 0; num--)
			{
				ResolverOverride resolverOverride = Overrides[num];
				if (resolverOverride is IResolve resolve && resolverOverride is IEquatable<NamedType> equatable && equatable.Equals(other))
				{
					BuilderContext context = this;
					return ResolvePlan(ref context, resolve.Resolve);
				}
			}
		}
		return Resolve(type, name, (InternalRegistration)((UnityContainer)Container).GetRegistration(type, name));
	}

	public object Get(Type policyInterface)
	{
		return List.Get(RegistrationType, Name, policyInterface) ?? Registration.Get(policyInterface);
	}

	public object Get(Type type, string name, Type policyInterface)
	{
		object obj = List.Get(type, name, policyInterface);
		if (obj == null)
		{
			if (!(type != RegistrationType) && !(name != Name))
			{
				return Registration.Get(policyInterface);
			}
			obj = ((UnityContainer)Container).GetPolicy(type, name, policyInterface);
		}
		return obj;
	}

	public object Get(Type type, Type policyInterface)
	{
		return List.Get(type, "ALL", policyInterface) ?? ((UnityContainer)Container).GetPolicy(type, "ALL", policyInterface);
	}

	public void Set(Type policyInterface, object policy)
	{
		List.Set(RegistrationType, Name, policyInterface, policy);
	}

	public void Set(Type type, Type policyInterface, object policy)
	{
		List.Set(type, "ALL", policyInterface, policy);
	}

	public void Set(Type type, string name, Type policyInterface, object policy)
	{
		List.Set(type, name, policyInterface, policy);
	}

	public void Clear(Type type, string name, Type policyInterface)
	{
		List.Clear(type, name, policyInterface);
	}

	public unsafe object Resolve(Type type, string name, InternalRegistration registration)
	{
		BuilderContext value = this;
		ContainerRegistration containerRegistration = registration as ContainerRegistration;
		ILifetimeContainer lifetimeContainer;
		if (!(registration.Get(typeof(LifetimeManager)) is ContainerControlledLifetimeManager containerControlledLifetimeManager))
		{
			lifetimeContainer = Lifetime;
		}
		else
		{
			ILifetimeContainer lifetimeContainer2 = ((UnityContainer)containerControlledLifetimeManager.Scope).LifetimeContainer;
			lifetimeContainer = lifetimeContainer2;
		}
		ILifetimeContainer lifetime = lifetimeContainer;
		BuilderContext context = new BuilderContext
		{
			Lifetime = lifetime,
			Registration = registration,
			RegistrationType = type,
			Name = name,
			Type = ((containerRegistration != null) ? containerRegistration.Type : type),
			ExecutePlan = ExecutePlan,
			ResolvePlan = ResolvePlan,
			List = List,
			Overrides = Overrides,
			DeclaringType = Type,
			Parent = new IntPtr(Unsafe.AsPointer(ref value))
		};
		return ExecutePlan(registration.BuildChain, ref context);
	}

	public object Resolve(ParameterInfo parameter, object value)
	{
		BuilderContext context = this;
		if (Overrides != null)
		{
			for (int num = Overrides.Length - 1; num >= 0; num--)
			{
				ResolverOverride resolverOverride = Overrides[num];
				if (resolverOverride is IEquatable<ParameterInfo> equatable && equatable.Equals(parameter))
				{
					if (resolverOverride is IResolve resolve)
					{
						return ResolvePlan(ref context, resolve.Resolve);
					}
					ResolveDelegate<BuilderContext> resolver = resolverOverride.GetResolver<BuilderContext>(parameter.ParameterType);
					if (resolver != null)
					{
						return ResolvePlan(ref context, resolver);
					}
				}
			}
		}
		if (value != null)
		{
			if (value is ParameterInfo parameterInfo && parameterInfo == parameter)
			{
				return Resolve(parameter.ParameterType, null);
			}
			if (value is ResolveDelegate<BuilderContext> resolveDelegate)
			{
				return resolveDelegate(ref context);
			}
		}
		return value;
	}

	public object Resolve(PropertyInfo property, object value)
	{
		BuilderContext context = this;
		if (Overrides != null)
		{
			for (int num = Overrides.Length - 1; num >= 0; num--)
			{
				ResolverOverride resolverOverride = Overrides[num];
				if (resolverOverride is IEquatable<PropertyInfo> equatable && equatable.Equals(property))
				{
					if (resolverOverride is IResolve resolve)
					{
						return ResolvePlan(ref context, resolve.Resolve);
					}
					ResolveDelegate<BuilderContext> resolver = resolverOverride.GetResolver<BuilderContext>(property.PropertyType);
					if (resolver != null)
					{
						return ResolvePlan(ref context, resolver);
					}
				}
			}
		}
		if (value != null)
		{
			if (value is PropertyInfo propertyInfo)
			{
				PropertyInfo propertyInfo2 = propertyInfo;
				if ((object)propertyInfo2 == property)
				{
					return Resolve(propertyInfo2.PropertyType, null);
				}
			}
			if (value is DependencyAttribute dependencyAttribute)
			{
				DependencyAttribute dependencyAttribute2 = dependencyAttribute;
				return Resolve(property.PropertyType, dependencyAttribute2.Name);
			}
			if (value is OptionalDependencyAttribute optionalDependencyAttribute)
			{
				OptionalDependencyAttribute optionalDependencyAttribute2 = optionalDependencyAttribute;
				try
				{
					return Resolve(property.PropertyType, optionalDependencyAttribute2.Name);
				}
				catch (Exception ex) when (!(ex.InnerException is CircularDependencyException))
				{
					return null;
				}
			}
			if (value is ResolveDelegate<BuilderContext> resolveDelegate)
			{
				return resolveDelegate(ref context);
			}
		}
		return value;
	}

	public object Resolve(FieldInfo field, object value)
	{
		BuilderContext context = this;
		if (Overrides != null)
		{
			for (int num = Overrides.Length - 1; num >= 0; num--)
			{
				ResolverOverride resolverOverride = Overrides[num];
				if (resolverOverride is IEquatable<FieldInfo> equatable && equatable.Equals(field))
				{
					if (resolverOverride is IResolve resolve)
					{
						return ResolvePlan(ref context, resolve.Resolve);
					}
					ResolveDelegate<BuilderContext> resolver = resolverOverride.GetResolver<BuilderContext>(field.FieldType);
					if (resolver != null)
					{
						return ResolvePlan(ref context, resolver);
					}
				}
			}
		}
		if (value != null)
		{
			if (value is FieldInfo fieldInfo)
			{
				FieldInfo fieldInfo2 = fieldInfo;
				if ((object)fieldInfo2 == field)
				{
					return Resolve(fieldInfo2.FieldType, null);
				}
			}
			if (value is DependencyAttribute dependencyAttribute)
			{
				DependencyAttribute dependencyAttribute2 = dependencyAttribute;
				return Resolve(field.FieldType, dependencyAttribute2.Name);
			}
			if (value is OptionalDependencyAttribute optionalDependencyAttribute)
			{
				OptionalDependencyAttribute optionalDependencyAttribute2 = optionalDependencyAttribute;
				try
				{
					return Resolve(field.FieldType, optionalDependencyAttribute2.Name);
				}
				catch (Exception ex) when (!(ex.InnerException is CircularDependencyException))
				{
					return null;
				}
			}
			if (value is ResolveDelegate<BuilderContext> resolveDelegate)
			{
				return resolveDelegate(ref context);
			}
		}
		return value;
	}
}
