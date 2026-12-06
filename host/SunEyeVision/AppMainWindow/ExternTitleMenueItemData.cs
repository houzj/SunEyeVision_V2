using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.UIVersionControlManager;
using SunEyeVision.Controls;

namespace SunEyeVision.Host.AppMainWindow;

public class ExternTitleMenueItemData : TitleMenueItemData
{
	public string initMethodName;

	public string info;

	public string InitMethodName => initMethodName;

	public string Info => info;

	public override BaseNode Init(XmlNode node)
	{
		base.Init(node);
		if (string.Equals(MethodName, "OpenModuleParamTool", StringComparison.Ordinal))
		{
			// 原厂该菜单项以 Tools\VMCollector\VMCollector.exe 是否存在作为显示闸门
			// （menuitems.xml:147-150，CheckPath 判定）。本产品不部署原厂外部 exe，
			// 查找表工具已迁入进程内、不再依赖该文件，故这一项常显（迁移差异，见计划文档）。
			IsDisplayInMenu = true;
			return this;
		}
		// 加载期初始化与原厂一致：失败只写日志，不打断启动。
		ExcuteMethodByName(InitMethodName);
		return this;
	}

	public void CheckPath()
	{
		CheckPath(Info);
	}

	private void CheckPath(string path)
	{
		if (!File.Exists(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + path))
		{
			IsDisplayInMenu = false;
		}
	}

	public void OpenExe()
	{
		OpenExe(Info);
	}

	private void OpenExe(string path)
	{
		try
		{
			string fullPath = Path.GetFullPath(AppDomain.CurrentDomain.SetupInformation.ApplicationBase + path);
			ProcessStartInfo processStartInfo = new ProcessStartInfo(fullPath, AppLocalizationService.GetLang("Language"));
			processStartInfo.CreateNoWindow = false;
			processStartInfo.WorkingDirectory = fullPath.Substring(0, fullPath.LastIndexOf("\\"));
			Process.Start(processStartInfo);
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
		}
	}

	public void OpenExeByLang()
	{
		OpenExe(GetPathByLang());
	}

	public void OpenModuleParamTool()
	{
		// 原厂 ExternTitleMenueItemData.OpenModuleParamTool（Managed/VMStartup 同名文件 :73-91）：
		// 已有实例则返回（单实例）→ 权限不足提示 → 非模态 Show。本产品带同一窗口，流程照搬。
		foreach (Window window in Application.Current.Windows)
		{
			if (window.GetType() == typeof(SunEyeVision.ModuleParamTool.MainWindow))
			{
				return;
			}
		}
		if (UIVersionControlManagerCS.IsDongleLowerThanConfig(UIVersionControlManagerCS.DongleSeriesEnum.PRO))
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_InsufficientDonglePermissions"));
			return;
		}
		new SunEyeVision.ModuleParamTool.MainWindow().Show();
	}

	public void CheckPathByLang()
	{
		CheckPath(GetPathByLang());
	}

	private string GetPathByLang()
	{
		IEnumerable<Tuple<CultureInfo, string>> source = from p in info.Split(';')
			select p.Split(':') into p
			where p.Length == 2
			select new Tuple<CultureInfo, string>(CultureInfo.GetCultureInfo(p[0]), p[1]);
		string langSet = AppLocalizationService.GetLangParm();
		Tuple<CultureInfo, string> tuple = source.Single((Tuple<CultureInfo, string> p) => p.Item1.Equals(CultureInfo.GetCultureInfo(langSet)));
		return tuple.Item2;
	}
}
