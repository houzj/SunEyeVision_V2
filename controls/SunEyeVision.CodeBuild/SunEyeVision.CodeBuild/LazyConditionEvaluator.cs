using System;
using SunEyeVision.CodeBuild.Define;

namespace SunEyeVision.CodeBuild;

internal sealed class LazyConditionEvaluator
{
	private AddIn addIn;

	private string name;

	private string className;

	public string Name => name;

	public LazyConditionEvaluator(AddIn addIn, Properties properties)
	{
		if (addIn == null)
		{
			throw new ArgumentNullException("addIn");
		}
		this.addIn = addIn;
		name = properties["name"];
		className = properties["class"];
	}

	public override string ToString()
	{
		return $"[LazyLoadConditionEvaluator: className = {className}, name = {name}]";
	}
}
