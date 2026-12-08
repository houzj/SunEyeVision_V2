using System;
using System.IO;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本引用程序集的本地库目录（模块脚本与全局脚本共用）。
///
/// 原厂把用户新增的外部 DLL 拷进安装目录下的脚本自定义目录
/// （<c>Module(sp)\x64\Logic\ShellModule\DLL</c>，见 RefrenceEditUI.CheckRefrence），
/// 参数里只存文件名。本产品按同一语义使用程序目录下的 <c>data\ScriptRefs</c>：
/// 参数仍只存文件名，编译期由 <c>ShellScriptHost</c> 在该目录按名解析。
/// </summary>
public static class SevScriptReferencePaths
{
	/// <summary>
	/// 脚本模块 API 程序集文件名（原厂 <c>Script.Methods.dll</c> 的对应物）。
	/// 取值来自工具工程 <c>AssemblyName</c>（tools/SunEyeVision.Tool.ShellModule/*.csproj），
	/// 参数页默认引用清单与「导出工程」都用这一处，避免写错程序集名导致每次编译报「引用程序集未找到」。
	/// </summary>
	public const string ScriptModuleAssemblyFileName = "ShellModuleCs.dll";

	/// <summary>引用库目录（程序目录\data\ScriptRefs，首次写入时创建）。</summary>
	public static string Directory => Path.Combine(AppContext.BaseDirectory, "data", "ScriptRefs");

	/// <summary>
	/// 脚本模块 API 程序集的实际文件路径：按部署布局依次在模块目录、插件目录、程序目录查找；
	/// 都找不到返回 null（调用方据此给出可见提示，不假装引用有效）。
	/// </summary>
	public static string FindScriptModuleAssemblyPath()
	{
		string[] candidates = new string[]
		{
			Path.Combine(AppContext.BaseDirectory, "Module(sp)", "x64", "Logic", "ShellModule", ScriptModuleAssemblyFileName),
			Path.Combine(AppContext.BaseDirectory, "plugins", "ShellModuleCs", ScriptModuleAssemblyFileName),
			Path.Combine(AppContext.BaseDirectory, ScriptModuleAssemblyFileName)
		};
		foreach (string candidate in candidates)
		{
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}
		return null;
	}
}
