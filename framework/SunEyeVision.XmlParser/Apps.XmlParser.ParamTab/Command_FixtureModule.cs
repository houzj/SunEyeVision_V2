using System;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 基准点创建按钮（原件：<c>IMVSFixtureModuControl</c> 程序集
/// <c>Apps.XmlParser.ParamTab.Command_FixtureModule</c>，SHA256
/// <c>86227DF2FC93522CB746FB19C12BC4BCFD1FBF791E58FABA8088D0A6E457E4B0</c>；
/// 反编译源 <c>docs/07-工具逆向/decompiled/ModuleControls/IMVSFixtureModuControl/Apps.XmlParser.ParamTab/Command_FixtureModule.cs:10-116</c>）。
///
/// 行为同原件：点击后若已有基准点（<c>CurValue=="1"</c>）先询问是否重建；
/// 然后经 <see cref="NameValueItem.SetParamUnit"/>（ZMQ 单位命令）调模块创建基准点，
/// 返回 <c>0xA0000002</c>（调用顺序错误）时提示创建失败；成功提示并置 <c>CurValue="1"</c>，失败置 <c>"0"</c>。
///
/// 原件该类型由工具自带控件程序集提供，本产品统一放进参数页程序集（同 <see cref="LocalImageList"/> 口径），
/// 避免每个工具再带一份控件程序集；控件模板见
/// <c>controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml</c> 的 <c>Command_FixtureModule</c> 键。
/// </summary>
public class Command_FixtureModule : Command
{
	private new const int IMVS_E_MODU_CALLORDER = -1610612734;

	private DelegateCommand _ClickCommand;

	public override string Value
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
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

	private void ClickCommandCmdExecute()
	{
		if ("1" == CurValueA)
		{
			DialogResult dialogResult = SevMessageBox.Show("Lang_InfoTips", "Lang_FdPExitedIfNew", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true);
			if (DialogResult.SDKModel != dialogResult && (DialogResult.No == dialogResult || dialogResult == DialogResult.None))
			{
				return;
			}
		}
		int num = CreateDatumPoint();
		if (1 == num)
		{
			CurValue = "1";
		}
		else
		{
			CurValue = "0";
		}
	}

	private int CreateDatumPoint()
	{
		if (!CheckInputParameters(out var msg))
		{
			SevMessageBox.Show("错误提示", AppLocalizationService.GetLang("基准点创建失败") + " , " + msg + " !", MessageButtons.Normal, MessageIcons.Error, isTranslate: true);
			return 0;
		}
		int num = SetParamUnit();
		if (num != 0)
		{
			if (-1610612734 == num)
			{
				SevMessageBox.Show("Lang_Err", "Lang_FdPCreateErr", MessageButtons.Normal, MessageIcons.Error, isTranslate: true);
				return 0;
			}
			return 0;
		}
		SevMessageBox.Show("Lang_InfoTips", "Lang_FdPCreateSuc", MessageButtons.Normal, MessageIcons.Ok, isTranslate: true);
		return 1;
	}

	public override int GetParamUnit()
	{
		return GetParamUnitByZmq();
	}

	/// <summary>
	/// 原件判据：模块必须已挂到参数页根且 <c>VmModule.IsReady</c> 为真，否则提示并中止。
	/// 原件把取 Owner/IsReady 也放在 try 内（IsReady 为空时取 <c>.Value</c> 抛异常即视为"未配置"），此处原样保留。
	/// </summary>
	private bool CheckInputParameters(out string msg)
	{
		msg = string.Empty;
		if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
		{
			try
			{
				if (!(algorithmTabRoot.Owner is SevModule { IsReady: var isReady }))
				{
					msg = AppLocalizationService.GetLang("Fixture") + AppLocalizationService.GetLang("Lang_Err") + "！";
					return false;
				}
				if (!isReady.Value)
				{
					msg = AppLocalizationService.GetLang("Tab_Params") + AppLocalizationService.GetLang("未配置");
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				msg = ex.Message;
				return false;
			}
		}
		return false;
	}
}
