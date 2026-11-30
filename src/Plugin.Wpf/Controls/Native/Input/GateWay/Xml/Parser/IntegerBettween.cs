using System;
using System.Collections.Generic;
using SunEyeVision.SourceCommon.GateWay.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class IntegerBettween : NameValueItem, ISubChild
{
	public int MinValue;

	public int MaxValue;

	public int IncValue = 1;

	public int MaxInterValue;

	public List<object> Integers;

	public List<object> IntegersA
	{
		get
		{
			return Integers;
		}
		set
		{
			if (Integers != value)
			{
				Integers = value;
			}
			OnPropertyChanged("IntegersA");
		}
	}

	public int MinValueA
	{
		get
		{
			return MinValue;
		}
		set
		{
			MinValue = value;
			OnPropertyChanged("MinValueA");
		}
	}

	public int MaxValueA
	{
		get
		{
			return MaxValue;
		}
		set
		{
			MaxValue = value;
			OnPropertyChanged("MaxValueA");
		}
	}

	public int IncValueA
	{
		get
		{
			return IncValue;
		}
		set
		{
			IncValue = value;
			OnPropertyChanged("IncValueA");
		}
	}

	public int MaxInterValueA
	{
		get
		{
			return MaxInterValue;
		}
		set
		{
			MaxInterValue = value;
			OnPropertyChanged("MaxInterValueA");
		}
	}

	public IList<object> SubChildren => Integers;

	public override int SetParamUnit()
	{
		NameValueItem nameValueItem = null;
		MyItemState = ItemState.Normal;
		if (Integers != null && Integers.Count > 1)
		{
			for (int i = 0; i < 2; i++)
			{
				if (Integers[i] is NameValueItem nameValueItem2)
				{
					int num = nameValueItem2.SetParamUnit();
					if (num == -1)
					{
						SetChildState(nameValueItem2.MyItemState);
						return num;
					}
				}
			}
		}
		return 0;
	}

	private void SetChildState(ItemState itemState)
	{
		if (itemState != ItemState.Normal)
		{
			MyItemState = itemState;
		}
	}

	public override int GetParamUnit()
	{
		NameValueItem nameValueItem = null;
		if (Integers != null && Integers.Count > 1)
		{
			for (int i = 0; i < 2; i++)
			{
				if (Integers[i] is NameValueItem nameValueItem2)
				{
					int paramUnit = nameValueItem2.GetParamUnit();
					if (paramUnit == -1)
					{
						SetChildState(nameValueItem2.MyItemState);
						return paramUnit;
					}
				}
			}
		}
		return 0;
	}

	public NameValueItem GetChildByName(string name)
	{
		throw new NotImplementedException();
	}
}
