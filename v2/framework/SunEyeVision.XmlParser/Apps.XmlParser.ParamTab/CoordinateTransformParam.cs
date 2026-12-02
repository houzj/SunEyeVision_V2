using System;
using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

public class CoordinateTransformParam : NameValueItem, ISubChild, ISubInfoCollection
{
	public List<object> Items;

	public List<object> ItemsA
	{
		get
		{
			return Items;
		}
		set
		{
			if (Items != value)
			{
				Items = value;
			}
			OnPropertyChanged("ItemsA");
		}
	}

	public IList<object> SubChildren => Items;

	public NameValueItem GetChildByName(string name)
	{
		throw new NotImplementedException();
	}
}
