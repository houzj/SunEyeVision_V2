using System;
using System.IO;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;
using Microsoft.Win32;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class OpenFileDialog : NameValueItem
{
	public bool IsRemoteMode;

	public bool IsReadOnlyFlag = true;

	public string CommandName;

	public HikFileOption FileOption;

	public string CurValue;

	private DelegateCommand _ClickCommand;

	public bool IsReadOnlyFlagA
	{
		get
		{
			return IsReadOnlyFlag;
		}
		set
		{
			IsReadOnlyFlag = value;
			OnPropertyChanged("IsReadOnlyFlagA");
		}
	}

	public string CommandNameA
	{
		get
		{
			return CommandName;
		}
		set
		{
			CommandName = value;
			OnPropertyChanged("CommandNameA");
		}
	}

	public string CurValueA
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

	public override bool NeedInit => false;

	public override string Value
	{
		get
		{
			return CurValueA;
		}
		set
		{
			CurValue = value;
			OnPropertyChanged("CurValueA");
		}
	}

	public ICommand ClickCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand((Action)ClickCommandCmdExecute);
			}
			return (ICommand)_ClickCommand;
		}
	}

	private void ClickCommandCmdExecute()
	{
		DoOpenFile();
	}

	private void DoOpenFile()
	{
		bool? flag = false;
		string text = "";
		if (!IsRemoteMode)
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.CheckFileExists = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.Filter = FileOption.FilterName;
			flag = openFileDialog.ShowDialog();
			if (flag == true)
			{
				text = openFileDialog.FileName;
			}
		}
		else
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath());
			string dllPath = directoryInfo.Parent.FullName + "\\myLibs\\DirectoryBrowser.dll";
			object obj = ReflectionFuncHelper.ExecuteFunc(dllPath, "DirectoryBrowser.FileDlgHelper", "OpenFileDialog", new object[2] { true, FileOption.FilterName });
			if (obj != null)
			{
				flag = true;
				text = obj as string;
			}
		}
		try
		{
			if (flag.HasValue && flag.Value)
			{
				CurValueA = null;
				string curValueA = text;
				CurValueA = curValueA;
				ValueChangedCmdExecute();
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageButtons.Normal, MessageIcons.Error);
		}
	}

	private void ValueChangedCmdExecute()
	{
		if (!IsUnConnect() && !(AccessModeA == "O"))
		{
			if (SetParamUnit() != 0)
			{
				HikMessageBox.Show("Lang_DrOpenFileFail", MessageButtons.Normal, MessageIcons.Error);
			}
			else
			{
				HikMessageBox.Show("Lang_DrOpenFileOk", MessageButtons.Normal, MessageIcons.Ok);
			}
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
