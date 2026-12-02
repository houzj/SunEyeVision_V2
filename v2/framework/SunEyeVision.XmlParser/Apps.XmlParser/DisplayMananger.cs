using System.Collections.Generic;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser;

public class DisplayMananger
{
	public static List<object> GetDisplayShape(SevModule module, string path)
	{
		List<object> list = new List<object>();
		ParamRoot paramRoot = new ParamRoot(path)
		{
			Owner = module
		};
		IList<object> displayList = paramRoot.GetDisplayList();
		foreach (Object item in displayList)
		{
			object value = item.GetValue(uint.MaxValue);
			if (value is List<object> collection)
			{
				list.AddRange(collection);
			}
			else
			{
				list.Add(value);
			}
		}
		return list;
	}
}
