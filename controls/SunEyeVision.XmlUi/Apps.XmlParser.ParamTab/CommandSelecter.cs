using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 帧平均"运行参数"命令选择器基类（原厂 IMVSFrameMeanModuControl 程序集
/// <c>Apps.XmlParser.ParamTab.CommandSelecter</c>，反编译源
/// <c>legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFrameMeanModuControl/Apps.XmlParser.ParamTab/CommandSelecter.cs</c>）。
/// 逐字照搬原厂字段/属性/选中命令链；仅做改名表内的机械改名
/// （Apps.XmlParser.ParamTab→SunEyeVision.XmlParser.ParamTab、VM.Utility.DelegateCommand→Mvvm.Commands.DelegateCommand、
/// AppLocalizationService 命名空间同步）。
/// </summary>
public class CommandSelecter : NameValueItem
{
	public int CurValue;

	public int DefaultValue;

	public ObservableCollection<object> EnumEntrys;

	private DelegateCommand _SelectedChangedCommand;

	public int CurValueA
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

	public int DefaultValueA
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

	public ObservableCollection<object> EnumEntrysA
	{
		get
		{
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
			}
		}
	}

	public int LangCurrentImageWidth
	{
		get
		{
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				return 150;
			}
			return 116;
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
			if (string.IsNullOrEmpty(value))
			{
				value = CurValueA.ToString();
			}
			CurValueA = int.Parse(value);
			SetSelectedCommand(CurValueA);
		}
	}

	public ICommand SelectedChangedCommand
	{
		get
		{
			if (_SelectedChangedCommand == null)
			{
				_SelectedChangedCommand = new DelegateCommand((Action)SelectedChangedCmdExecute);
			}
			return _SelectedChangedCommand;
		}
	}

	public void SetSelectedCommand(int selectIndex)
	{
		foreach (object enumEntry in EnumEntrys)
		{
			if ((enumEntry as Command_EnumEntry).ValueA == selectIndex)
			{
				(enumEntry as Command_EnumEntry).IsSelectedA = true;
			}
			else if ((enumEntry as Command_EnumEntry).IsSelectedA)
			{
				(enumEntry as Command_EnumEntry).IsSelectedA = false;
			}
		}
	}

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value)
		{
			SetParamUnit();
			OldValue = Value;
		}
	}
}
