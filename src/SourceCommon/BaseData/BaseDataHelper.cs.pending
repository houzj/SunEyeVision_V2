using System.Reflection;

namespace SunEyeVision.SourceCommon.BaseData;

public static class BaseDataHelper
{
	public static object GetPropertyValueByName(this object obj, string Name)
	{
		PropertyInfo[] properties = obj.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.Name == Name)
			{
				return propertyInfo.GetValue(obj, null);
			}
		}
		return null;
	}

	public static void SetPropertyValueByName(this object obj, string Name, object value)
	{
		PropertyInfo[] properties = obj.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.Name == Name)
			{
				propertyInfo.SetValue(obj, value);
				break;
			}
		}
	}
}
