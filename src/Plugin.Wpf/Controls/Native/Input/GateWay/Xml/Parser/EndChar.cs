using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.Util;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using SunEyeVision.SourceCommon.GateWay.CommonLib;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EndChar : NameValueItem
{
	public string CurValue;

	public string DefaultValue;

	public int Length;

	public int MaxLen;

	private DelegateCommand<object> _clickCommand;

	private DelegateCommand _ValueChangedCommand;

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (MaxLen > 0 && value.ByteCount() > MaxLen)
			{
				string strMsg = string.Format(AppLocalizationService.GetLang("Lang_ContentLong"), MaxLen);
				HikMessageBox.Show("Lang_ParamErr", strMsg, MessageIcons.Warning);
			}
			else
			{
				CurValue = value;
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public string DefaultValueA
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

	public int LengthA
	{
		get
		{
			return Length;
		}
		set
		{
			Length = value;
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA.Replace("\\r", "\r").Replace("\\n", "\n");
		}
		set
		{
			CurValueA = value.Replace("\r", "\\r").Replace("\n", "\\n");
		}
	}

	public ICommand ClickCommand
	{
		get
		{
			if (_clickCommand == null)
			{
				_clickCommand = new DelegateCommand<object>((Action<object>)ClickCommandExecute);
			}
			return (ICommand)_clickCommand;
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

	private void ClickCommandExecute(object obj)
	{
		if (obj != null)
		{
			string curValueA = CurValueA + obj.ToString();
			CurValueA = curValueA;
		}
	}

	private void ValueChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value)
		{
			SetParamUnit();
			OldValue = Value;
		}
	}

	public override void GetParamValue()
	{
		MyItemState = ItemState.Normal;
		try
		{
			CurValue = (string)Operation.GetPropertyValueByName(Name);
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
