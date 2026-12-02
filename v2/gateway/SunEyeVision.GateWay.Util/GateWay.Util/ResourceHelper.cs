using System.Windows;

namespace SunEyeVision.GateWay.Util;

public static class ResourceHelper
{
	public static string FindResoure(string key)
	{
		if (key == null)
		{
			return "";
		}
		string result = key;
		if (Application.Current == null)
		{
			return result;
		}
		object obj = Application.Current.TryFindResource(key);
		if (obj != null)
		{
			result = obj.ToString();
		}
		return result;
	}
}
