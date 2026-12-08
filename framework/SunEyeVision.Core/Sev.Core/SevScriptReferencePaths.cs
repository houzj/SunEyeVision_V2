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
	/// <summary>引用库目录（程序目录\data\ScriptRefs，首次写入时创建）。</summary>
	public static string Directory => Path.Combine(AppContext.BaseDirectory, "data", "ScriptRefs");
}
