using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class ConstructorProcessor : ParametersProcessor<ConstructorInfo>
{
	protected static readonly ConstructorInfo InvalidOperationExceptionCtor = typeof(InvalidOperationException).GetTypeInfo().DeclaredConstructors.First((ConstructorInfo c) =>
	{
		ParameterInfo[] parameters = c.GetParameters();
		return 2 == parameters.Length && typeof(string) == parameters[0].ParameterType && typeof(Exception) == parameters[1].ParameterType;
	});

	private static readonly ConstructorInfo PerResolveInfo = typeof(InternalPerResolveLifetimeManager).GetTypeInfo().DeclaredConstructors.First();

	protected static readonly Expression SetPerBuildSingletonExpr = Expression.Call(IResolveContextExpression<BuilderContext>.Context, BuilderContextExpression.SetMethod, Expression.Constant(typeof(LifetimeManager), typeof(Type)), Expression.New(PerResolveInfo, BuilderContextExpression.Existing));

	protected static readonly Expression[] NoConstructorExpr;

	public Func<Type, ConstructorInfo[], object> SelectMethod { get; set; }

	public override IEnumerable<Expression> GetExpressions(Type type, IPolicySet registration)
	{
		object obj = GetPolicy<ISelect<ConstructorInfo>>(registration).Select(type, registration).FirstOrDefault();
		object[] array = null;
		ConstructorInfo constructorInfo = null;
		object obj2 = obj;
		if (obj2 != null)
		{
			if (!(obj2 is ConstructorInfo constructorInfo2))
			{
				if (!(obj2 is MethodBase<ConstructorInfo> methodBase))
				{
					if (obj2 is Exception ex)
					{
						Exception value = ex;
						return new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.Constant(value))) };
					}
					goto IL_00a1;
				}
				constructorInfo = methodBase.MemberInfo(type);
				array = methodBase.Data;
				CreateParameterExpressions(constructorInfo.GetParameters(), array);
			}
			else
			{
				constructorInfo = constructorInfo2;
				CreateParameterExpressions(constructorInfo.GetParameters());
			}
			if (((LifetimeManager)registration.Get(typeof(LifetimeManager))) is PerResolveLifetimeManager)
			{
				return new Expression[2]
				{
					GetResolverExpression(constructorInfo, array),
					SetPerBuildSingletonExpr
				};
			}
			return new Expression[1] { GetResolverExpression(constructorInfo, array) };
		}
		goto IL_00a1;
		IL_00a1:
		return NoConstructorExpr;
	}

	protected override Expression GetResolverExpression(ConstructorInfo info, object resolvers)
	{
		try
		{
			ParameterExpression parameterExpression = Expression.Variable(info.DeclaringType);
			IEnumerable<Expression> arguments = CreateParameterExpressions(info.GetParameters(), resolvers);
			return Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Block(new ParameterExpression[1] { parameterExpression }, Expression.Assign(parameterExpression, Expression.New(info, arguments)), Expression.Assign(BuilderContextExpression.Existing, Expression.Convert(parameterExpression, typeof(object)))));
		}
		catch (ArgumentException exception)
		{
			throw new InvalidRegistrationException("Invalid Argument", exception);
		}
	}

	public ConstructorProcessor(IPolicySet policySet, UnityContainer container)
		: base(policySet, typeof(InjectionConstructorAttribute), container)
	{
		SelectMethod = SmartSelector;
	}

	public override IEnumerable<object> Select(Type type, IPolicySet registration)
	{
		if (((InternalRegistration)registration).InjectionMembers != null)
		{
			InjectionMember[] injectionMembers = ((InternalRegistration)registration).InjectionMembers;
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				if (injectionMember is InjectionMember<ConstructorInfo, object[]>)
				{
					return new InjectionMember[1] { injectionMember };
				}
			}
		}
		ConstructorInfo[] array = DeclaredMembers(type)?.ToArray();
		if (1 >= array.Length)
		{
			return array;
		}
		ConstructorInfo[] array2 = array;
		foreach (ConstructorInfo constructorInfo in array2)
		{
			for (int j = 0; j < AttributeFactories.Length; j++)
			{
				if (constructorInfo.IsDefined(AttributeFactories[j].Type))
				{
					return new ConstructorInfo[1] { constructorInfo };
				}
			}
		}
		return new object[1] { SelectMethod(type, array) };
	}

	protected override IEnumerable<ConstructorInfo> DeclaredMembers(Type type)
	{
		return type.GetTypeInfo().DeclaredConstructors.Where((ConstructorInfo ctor) => !ctor.IsFamily && !ctor.IsPrivate && !ctor.IsStatic);
	}

	public object LegacySelector(Type type, ConstructorInfo[] members)
	{
		Array.Sort(members, (ConstructorInfo x, ConstructorInfo y) => x?.GetParameters().Length ?? (-(y?.GetParameters().Length)) ?? 0);
		switch (members.Length)
		{
		case 0:
			return null;
		case 1:
			return members[0];
		default:
		{
			int num = members[0].GetParameters().Length;
			if (members[1].GetParameters().Length == num)
			{
				return new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "The type {0} has multiple constructors of length {1}. Unable to disambiguate.", new object[2]
				{
					type.GetTypeInfo().Name,
					num
				}), new InvalidRegistrationException());
			}
			if (type.IsInterface)
			{
				return new InvalidOperationException($"The type {type.GetTypeInfo().Name} is an interface. Unable to create an interface.", new InvalidRegistrationException());
			}
			if (type.IsAbstract)
			{
				return new InvalidOperationException($"The type {type.GetTypeInfo().Name} is an abstract class. Unable to create an abstract.", new InvalidRegistrationException());
			}
			if (type.IsSubclassOf(typeof(Delegate)))
			{
				return new InvalidOperationException($"The type {type.GetTypeInfo().Name} is a delegate. Unable to create a delegate.", new InvalidRegistrationException());
			}
			if (type == typeof(string))
			{
				return new InvalidOperationException("Unable to create a string", new InvalidRegistrationException());
			}
			return members[0];
		}
		}
	}

	protected virtual object SmartSelector(Type type, ConstructorInfo[] constructors)
	{
		Array.Sort(constructors, (ConstructorInfo a, ConstructorInfo b) =>
		{
			int num2 = b.GetParameters().Length.CompareTo(a.GetParameters().Length);
			return (num2 == 0) ? b.GetParameters().Sum((ParameterInfo p) => p.ParameterType.IsInterface ? 1 : 0).CompareTo(a.GetParameters().Sum((ParameterInfo p) => p.ParameterType.IsInterface ? 1 : 0)) : num2;
		});
		foreach (ConstructorInfo constructorInfo in constructors)
		{
			if (constructorInfo.GetParameters().All((ParameterInfo p) => p.HasDefaultValue || CanResolve(p)))
			{
				return constructorInfo;
			}
		}
		return new InvalidOperationException($"Failed to select a constructor for {type.FullName}", new InvalidRegistrationException());
	}

	public override ResolveDelegate<BuilderContext> GetResolver(Type type, IPolicySet registration, ResolveDelegate<BuilderContext> seed)
	{
		object obj = GetPolicy<ISelect<ConstructorInfo>>(registration).Select(type, registration).FirstOrDefault();
		object[] array = null;
		object obj2 = obj;
		if (obj2 != null)
		{
			ConstructorInfo info;
			if (!(obj2 is ConstructorInfo constructorInfo))
			{
				if (!(obj2 is MethodBase<ConstructorInfo> methodBase))
				{
					if (obj2 is Exception ex)
					{
						Exception ex2 = ex;
						return delegate(ref BuilderContext c)
						{
							if (c.Existing == null)
							{
								throw ex2;
							}
							return c.Existing;
						};
					}
					goto IL_006e;
				}
				info = methodBase.MemberInfo(type);
				array = methodBase.Data;
			}
			else
			{
				info = constructorInfo;
			}
			if (!(((LifetimeManager)registration.Get(typeof(LifetimeManager))) is PerResolveLifetimeManager))
			{
				return GetResolverDelegate(info, array);
			}
			return GetPerResolveDelegate(info, array);
		}
		goto IL_006e;
		IL_006e:
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				throw new InvalidOperationException($"No public constructor is available for type {c.Type}.", new InvalidRegistrationException());
			}
			return c.Existing;
		};
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(ConstructorInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				object[] array = new object[parameterResolvers.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = parameterResolvers[i](ref c);
				}
				c.Existing = info.Invoke(array);
			}
			return c.Existing;
		};
	}

	protected virtual ResolveDelegate<BuilderContext> GetPerResolveDelegate(ConstructorInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				object[] array = new object[parameterResolvers.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = parameterResolvers[i](ref c);
				}
				c.Existing = info.Invoke(array);
				c.Set(typeof(LifetimeManager), new InternalPerResolveLifetimeManager(c.Existing));
			}
			return c.Existing;
		};
	}

	static ConstructorProcessor()
	{
		Expression[] noConstructorExpr = new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.New(InvalidOperationExceptionCtor, Expression.Call(MemberProcessor.StringFormat, Expression.Constant("No public constructor is available for type {0}."), IResolveContextExpression<BuilderContext>.Type), MemberProcessor.InvalidRegistrationExpression))) };
		NoConstructorExpr = noConstructorExpr;
	}
}
