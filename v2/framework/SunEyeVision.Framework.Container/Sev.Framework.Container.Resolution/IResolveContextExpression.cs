using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Resolution;

public class IResolveContextExpression<TContext> where TContext : IResolveContext
{
	public static readonly MethodInfo ResolveMethod;

	public static readonly ParameterExpression Context;

	public static readonly MemberExpression Type;

	public static readonly MemberExpression Name;

	public static readonly MemberExpression Container;

	static IResolveContextExpression()
	{
		ResolveMethod = typeof(IResolveContext).GetTypeInfo().GetDeclaredMethods("Resolve").First();
		TypeInfo typeInfo = typeof(TContext).GetTypeInfo();
		Context = Expression.Parameter(typeof(ResolveDelegate<TContext>).GetTypeInfo().GetDeclaredMethod("Invoke").GetParameters()[0].ParameterType, "context");
		Type = Expression.MakeMemberAccess(Context, typeInfo.GetDeclaredProperty("Type"));
		Name = Expression.MakeMemberAccess(Context, typeInfo.GetDeclaredProperty("Name"));
		Container = Expression.MakeMemberAccess(Context, typeInfo.GetDeclaredProperty("Container"));
	}
}
