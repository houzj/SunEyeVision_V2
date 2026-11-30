using System;
using System.Windows;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Boolean : NameValueItem
{
	public delegate void ValueChangedHandler(bool value, BaseNode node);

	public bool CurValue;

	public bool DefaultValue;

	private DelegateCommand _ValueChangedCommand;

	public Thickness Margin = new Thickness(0.0);

	public bool CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				CurValue = value;
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public bool DefaultValueA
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

	public override string Value
	{
		get
		{
			return CurValueA.ToString().ToLower();
		}
		set
		{
			CurValueA = !string.IsNullOrEmpty(value) && bool.Parse(value);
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

	public Thickness MarginA
	{
		get
		{
			return Margin;
		}
		set
		{
			Margin = value;
			OnPropertyChanged("MarginA");
		}
	}

	public event ValueChangedHandler OnValueChanged;

	private void ValueChangedCmdExecute()
	{
		if (OldValue != Value && SetParamUnit() >= 0)
		{
			OnValueChanged?.Invoke(CurValueA, GetParentNode() as BaseNode);
			OldValue = Value;
		}
	}

	public void SetParam()
	{
		if (SetParamUnit() == 0)
		{
			OldValue = Value;
		}
	}

	public override void GetParamValue()
	{
		MyItemState = ItemState.Normal;
		try
		{
			CurValue = (bool)Operation.GetPropertyValueByName(Name);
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
}
