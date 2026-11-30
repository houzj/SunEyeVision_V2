using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class OpenFolderDialog : NameValueItem
{
	public int MaxFileDirLength = 200;

	public bool IsReadOnlyFlag = true;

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

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				HikMessageBox.Show("Lang_FilePathEptErr", MessageButtons.Normal, MessageIcons.Error);
			}
			else
			{
				if (!(CurValue != value))
				{
					return;
				}
				if (!IsCorrectDir(value))
				{
					HikMessageBox.Show("Lang_FilePathFmtErr", MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				if (value.Length > MaxFileDirLength)
				{
					HikMessageBox.Show("Lang_FilePathLenErr", MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				if (value.Length >= 3)
				{
					string path = value.Substring(0, 3);
					if (!Directory.Exists(path))
					{
						HikMessageBox.Show("Lang_FilePathErr", MessageButtons.Normal, MessageIcons.Error);
						return;
					}
				}
				if (!Directory.Exists(value))
				{
					try
					{
						DirectoryInfo directoryInfo = Directory.CreateDirectory(value);
					}
					catch
					{
						HikMessageBox.Show("Lang_FilePathCharErr", MessageButtons.Normal, MessageIcons.Error);
						return;
					}
				}
				if (!IsHaveRWAccess(value, ReadOrWrite: false))
				{
					HikMessageBox.Show("Lang_FileRdOnly", MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				CurValue = value;
				OnPropertyChanged("CurValueA");
				ValueChangedCmdExecute();
			}
		}
	}

	public override string DisplayType => "OpenFileDialog";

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
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		try
		{
			if (folderBrowserDialog.ShowDialog() != System.Windows.Forms.DialogResult.Cancel)
			{
				CurValueA = folderBrowserDialog.SelectedPath.Trim();
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageButtons.Normal, MessageIcons.Error);
		}
		finally
		{
			folderBrowserDialog.Dispose();
		}
	}

	private void ValueChangedCmdExecute()
	{
		if (!IsUnConnect())
		{
			if (SetParamUnit() != 0)
			{
				HikMessageBox.Show("Lang_DrOpenFail", MessageButtons.Normal, MessageIcons.Error);
			}
			else
			{
				HikMessageBox.Show("Lang_DrOpenSuc", MessageButtons.Normal, MessageIcons.Ok);
			}
		}
	}

	private bool IsHaveRWAccess(string dir, bool ReadOrWrite)
	{
		if (!ReadOrWrite)
		{
			try
			{
				string path = dir + "\\test.txt";
				FileStream fileStream = File.Create(path);
				fileStream.Close();
				File.Delete(path);
				return true;
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
		}
		try
		{
			Directory.GetFiles(dir);
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private bool IsCorrectDir(string dir)
	{
		string pattern = "^[A-Za-z][:][\\\\][^\f\n\r\t\v]*$";
		Regex regex = new Regex(pattern);
		return regex.IsMatch(dir);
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
