using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Builder;

public class BuilderContextExpression : IResolveContextExpression<BuilderContext>
{
	public static readonly MethodInfo ResolvePropertyMethod;

	public static readonly MethodInfo ResolveFieldMethod;

	public static readonly MethodInfo ResolveParameterMethod;

	public static readonly MethodInfo SetMethod;

	public static readonly MemberExpression Existing;

	static BuilderContextExpression()
	{
		ResolvePropertyMethod = typeof(BuilderContext).GetTypeInfo().GetDeclaredMethods("Resolve").First((MethodInfo m) =>
		{
			ParameterInfo[] parameters = m.GetParameters();
			return parameters.Length != 0 && typeof(PropertyInfo) == parameters[0].ParameterType;
		});
		ResolveFieldMethod = typeof(BuilderContext).GetTypeInfo().GetDeclaredMethods("Resolve").First((MethodInfo m) =>
		{
			ParameterInfo[] parameters = m.GetParameters();
			return parameters.Length != 0 && typeof(FieldInfo) == parameters[0].ParameterType;
		});
		ResolveParameterMethod = typeof(BuilderContext).GetTypeInfo().GetDeclaredMethods("Resolve").First((MethodInfo m) =>
		{
			ParameterInfo[] parameters = m.GetParameters();
			return parameters.Length != 0 && typeof(ParameterInfo) == parameters[0].ParameterType;
		});
		SetMethod = typeof(BuilderContext).GetTypeInfo().GetDeclaredMethods("Set").First((MethodInfo m) => 2 == m.GetParameters().Length);
		TypeInfo typeInfo = typeof(BuilderContext).GetTypeInfo();
		Existing = Expression.MakeMemberAccess(IResolveContextExpression<BuilderContext>.Context, typeInfo.GetDeclaredProperty("Existing"));
	}
}
