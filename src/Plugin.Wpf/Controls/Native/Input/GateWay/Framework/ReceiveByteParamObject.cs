using System.Collections.Generic;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveByteParamObject : ParamObject
{
	private int _orderType = 1;

	private IntegerBettween _byteStartEndValue;

	public List<EnumEntry> OrderTypes => new List<EnumEntry>
	{
		new EnumEntry
		{
			DisplayNameA = "ABCD",
			ValueA = 1
		},
		new EnumEntry
		{
			DisplayNameA = "BADC",
			ValueA = 2
		},
		new EnumEntry
		{
			DisplayNameA = "DCBA",
			ValueA = 3
		},
		new EnumEntry
		{
			DisplayNameA = "CDAB",
			ValueA = 4
		}
	};

	public int OrderTypeA
	{
		get
		{
			return _orderType;
		}
		set
		{
			if (value != _orderType)
			{
				_orderType = value;
				ValueChangeExecute();
				OnPropertyChanged("OrderTypeA");
			}
		}
	}

	public IntegerBettween ByteStartEndValue
	{
		get
		{
			if (_byteStartEndValue == null)
			{
				_byteStartEndValue = new IntegerBettween
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_StringLength"),
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					MaxInterValueA = 510,
					MinValueA = StartInterMinMax.MinValue,
					MaxValueA = StartInterMinMax.MaxValue,
					IncValueA = 1
				};
				_byteStartEndValue.Integers = new List<object>();
				Integer integer = new Integer
				{
					MinValueA = EndInterMinMax.MinValue,
					MaxValueA = EndInterMinMax.MaxValue,
					CurValueA = 0,
					IncValueA = 1
				};
				integer.OnCurValueChanged += Params_OnCurValueChanged;
				_byteStartEndValue.IntegersA.Add(integer);
				Integer integer2 = new Integer
				{
					MinValueA = -999999999,
					MaxValueA = 999999999,
					CurValueA = 1,
					IncValueA = 1
				};
				integer2.OnCurValueChanged += Params_OnCurValueChanged;
				_byteStartEndValue.IntegersA.Add(integer2);
			}
			return _byteStartEndValue;
		}
	}

	public override void ChangeCompareType()
	{
		if (ValueTypeA == "int")
		{
			CompareStrValueTypes = new List<EnumEntry>
			{
				new EnumEntry
				{
					DisplayNameA = "Lang_NotCompare",
					ValueA = 0
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_Equal",
					ValueA = 1
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_NotEqual",
					ValueA = 2
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_UpTrigger",
					ValueA = 3
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_DownTrigger",
					ValueA = 4
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_ChangeTo",
					ValueA = 5
				}
			};
		}
		else
		{
			CompareStrValueTypes = new List<EnumEntry>
			{
				new EnumEntry
				{
					DisplayNameA = "Lang_NotCompare",
					ValueA = 0
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_Equal",
					ValueA = 1
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_NotEqual",
					ValueA = 2
				},
				new EnumEntry
				{
					DisplayNameA = "Lang_ChangeTo",
					ValueA = 5
				}
			};
			_ = CompareTypeA;
			_ = 3;
		}
		OnPropertyChanged("CompareTypeA");
	}

	public int[] GetByteMinMaxInt()
	{
		return new int[2]
		{
			(ByteStartEndValue.Integers[0] as Integer).CurValueA,
			(ByteStartEndValue.Integers[1] as Integer).CurValueA
		};
	}
}
