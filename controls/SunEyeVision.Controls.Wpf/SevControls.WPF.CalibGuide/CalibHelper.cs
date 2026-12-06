using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Controls;
using SunEyeVision.Util;

namespace SunEyeVision.Controls.Wpf.CalibGuide;

/// <summary>
/// 一键标定帮助类
/// </summary>
public class CalibHelper
{
	private const string GuideAssemblyName = "SunEyeVision.CalibGuide";

	public static Control GetGuidePageControl()
	{
		// 原厂（VMControls.WPF.CalibGuide/CalibHelper.cs:19-26）从中性名 CalibGuide 或
		// Sev.CalibGuide 的 myLibs 目录反射加载实现 IGuidePage 的页面。本产品按程序集归口
		// 直接部署到应用根目录，程序集名固定 SunEyeVision.CalibGuide（rule-026 命名中立）。
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, GuideAssemblyName, StringComparison.Ordinal));
		if (assembly == null)
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + GuideAssemblyName + ".dll";
			if (!File.Exists(text))
			{
				return null;
			}
			ActivatorWrap.LoadAssembly(text);
			assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, GuideAssemblyName, StringComparison.Ordinal));
		}
		if (assembly != null)
		{
			List<Type> list = (from p in assembly.GetTypes()
				where typeof(IGuidePage).IsAssignableFrom(p)
				select p).ToList();
			if (list.Count > 0)
			{
				return ActivatorWrap.CreateInstance(list[0]) as Control;
			}
		}
		return null;
	}
}
