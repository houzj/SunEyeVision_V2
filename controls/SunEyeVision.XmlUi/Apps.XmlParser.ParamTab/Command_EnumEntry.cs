using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 帧平均"运行参数"命令条目（原厂 IMVSFrameMeanModuControl 程序集
/// <c>Apps.XmlParser.ParamTab.Command_EnumEntry</c>，反编译源
/// <c>legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSFrameMeanModuControl/Apps.XmlParser.ParamTab/Command_EnumEntry.cs</c>）。
/// 逐字照搬原厂字段/属性/Click/Checked/StartRunOnce/ClearFrameResult/GetProcedure 链；仅做改名表内机械改名
/// （DelegateCommand→Mvvm.Commands.DelegateCommand、VmProcedure→SevProcedure、VmSolution→SevSolution、
/// GetVmModule→GetSevModule、HikMessageBox→SevMessageBox、VM.Utility→Mvvm.Commands）。
/// </summary>
public class Command_EnumEntry : Command
{
	public bool IsSelected;

	public bool IsEnable = true;

	public string DisplayTitle;

	public new int Value;

	public ObservableCollection<object> EnumEntrys;

	private DelegateCommand _ClickCommand;

	private DelegateCommand _CheckedCommand;

	public bool IsEnableA
	{
		get
		{
			return IsEnable;
		}
		set
		{
			IsEnable = value;
			OnPropertyChanged("IsEnableA");
		}
	}

	public bool IsSelectedA
	{
		get
		{
			return IsSelected;
		}
		set
		{
			IsSelected = value;
			OnPropertyChanged("IsSelectedA");
		}
	}

	public string DisplayTitleA
	{
		get
		{
			return DisplayTitle;
		}
		set
		{
			DisplayTitle = value;
		}
	}

	public int ValueA
	{
		get
		{
			return Value;
		}
		set
		{
			Value = value;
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

	public override ICommand ClickCommand
	{
		get
		{
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand((Action)ClickCommandCmdExecute);
			}
			return _ClickCommand;
		}
	}

	public ICommand CheckedCommand
	{
		get
		{
			if (_CheckedCommand == null)
			{
				_CheckedCommand = new DelegateCommand((Action)CheckedCommandExecute);
			}
			return _CheckedCommand;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	private void ClickCommandCmdExecute()
	{
		if (CommandSetter != null)
		{
			if (CommandSetter.Operation == null)
			{
				CommandSetter.CreatOperateInstance();
			}
			if (CommandSetter.Operation != null)
			{
				CommandSetter.Operate(null);
			}
		}
	}

	private void CheckedCommandExecute()
	{
		if (GetProcedure() is SevProcedure { ContinuousRunEnable: false } && !SevSolution.Instance.ContinuousRunEnable && GetParentNode() is CommandSelecter commandSelecter)
		{
			commandSelecter.Value = Value.ToString();
			commandSelecter.SelectedChangedCmdExecute();
		}
	}

	public void StartRunOnce()
	{
		if (!(GetParentNode() is CommandSelecter_Frame commandSelecter_Frame) || !(GetProcedure() is SevProcedure vmProcedure))
		{
			return;
		}
		if (vmProcedure.ContinuousRunEnable || SevSolution.Instance.ContinuousRunEnable)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("当前流程处于忙碌状态!"), MessageIcons.Error);
			return;
		}
		commandSelecter_Frame.GetParamUnit();
		if (commandSelecter_Frame.ImgCountA >= 100 && commandSelecter_Frame.CurValueA == 1)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("统计图像上限") + " :100", MessageIcons.Error);
			return;
		}
		vmProcedure.Run();
		if (ValueA == 1)
		{
			commandSelecter_Frame.GetMeanResultFlag();
		}
	}

	public void ClearFrameResult()
	{
		if (GetProcedure() is SevProcedure vmProcedure)
		{
			if (vmProcedure.ContinuousRunEnable || SevSolution.Instance.ContinuousRunEnable)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("当前流程处于忙碌状态!"), MessageIcons.Error);
			}
			else if (GetParentNode() is CommandSelecter_Frame commandSelecter_Frame)
			{
				commandSelecter_Frame.ImgCountA = 0;
				GetSevModule().Run();
				commandSelecter_Frame.GetParamUnit();
			}
		}
	}

	private object GetProcedure()
	{
		SevModule vmModule = GetSevModule().Parent as SevModule;
		if (vmModule == null)
		{
			return null;
		}
		while (!(vmModule is SevProcedure))
		{
			vmModule = vmModule.Parent as SevModule;
			if (vmModule == null)
			{
				return null;
			}
		}
		return vmModule;
	}
}
