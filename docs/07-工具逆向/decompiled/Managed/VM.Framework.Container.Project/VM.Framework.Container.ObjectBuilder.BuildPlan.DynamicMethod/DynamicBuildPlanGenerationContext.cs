using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container.ObjectBuilder.BuildPlan.DynamicMethod;

public class DynamicBuildPlanGenerationContext
{
	private readonly Queue<Expression> _buildPlanExpressions;

	public Type TypeToBuild { get; }

	public DynamicBuildPlanGenerationContext(Type typeToBuild)
	{
		TypeToBuild = typeToBuild;
		_buildPlanExpressions = new Queue<Expression>();
	}

	public void AddToBuildPlan(Expression expression)
	{
		_buildPlanExpressions.Enqueue(expression);
	}

	internal ResolveDelegate<BuilderContext> GetBuildMethod()
	{
		Expression<ResolveDelegate<BuilderContext>> expression = Expression.Lambda<ResolveDelegate<BuilderContext>>(Expression.Block(_buildPlanExpressions.Concat(new MemberExpression[1] { BuilderContextExpression.Existing })), new ParameterExpression[1] { IResolveContextExpression<BuilderContext>.Context });
		ResolveDelegate<BuilderContext> planDelegate = expression.Compile();
		return delegate(ref BuilderContext context)
		{
			try
			{
				context.Existing = planDelegate(ref context);
			}
			catch (TargetInvocationException ex)
			{
				if (ex.InnerException != null)
				{
					throw ex.InnerException;
				}
				throw;
			}
			return context.Existing;
		};
	}
}
