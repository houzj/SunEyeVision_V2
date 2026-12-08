using System;

namespace SunEyeVision.Tool.ShellModule;

/// <summary>
/// 脚本执行能力闸口。
///
/// 现状（2026-12）：
/// 1) C# 脚本：原厂 <c>ShellModule</c> 包用 CodeDom（<c>CSharpCodeProvider.CompileAssemblyFromSource</c>）内存编译，
///    脚本约定 <c>partial class UserScript : ScriptMethods, IProcessMethods</c>；
///    .NET 10 已移除 CodeDom 编译器，本模块改用 Roslyn 复现同一语义（见 <see cref="ShellScriptHost"/>）。
/// 2) Python 脚本由 PyShellModule 随包 CPython + pythonnet 执行，不在本闸口内。
/// 本闸口只在 Roslyn 组件缺失时给出明确失败，不返回伪造成功、不写伪造输出端口。
/// </summary>
internal static class ShellScriptRuntime
{
	/// <summary>平台当前是否具备模块级脚本执行能力。</summary>
	internal static bool IsAvailable
	{
		get
		{
			return ShellScriptHost.IsAvailable;
		}
	}

	internal static NotSupportedException CreateNotAvailable()
	{
		string message = string.Join(Environment.NewLine, new string[4]
		{
			"脚本执行能力未就绪：本进程加载不到 Roslyn 编译组件（Microsoft.CodeAnalysis.CSharp）。",
			"原厂用 CodeDom（CSharpCodeProvider.CompileAssemblyFromSource）内存编译，.NET 10 已移除该编译器，本模块改用 Roslyn 复现同一语义。",
			"宿主目录需随包提供 Microsoft.CodeAnalysis.dll / Microsoft.CodeAnalysis.CSharp.dll（当前 Release 载荷已包含）。",
			"已支持：int/int[]/float/float[]/string/string[]/byte 变量与 IMAGE（ScriptMethods 方法与生成属性两种访问）；ROI/POINT/POLYGON/pointset 尚未接入。"
		});
		return new NotSupportedException(message);
	}
}
