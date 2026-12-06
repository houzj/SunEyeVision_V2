using System.Reflection;

namespace SunEyeVision.PropertyGrid.Tools.Helper;

public class ReflectionHelper
{
	public static object GetPropertyValue(object objSource, string strPropertyName)
	{
		if (objSource == null)
		{
			return null;
		}
		PropertyInfo property = objSource.GetType().GetProperty(strPropertyName);
		if (property != null)
		{
			return property.GetValue(objSource);
		}
		return null;
	}

	public static void SetPropertyValue(object objSource, string strPropertyName, object value)
	{
		if (objSource != null)
		{
			PropertyInfo property = objSource.GetType().GetProperty(strPropertyName);
			if (property != null)
			{
				property.SetValue(objSource, value);
			}
		}
	}
}
