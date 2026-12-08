using System;

namespace SunEyeVision.Tool.ShellModule;

/// <summary>
/// 脚本执行能力闸口。
///
/// 取证结论（2026-12，本仓库全树检索 Script/Compile/Roslyn/Python）：
/// 1) C# 脚本：原厂 <c>ShellModule</c> 包自带 ScriptComponent.dll / Script.Algorithm.dll / Script.Methods.dll /
///    Script.Support.dll（Roslyn 编译 ShellCodeFile.cs → 加载 → 调 IProcessMethods.Process）；
///    本产品只在 <c>framework/SunEyeVision.GlobalScript/Host/RemoteLoader.cs:255</c> 有 Roslyn 编译，
///    但那是「全局脚本」专用：固定输出 GlobalUserScript.dll、契约是 IScriptMethods/IProcessMethods，
///    没有模块级输入输出变量绑定，不能直接给模块脚本复用。
/// 2) Python 脚本：原厂 <c>PyShellModule</c> 包自带 libShTool.pyd + shell.py + ioHelper.py（CPython 解释器）；
///    本产品全树无 IronPython / Python.Runtime / pythonnet / .pyd 依赖（libs/ 下只有 halcon）。
/// 因此这里显式声明能力缺失：执行入口抛 <see cref="NotSupportedException"/> 并写清依赖，
/// 不返回伪造的成功结果、不写伪造的输出端口。
/// </summary>
internal static class ShellScriptRuntime
{
	/// <summary>平台当前是否具备模块级脚本执行能力（取证结论：不具备）。</summary>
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
			"已支持：int/int[]/float/float[]/string/string[]/byte 变量；IMAGE/ROI/POINT 等图形类型尚未接入脚本变量桥。"
		});
		return new NotSupportedException(message);
	}
}
