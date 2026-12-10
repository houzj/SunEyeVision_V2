using System;
using System.Reflection;

namespace SunEyeVision.CodeBuild;

public sealed class PropertyObjectTagProvider : IStringTagProvider
{
	private readonly object obj;

	public PropertyObjectTagProvider(object obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		this.obj = obj;
	}

	public string ProvideString(string tag, StringTagPair[] customTags)
	{
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(tag);
		if (property != null)
		{
			return property.GetValue(obj, null).ToString();
		}
		FieldInfo field = type.GetField(tag);
		if (field != null)
		{
			return field.GetValue(obj).ToString();
		}
		return null;
	}
}
