using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ParamObject : NotifyPropertyChangedBaseNode
{
	private const int MaxLength = 32;

	public string OldName;

	private string Name;

	public string ValueType;

	private List<EnumEntry> compareStrValueType;

	private int _compareType;

	private FloatBettween _compareFloatValue;

	public MaxMinVlaue<int> StartInterMinMax = new MaxMinVlaue<int>
	{
		MinValue = -999999999,
		MaxValue = 999999999
	};

	public MaxMinVlaue<int> EndInterMinMax = new MaxMinVlaue<int>
	{
		MinValue = -999999999,
		MaxValue = 999999999
	};

	private IntegerBettween _compareIntValue;

	public Integer _compareIntChangeTo;

	public Float _compareFloatChangeTo;

	public GateWay.XmlParser.ParamTab.String _compareStringChangeTo;

	private GateWay.XmlParser.ParamTab.String _compareStrValue;

	private int _isInputPass = -1;

	public string ParamResult;

	public int index;

	public RelationSelector relationSelector;

	private EventDataItem curEventItem;

	private ICommand _DelParamCommand;

	public bool isInput;

	public string NameA
	{
		get
		{
			return Name;
		}
		set
		{
			if (!(Name != value))
			{
				return;
			}
			OldName = Name;
			if (!CheckName(value))
			{
				return;
			}
			Name = value;
			OnPropertyChanged("NameA");
			if (CurEventDataItem == null)
			{
				return;
			}
			if (IsInput)
			{
				CurEventDataItem.GetSubOutputParamObject(OldName)?.ForEach((ParamObject x) =>
				{
					CurEventDataItem.DeleteRelation(x.NameA);
					CurEventDataItem.AddRelation(x.NameA, Name);
					x.RelationSelectorA.CurValueA = Name;
					x.ParamResultA = "";
				});
			}
			else if (CurEventDataItem.IsExitRelation(Name))
			{
				CurEventDataItem.DeleteRelation(Name);
				CurEventDataItem.AddRelation(Name, RelationSelectorA.CurValueA);
				ParamResultA = "";
			}
			CurEventDataItem.ModifyParams(this, EventParamOperate.ChangeParamName);
			ValueChangeExecute();
		}
	}

	public List<string> SelectValueTypes => new List<string> { "int", "float", "string" };

	public List<string> SelectValueByteTypes => new List<string> { "int", "float", "string", "byte" };

	public List<string> SelectLogicTypes => new List<string> { "&", "|" };

	public string ValueTypeA
	{
		get
		{
			return ValueType;
		}
		set
		{
			if (!(value != ValueType))
			{
				return;
			}
			ValueType = value;
			OnPropertyChanged("ValueTypeA");
			OnPropertyChanged("IsIntType");
			OnPropertyChanged("IsIntTypeAndChange");
			OnPropertyChanged("IsFloatTypeAndChange");
			OnPropertyChanged("IsStringTypeAndChange");
			OnPropertyChanged("IsStringType");
			OnPropertyChanged("IsFloatType");
			ChangeCompareType();
			ParamResultA = "";
			if (CurEventDataItem == null)
			{
				return;
			}
			if (IsInput)
			{
				CurEventDataItem.GetSubOutputParamObject(NameA)?.ForEach((ParamObject x) =>
				{
					x.RelationSelectorA.DeleteRelation();
					x.ParamResultA = "";
				});
			}
			else
			{
				RelationSelectorA.DeleteRelation();
				ParamResultA = "";
			}
			CurEventDataItem.ModifyParams(this, EventParamOperate.ChangeParamType);
			ValueChangeExecute();
		}
	}

	public List<EnumEntry> CompareStrValueTypes
	{
		get
		{
			if (compareStrValueType == null)
			{
				compareStrValueType = new List<EnumEntry>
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
					}
				};
			}
			return compareStrValueType;
		}
		set
		{
			if (compareStrValueType != value)
			{
				compareStrValueType = value;
				OnPropertyChanged("CompareStrValueTypes");
			}
		}
	}

	public CompareType CurrentCompareType { get; set; }

	public int CompareTypeA
	{
		get
		{
			return _compareType;
		}
		set
		{
			if (value != _compareType)
			{
				_compareType = value;
				CurrentCompareType = (CompareType)Enum.Parse(typeof(CompareType), value.ToString());
				OnPropertyChanged("CompareTypeA");
				OnPropertyChanged("IsIntType");
				OnPropertyChanged("IsIntTypeAndChange");
				OnPropertyChanged("IsFloatTypeAndChange");
				OnPropertyChanged("IsStringTypeAndChange");
				OnPropertyChanged("IsStringType");
				OnPropertyChanged("IsFloatType");
				ValueChangeExecute();
			}
		}
	}

	public FloatBettween CompareFloatValue
	{
		get
		{
			if (_compareFloatValue == null)
			{
				_compareFloatValue = new FloatBettween
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_StringLength"),
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					MinValueA = -999999999.0,
					MaxValueA = 999999999.0,
					IncValueA = 1.0
				};
				_compareFloatValue.Floats = new List<object>();
				Float obj = new Float
				{
					MinValueA = -999999999.0,
					MaxValueA = 999999999.0,
					CurValueA = 1.0,
					IncValueA = 1.0
				};
				obj.OnCurValueChanged += Params_OnCurValueChanged;
				_compareFloatValue.FloatsA.Add(obj);
				Float obj2 = new Float
				{
					MinValueA = -999999999.0,
					MaxValueA = 999999999.0,
					CurValueA = 100.0,
					IncValueA = 1.0
				};
				obj2.OnCurValueChanged += Params_OnCurValueChanged;
				_compareFloatValue.FloatsA.Add(obj2);
			}
			return _compareFloatValue;
		}
	}

	public IntegerBettween CompareIntValue
	{
		get
		{
			if (_compareIntValue == null)
			{
				_compareIntValue = new IntegerBettween
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_StringLength"),
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					MinValueA = StartInterMinMax.MinValue,
					MaxValueA = StartInterMinMax.MaxValue,
					IncValueA = 1
				};
				_compareIntValue.Integers = new List<object>();
				Integer integer = new Integer
				{
					MinValueA = EndInterMinMax.MinValue,
					MaxValueA = EndInterMinMax.MaxValue,
					CurValueA = 0,
					IncValueA = 1
				};
				integer.OnCurValueChanged += Params_OnCurValueChanged;
				_compareIntValue.IntegersA.Add(integer);
				Integer integer2 = new Integer
				{
					MinValueA = -999999999,
					MaxValueA = 999999999,
					CurValueA = 1,
					IncValueA = 1
				};
				integer2.OnCurValueChanged += Params_OnCurValueChanged;
				_compareIntValue.IntegersA.Add(integer2);
			}
			return _compareIntValue;
		}
	}

	public Integer CompareIntChangeTo
	{
		get
		{
			if (_compareIntChangeTo == null)
			{
				_compareIntChangeTo = new Integer
				{
					DisplayNameA = "",
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					AccessMode = "O",
					MinValueA = -999999999,
					MaxValueA = 999999999,
					CurValueA = 1,
					IncValueA = 1
				};
				_compareIntChangeTo.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _compareIntChangeTo;
		}
	}

	public Float CompareFloatChangeTo
	{
		get
		{
			if (_compareFloatChangeTo == null)
			{
				_compareFloatChangeTo = new Float
				{
					DisplayNameA = "",
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					AccessMode = "O",
					MinValueA = -999999999.0,
					MaxValueA = 999999999.0,
					CurValueA = 1.0,
					IncValueA = 1.0
				};
				_compareFloatChangeTo.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _compareFloatChangeTo;
		}
	}

	public GateWay.XmlParser.ParamTab.String CompareStringChangeTo
	{
		get
		{
			if (_compareStringChangeTo == null)
			{
				_compareStringChangeTo = new GateWay.XmlParser.ParamTab.String
				{
					DisplayNameA = "",
					DescriptionA = AppLocalizationService.GetLang("Lang_StringLength"),
					AccessMode = "O",
					CurValueA = "",
					MaxLen = 512
				};
				_compareStringChangeTo.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _compareStringChangeTo;
		}
	}

	public GateWay.XmlParser.ParamTab.String CompareStrValue
	{
		get
		{
			if (_compareStrValue == null)
			{
				_compareStrValue = new GateWay.XmlParser.ParamTab.String
				{
					DisplayName = "",
					Description = "",
					AccessMode = "O",
					CurValue = "",
					DefaultValue = "",
					MaxLen = 128
				};
				_compareStrValue.OnCurValueChanged += Params_OnCurValueChanged;
			}
			return _compareStrValue;
		}
	}

	public int IsInputPass
	{
		get
		{
			return _isInputPass;
		}
		set
		{
			if (_isInputPass != value)
			{
				_isInputPass = value;
				OnPropertyChanged("IsInputPass");
			}
		}
	}

	public bool IsFloatType
	{
		get
		{
			if (ValueType == "float")
			{
				return IsVisibleConfig;
			}
			return false;
		}
	}

	public bool IsStringType
	{
		get
		{
			if (ValueType == "string" || ValueType == "byte")
			{
				return IsVisibleConfig;
			}
			return false;
		}
	}

	public bool IsIntType
	{
		get
		{
			if (ValueType == "int")
			{
				return IsVisibleConfig;
			}
			return false;
		}
	}

	public bool IsIntTypeAndChange
	{
		get
		{
			if (ValueType == "int")
			{
				return IsVisibleChangeToConfig;
			}
			return false;
		}
	}

	public bool IsFloatTypeAndChange
	{
		get
		{
			if (ValueType == "float")
			{
				return IsVisibleChangeToConfig;
			}
			return false;
		}
	}

	public bool IsStringTypeAndChange
	{
		get
		{
			if (ValueType == "string" || ValueType == "byte")
			{
				return IsVisibleChangeToConfig;
			}
			return false;
		}
	}

	public bool IsVisibleConfig
	{
		get
		{
			if (CompareTypeA != 3 && CompareTypeA != 4)
			{
				return CompareTypeA != 5;
			}
			return false;
		}
	}

	public bool IsVisibleChangeToConfig => CompareTypeA == 5;

	public string ParamResultA
	{
		get
		{
			return ParamResult;
		}
		set
		{
			if (value != ParamResult)
			{
				ParamResult = value;
				OnPropertyChanged("ParamResultA");
			}
		}
	}

	public int LengthA => 32;

	public int IndexA
	{
		get
		{
			return index;
		}
		set
		{
			if (index != value)
			{
				index = value;
				OnPropertyChanged("IndexA");
			}
		}
	}

	public RelationSelector RelationSelectorA
	{
		get
		{
			if (relationSelector == null)
			{
				relationSelector = new RelationSelector();
				relationSelector.SetParentNode(this);
			}
			return relationSelector;
		}
		set
		{
			if (value != relationSelector)
			{
				relationSelector = value;
				OnPropertyChanged("RelationSelectorA");
			}
		}
	}

	public EventDataItem CurEventDataItem
	{
		get
		{
			if (curEventItem == null)
			{
				curEventItem = GetParentNode<EventDataItem>();
			}
			return curEventItem;
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			ICommand command = _DelParamCommand;
			if (command == null)
			{
				DelegateCommand val = new DelegateCommand((Action)DelParamCommandExecute);
				ICommand command2 = (ICommand)val;
				_DelParamCommand = (ICommand)val;
				command = command2;
			}
			return command;
		}
	}

	public bool IsInput
	{
		get
		{
			return isInput;
		}
		set
		{
			if (isInput != value)
			{
				isInput = value;
				OnPropertyChanged("IsInput");
			}
		}
	}

	public virtual void ChangeCompareType()
	{
	}

	public int[] GetMinMaxInt()
	{
		if (CompareTypeA != 5)
		{
			return new int[2]
			{
				(CompareIntValue.Integers[0] as Integer).CurValueA,
				(CompareIntValue.Integers[1] as Integer).CurValueA
			};
		}
		return new int[2] { CompareIntChangeTo.CurValueA, 0 };
	}

	public float[] GetMinMaxFloat()
	{
		if (CompareTypeA != 5)
		{
			return new float[2]
			{
				(float)(CompareFloatValue.Floats[0] as Float).CurValueA,
				(float)(CompareFloatValue.Floats[1] as Float).CurValueA
			};
		}
		return new float[2]
		{
			(float)CompareFloatChangeTo.CurValueA,
			0f
		};
	}

	public string GetMinMaxString()
	{
		if (CompareTypeA == 5)
		{
			return CompareStringChangeTo.CurValueA;
		}
		return CompareStrValue.CurValueA;
	}

	private bool CheckName(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			HikMessageBox.Show("In_NonameEmpty", MessageIcons.Warning);
			return false;
		}
		if (!CommonTool.NameLengthCheck(value))
		{
			HikMessageBox.Show("Lang_LengthLimit32", MessageIcons.Warning);
			return false;
		}
		if (!CommonTool.NameCharCheck(value))
		{
			HikMessageBox.Show("Lang_IlgChar", MessageIcons.Warning);
			return false;
		}
		if (CurEventDataItem != null && (IsInput ? CurEventDataItem.InputParams : CurEventDataItem.OutputParams).Any((ParamObject p) => p.Name == value))
		{
			HikMessageBox.Show("In_NonameSame", MessageIcons.Warning);
			return false;
		}
		return true;
	}

	private void DelParamCommandExecute()
	{
		new ObservableCollection<ParamObject>();
		if (CurEventDataItem != null)
		{
			ObservableCollection<ParamObject> observableCollection = (IsInput ? CurEventDataItem.InputParams : CurEventDataItem.OutputParams);
			observableCollection.Remove(this);
			int num = 1;
			foreach (ParamObject item in observableCollection)
			{
				item.IndexA = num;
				num++;
			}
			CurEventDataItem.ModifyParams(this, EventParamOperate.DeleteParam);
		}
		if (IsInput)
		{
			CurEventDataItem.GetSubOutputParamObject(NameA)?.ForEach((ParamObject x) =>
			{
				x.RelationSelectorA.DeleteRelation();
				x.ParamResultA = "";
			});
		}
		else
		{
			CurEventDataItem.DeleteRelation(NameA);
			ParamResultA = "";
		}
		ValueChangeExecute();
	}

	public void Params_OnCurValueChanged(object sender, EventArgs e)
	{
		ValueChangeExecute();
	}

	public void ValueChangeExecute()
	{
		if (CurEventDataItem != null)
		{
			CurEventDataItem.SetModifyConfigRule(IsInput);
		}
	}
}
