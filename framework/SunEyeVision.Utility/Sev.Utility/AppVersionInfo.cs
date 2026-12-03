using System;
using System.Reflection;

namespace SunEyeVision.Utility;

/// <summary>
/// 产品版本的唯一读取入口（界面、日志、关于窗口都从这里取）。
///
/// 版本号真源在仓库根 version.json，由打包脚本写入程序集
/// <see cref="AssemblyInformationalVersionAttribute"/>（形如 <c>2.0.0+&lt;commit&gt;</c>）。
/// 这里只负责把程序集版本串解析成界面要显示的形式，不在任何界面或脚本里硬编码版本号。
/// </summary>
public static class AppVersionInfo
{
	/// <summary>完整版本串（含 +commit），用于日志与发布清单核对。</summary>
	public static string FullVersion
	{
		get
		{
			AssemblyInformationalVersionAttribute attribute = Assembly.GetEntryAssembly()
				?.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
			if (attribute == null || string.IsNullOrEmpty(attribute.InformationalVersion))
			{
				return "0.0.0";
			}
			return attribute.InformationalVersion;
		}
	}

	/// <summary>界面显示用版本串（去掉 +commit 后缀）。</summary>
	public static string DisplayVersion
	{
		get
		{
			string raw = FullVersion;
			int plus = raw.IndexOf('+');
			return plus > 0 ? raw.Substring(0, plus) : raw;
		}
	}

	/// <summary>构建来源提交号（无则空串）。</summary>
	public static string Commit
	{
		get
		{
			string raw = FullVersion;
			int plus = raw.IndexOf('+');
			return plus >= 0 && plus + 1 < raw.Length ? raw.Substring(plus + 1) : string.Empty;
		}
	}
}
