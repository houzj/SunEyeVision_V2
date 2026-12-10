using System;
using System.ComponentModel;

namespace SunEyeVision.CodeBuild;

public static class GenericConverter
{
	public static T FromString<T>(string v, T defaultValue)
	{
		if (string.IsNullOrEmpty(v))
		{
			return defaultValue;
		}
		if (typeof(T) == typeof(string))
		{
			return (T)(object)v;
		}
		try
		{
			return (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFromInvariantString(v);
		}
		catch (Exception)
		{
			return defaultValue;
		}
	}
}
