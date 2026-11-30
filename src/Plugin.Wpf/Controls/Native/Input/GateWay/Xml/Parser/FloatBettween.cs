using System;
using System.Collections.Generic;
using SunEyeVision.SourceCommon.GateWay.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class FloatBettween : NameValueItem, ISubChild
{
	public double MinValue;

	public double MaxValue;

	public double CurValue;

	public double DefaultValue;

	public double IncValue = 1.0;

	public int DecimalDigits = 2;

	public List<object> Floats;

	public List<object> FloatsA
	{
		get
		{
			return Floats;
		}
		set
		{
			if (Floats != value)
			{
				Floats = value;
			}
			OnPropertyChanged("FloatsA");
		}
	}

	public double CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
			OnPropertyChanged("CurValueA");
		}
	}

	public double DefaultValueA
	{
		get
		{
			return DefaultValue;
		}
		set
		{
			DefaultValue = value;
		}
	}

	public double MinValueA
	{
		get
		{
			return MinValue;
		}
		set
		{
			MinValue = value;
		}
	}

	public double MaxValueA
	{
		get
		{
			return MaxValue;
		}
		set
		{
			MaxValue = value;
		}
	}

	public double IncValueA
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

	public int DecimalDigitsA
	{
		get
		{
			return DecimalDigits;
		}
		set
		{
			DecimalDigits = value;
			OnPropertyChanged("DecimalDigitsA");
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA.ToString();
		}
		set
		{
			CurValueA = int.Parse(value);
		}
	}

	public IList<object> SubChildren => Floats;

	public override int SetParamUnit()
	{
		NameValueItem nameValueItem = null;
		MyItemState = ItemState.Normal;
		if (Floats != null && Floats.Count > 1)
		{
			for (int i = 0; i < 2; i++)
			{
				if (Floats[i] is NameValueItem nameValueItem2)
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
		if (Floats != null && Floats.Count > 1)
		{
			for (int i = 0; i < 2; i++)
			{
				if (Floats[i] is NameValueItem nameValueItem2)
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
