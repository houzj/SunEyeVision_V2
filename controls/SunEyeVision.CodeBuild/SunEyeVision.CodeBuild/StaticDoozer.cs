using System;
using System.Reflection;

namespace SunEyeVision.CodeBuild;

public class StaticDoozer : IDoozer
{
	public bool HandleConditions => false;

	public object BuildItem(BuildItemArgs args)
	{
		Codon codon = args.Codon;
		Type type = Type.GetType("SunEyeVision.CodeBuild.TargetFramework");
		if (type == null)
		{
			return null;
		}
		string text = codon.Properties["member"];
		FieldInfo field = type.GetField(text);
		if (field != null)
		{
			return field.GetValue(null);
		}
		PropertyInfo property = type.GetProperty(text);
		if (property != null)
		{
			return property.GetValue(null);
		}
		throw new MissingFieldException("Field or property '" + text + "' not found in type " + type.FullName);
	}
}
