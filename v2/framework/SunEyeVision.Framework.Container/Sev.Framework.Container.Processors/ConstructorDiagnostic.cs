using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Processors;

public class ConstructorDiagnostic : ConstructorProcessor
{
	private const string CannotConstructAbstractClass = "The current type, {0}, is an abstract class and cannot be constructed. Are you missing a type mapping?";

	private const string CannotConstructDelegate = "The current type, {0}, is delegate and cannot be constructed. Unity only supports resolving Func&lt;T&gt; and Func&lt;IEnumerable&lt;T&gt;&gt; by default.";

	private const string CannotConstructInterface = "The current type, {0}, is an interface and cannot be constructed. Are you missing a type mapping?";

	private const string TypeIsNotConstructable = "The type {0} cannot be constructed. You must configure the container to supply this value.";

	private static readonly Expression[] CannotConstructInterfaceExpr;

	private static readonly Expression[] CannotConstructAbstractClassExpr;

	private static readonly Expression[] CannotConstructDelegateExpr;

	private static readonly Expression[] TypeIsNotConstructableExpr;

	public ConstructorDiagnostic(IPolicySet policySet, UnityContainer container)
		: base(policySet, container)
	{
	}

	public override IEnumerable<object> Select(Type type, IPolicySet registration)
	{
		List<InjectionMember> list = new List<InjectionMember>();
		if (((InternalRegistration)registration).InjectionMembers != null)
		{
			InjectionMember[] injectionMembers = ((InternalRegistration)registration).InjectionMembers;
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				if (injectionMember is InjectionMember<ConstructorInfo, object[]>)
				{
					list.Add(injectionMember);
				}
			}
		}
		switch (list.Count)
		{
		case 1:
			return list.ToArray();
		default:
			return new InvalidOperationException[1]
			{
				new InvalidOperationException($"Multiple Injection Constructors are registered for Type {type.FullName}", new InvalidRegistrationException())
			};
		case 0:
		{
			ConstructorInfo[] array = DeclaredMembers(type)?.ToArray();
			if (1 >= array.Length)
			{
				return array;
			}
			HashSet<ConstructorInfo> hashSet = new HashSet<ConstructorInfo>();
			ConstructorInfo[] array2 = array;
			foreach (ConstructorInfo constructorInfo in array2)
			{
				for (int j = 0; j < AttributeFactories.Length; j++)
				{
					if (constructorInfo.IsDefined(AttributeFactories[j].Type))
					{
						hashSet.Add(constructorInfo);
					}
				}
			}
			return hashSet.Count switch
			{
				1 => (IEnumerable<object>)hashSet.ToArray(), 
				0 => new object[1] { SelectMethod(type, array) }, 
				_ => new InvalidOperationException[1]
				{
					new InvalidOperationException($"Multiple Constructors are annotated for injection on Type {type.FullName}", new InvalidRegistrationException())
				}, 
			};
		}
		}
	}

	protected override object SmartSelector(Type type, ConstructorInfo[] constructors)
	{
		Array.Sort(constructors, (ConstructorInfo a, ConstructorInfo b) =>
		{
			int num3 = b.GetParameters().Length.CompareTo(a.GetParameters().Length);
			return (num3 == 0) ? b.GetParameters().Sum((ParameterInfo p) => p.ParameterType.IsInterface ? 1 : 0).CompareTo(a.GetParameters().Sum((ParameterInfo p) => p.ParameterType.IsInterface ? 1 : 0)) : num3;
		});
		int num = 0;
		ConstructorInfo constructorInfo = null;
		foreach (ConstructorInfo constructorInfo2 in constructors)
		{
			ParameterInfo[] parameters = constructorInfo2.GetParameters();
			if (null != constructorInfo && num > parameters.Length)
			{
				return constructorInfo;
			}
			num = parameters.Length;
			if (parameters.All((ParameterInfo p) => p.HasDefaultValue || CanResolve(p)))
			{
				if (!(constructorInfo == null))
				{
					return new InvalidOperationException(string.Format("Ambiguous constructor: Failed to choose between {0}{1} and {2}{3}", type.Name, Regex.Match(constructorInfo.ToString(), "\\((.*?)\\)"), type.Name, Regex.Match(constructorInfo2.ToString(), "\\((.*?)\\)")), new InvalidRegistrationException());
				}
				constructorInfo = constructorInfo2;
			}
		}
		if (constructorInfo == null)
		{
			return new InvalidOperationException($"Failed to select a constructor for {type.FullName}", new InvalidRegistrationException());
		}
		return constructorInfo;
	}

	public override IEnumerable<Expression> GetExpressions(Type type, IPolicySet registration)
	{
		if (type.IsInterface)
		{
			return CannotConstructInterfaceExpr;
		}
		if (type.IsAbstract)
		{
			return CannotConstructAbstractClassExpr;
		}
		if (type.IsSubclassOf(typeof(Delegate)))
		{
			return CannotConstructDelegateExpr;
		}
		if (type == typeof(string))
		{
			return TypeIsNotConstructableExpr;
		}
		return base.GetExpressions(type, registration);
	}

	protected override Expression GetResolverExpression(ConstructorInfo info, object resolvers)
	{
		ParameterExpression parameterExpression = Expression.Variable(typeof(Exception));
		MemberExpression instance = Expression.MakeMemberAccess(parameterExpression, MemberProcessor.DataProperty);
		ParameterExpression parameterExpression2 = Expression.Variable(info.DeclaringType ?? throw new ArgumentNullException("info"));
		Expression expression = (info.GetParameters().Any((ParameterInfo pi) => pi.ParameterType.IsByRef) ? ((Expression)Expression.Throw(Expression.New(ConstructorProcessor.InvalidOperationExceptionCtor, Expression.Constant(CreateErrorMessage("The constructor {1} selected for type {0} has ref or out parameters. Such parameters are not supported for constructor injection.", info.DeclaringType, info)), MemberProcessor.InvalidRegistrationExpression))) : ((Expression)Expression.Block(new ParameterExpression[1] { parameterExpression2 }, Expression.Assign(parameterExpression2, Expression.New(info, CreateDiagnosticParameterExpressions(info.GetParameters(), resolvers))), Expression.Assign(BuilderContextExpression.Existing, Expression.Convert(parameterExpression2, typeof(object))))));
		BlockExpression body = Expression.Block(expression.Type, Expression.Call(instance, MemberProcessor.AddMethod, Expression.Convert(MemberProcessor.NewGuid, typeof(object)), Expression.Constant(info, typeof(object))), Expression.Rethrow(expression.Type));
		return Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.TryCatch(expression, Expression.Catch(parameterExpression, body)));
		static string CreateErrorMessage(string format, Type type, MethodBase constructor)
		{
			IEnumerable<string> values = from parameter in constructor.GetParameters()
				select $"{parameter.ParameterType.FullName} {parameter.Name}";
			return string.Format(format, type.FullName, string.Join(", ", values));
		}
	}

	public override ResolveDelegate<BuilderContext> GetResolver(Type type, IPolicySet registration, ResolveDelegate<BuilderContext> seed)
	{
		if (type.IsInterface)
		{
			return delegate(ref BuilderContext c)
			{
				if (c.Existing == null)
				{
					throw new InvalidOperationException($"The current type, {c.Type}, is an interface and cannot be constructed. Are you missing a type mapping?", new InvalidRegistrationException());
				}
				return c.Existing;
			};
		}
		if (type.IsAbstract)
		{
			return delegate(ref BuilderContext c)
			{
				if (c.Existing == null)
				{
					throw new InvalidOperationException($"The current type, {c.Type}, is an abstract class and cannot be constructed. Are you missing a type mapping?", new InvalidRegistrationException());
				}
				return c.Existing;
			};
		}
		if (type.IsSubclassOf(typeof(Delegate)))
		{
			return delegate(ref BuilderContext c)
			{
				if (c.Existing == null)
				{
					throw new InvalidOperationException($"The current type, {c.Type}, is delegate and cannot be constructed. Unity only supports resolving Func&lt;T&gt; and Func&lt;IEnumerable&lt;T&gt;&gt; by default.", new InvalidRegistrationException());
				}
				return c.Existing;
			};
		}
		if (type == typeof(string))
		{
			return delegate(ref BuilderContext c)
			{
				if (c.Existing == null)
				{
					throw new InvalidOperationException($"The type {c.Type} cannot be constructed. You must configure the container to supply this value.", new InvalidRegistrationException());
				}
				return c.Existing;
			};
		}
		return base.GetResolver(type, registration, seed);
	}

	protected override ResolveDelegate<BuilderContext> GetResolverDelegate(ConstructorInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateDiagnosticParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				try
				{
					object[] array = new object[parameterResolvers.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = parameterResolvers[i](ref c);
					}
					c.Existing = info.Invoke(array);
				}
				catch (Exception ex)
				{
					ex.Data.Add(Guid.NewGuid(), info);
					throw;
				}
			}
			return c.Existing;
		};
	}

	protected override ResolveDelegate<BuilderContext> GetPerResolveDelegate(ConstructorInfo info, object resolvers)
	{
		ResolveDelegate<BuilderContext>[] parameterResolvers = CreateDiagnosticParameterResolvers(info.GetParameters(), resolvers).ToArray();
		return delegate(ref BuilderContext c)
		{
			if (c.Existing == null)
			{
				try
				{
					object[] array = new object[parameterResolvers.Length];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = parameterResolvers[i](ref c);
					}
					c.Existing = info.Invoke(array);
				}
				catch (Exception ex)
				{
					ex.Data.Add(Guid.NewGuid(), info);
					throw;
				}
				c.Set(typeof(LifetimeManager), new InternalPerResolveLifetimeManager(c.Existing));
			}
			return c.Existing;
		};
	}

	static ConstructorDiagnostic()
	{
		Expression[] cannotConstructInterfaceExpr = new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.New(ConstructorProcessor.InvalidOperationExceptionCtor, Expression.Call(MemberProcessor.StringFormat, Expression.Constant("The current type, {0}, is an interface and cannot be constructed. Are you missing a type mapping?"), IResolveContextExpression<BuilderContext>.Type), MemberProcessor.InvalidRegistrationExpression))) };
		CannotConstructInterfaceExpr = cannotConstructInterfaceExpr;
		cannotConstructInterfaceExpr = new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.New(ConstructorProcessor.InvalidOperationExceptionCtor, Expression.Call(MemberProcessor.StringFormat, Expression.Constant("The current type, {0}, is an abstract class and cannot be constructed. Are you missing a type mapping?"), IResolveContextExpression<BuilderContext>.Type), MemberProcessor.InvalidRegistrationExpression))) };
		CannotConstructAbstractClassExpr = cannotConstructInterfaceExpr;
		cannotConstructInterfaceExpr = new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.New(ConstructorProcessor.InvalidOperationExceptionCtor, Expression.Call(MemberProcessor.StringFormat, Expression.Constant("The current type, {0}, is delegate and cannot be constructed. Unity only supports resolving Func&lt;T&gt; and Func&lt;IEnumerable&lt;T&gt;&gt; by default."), IResolveContextExpression<BuilderContext>.Type), MemberProcessor.InvalidRegistrationExpression))) };
		CannotConstructDelegateExpr = cannotConstructInterfaceExpr;
		cannotConstructInterfaceExpr = new ConditionalExpression[1] { Expression.IfThen(Expression.Equal(Expression.Constant(null), BuilderContextExpression.Existing), Expression.Throw(Expression.New(ConstructorProcessor.InvalidOperationExceptionCtor, Expression.Call(MemberProcessor.StringFormat, Expression.Constant("The type {0} cannot be constructed. You must configure the container to supply this value."), IResolveContextExpression<BuilderContext>.Type), MemberProcessor.InvalidRegistrationExpression))) };
		TypeIsNotConstructableExpr = cannotConstructInterfaceExpr;
	}
}
