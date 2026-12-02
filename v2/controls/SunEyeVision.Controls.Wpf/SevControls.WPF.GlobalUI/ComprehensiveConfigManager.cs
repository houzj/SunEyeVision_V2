using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms.Integration;
using SunEyeVision.Localization;
using SunEyeVision.Util;
using SunEyeVision.UIVersionControlManager;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

/// <summary>
/// 综合配置管理类
/// </summary>
public class ComprehensiveConfigManager
{
	/// <summary>
	/// 显示综合配置窗口
	/// </summary>
	public static void ShowWindow()
	{
		if (SunEyeVision.UIVersionControlManager.UIVersionControlManagerCS.IsDongleLowerThanConfig(SunEyeVision.UIVersionControlManager.UIVersionControlManagerCS.ProLevel))
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_InsufficientDonglePermissions"));
			return;
		}
		TabWinBase solutionTabWin = GetSolutionTabWin();
		if (solutionTabWin != null)
		{
			solutionTabWin.ParamsConfig = SevSolution.Instance.Params;
			solutionTabWin.ShowInTaskbar = true;
			ElementHost.EnableModelessKeyboardInterop(solutionTabWin);
			solutionTabWin.ShowDialog();
		}
	}

	private static TabWinBase GetSolutionTabWin()
	{
		string moduleName = SevSolution.Instance.StrModuleName;
		SevModuleSet.LoadModuleDLL(moduleName);
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduleName + "Control"));
		if (assembly != null)
		{
			List<Type> list = (from p in assembly.GetTypes()
				where typeof(TabWinBase).IsAssignableFrom(p)
				select p).ToList();
			if (list.Count > 0)
			{
				return ActivatorWrap.CreateInstance(list[0]) as TabWinBase;
			}
		}
		return null;
	}
}
