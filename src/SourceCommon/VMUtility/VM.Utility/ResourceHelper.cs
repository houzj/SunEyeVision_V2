using System.Windows;

namespace SunEyeVision.SourceCommon.VMUtility;

public static class ResourceHelper
{
	public static string FindResoure(string key)
	{
		if (key == null)
		{
			return "";
		}
		if (Application.Current != null)
		{
			try
			{
				foreach (ResourceDictionary mergedDictionary in Application.Current.Resources.MergedDictionaries)
				{
					if (mergedDictionary.Contains(key))
					{
						return (string)mergedDictionary[key];
					}
				}
				return key;
			}
			catch
			{
				return key;
			}
		}
		return key;
	}

	public static string FindResoure(string key, string strDefaultValue)
	{
		if (key == null)
		{
			return strDefaultValue;
		}
		if (Application.Current == null)
		{
			return strDefaultValue;
		}
		try
		{
			foreach (ResourceDictionary mergedDictionary in Application.Current.Resources.MergedDictionaries)
			{
				if (mergedDictionary.Contains(key))
				{
					return (string)mergedDictionary[key];
				}
			}
			return strDefaultValue;
		}
		catch
		{
			return strDefaultValue;
		}
	}
}
