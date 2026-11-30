using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Integer : NameValueItem
{
	public delegate void ValueChangedHandler(int value, int oldValue);

	public int MinValue;

	public int MaxValue;

	public int IncValue = 1;

	public int CurValue;

	public int DefaultValue;

	public string Unit;

	private DelegateCommand _ValueChangedCommand;

	public int CurValueA
	{
		get
		{
			if (string.IsNullOrEmpty(OldValue))
			{
				OldValue = CurValue.ToString();
			}
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				if (value > MaxValue || value < MinValue)
				{
					CurValue = value;
				}
				else
				{
					int num = (value - MinValue) / IncValue;
					CurValue = num * IncValue + MinValue;
				}
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public int DefaultValueA
	{
		get
		{
			return DefaultValue;
		}
		set
		{
			DefaultValue = value;
			OnPropertyChanged("DefaultValueA");
		}
	}

	public new string AlgorithmIndexA
	{
		get
		{
			return AlgorithmIndex;
		}
		set
		{
			AlgorithmIndex = value;
			OnPropertyChanged("AlgorithmIndexA");
		}
	}

	public string UnitA
	{
		get
		{
			return Unit;
		}
		set
		{
			Unit = value;
			OnPropertyChanged("UnitA");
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

	public override string Value
	{
		get
		{
			return CurValueA.ToString();
		}
		set
		{
			int curValueA = int.Parse(value);
			CurValueA = curValueA;
		}
	}

	public ICommand ValueChangedCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ValueChangedCommand == null)
			{
				_ValueChangedCommand = new DelegateCommand((Action)ValueChangedCmdExecute);
			}
			return (ICommand)_ValueChangedCommand;
		}
	}

	public event ValueChangedHandler OnValueChanged;

	protected void ValueChangedCmdExecute()
	{
		if (!IsUnConnect())
		{
			int oldValue = int.Parse(OldValue);
			if (OldValue != Value && SetParamUnit() >= 0)
			{
				OnValueChanged?.Invoke(CurValueA, oldValue);
				OldValue = Value;
			}
		}
	}

	public override void Check(string value)
	{
		RangeChecker rangeChecker = new RangeChecker();
		rangeChecker.Check(new object[2] { MinValue, MaxValue }, value, DisplayNameA);
	}

	public override void GetParamValue()
	{
		MyItemState = ItemState.Normal;
		try
		{
			CurValue = GetIntParam();
		}
		catch (Exception ex)
		{
			MyItemState = ItemState.GetParamErro;
			OnGetValueCompleted(success: false);
			string lang = AppLocalizationService.GetLang("Lang_ParamGet");
			if (IsGetShowError)
			{
				HikMessageBox.Show(lang + ex.Message, MessageIcons.Error);
			}
		}
	}

	public override void SetParamValue(string value)
	{
		MyItemState = ItemState.Normal;
		try
		{
			SetIntParam(int.Parse(value));
		}
		catch (Exception)
		{
			MyItemState = ItemState.GetParamErro;
			OnGetValueCompleted(success: false);
		}
	}
}
