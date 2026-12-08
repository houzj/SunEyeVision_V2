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
			return false;
		}
	}

	internal static NotSupportedException CreateNotAvailable()
	{
		string message = string.Join(Environment.NewLine, new string[6]
		{
			"脚本执行能力未具备：本产品尚无模块级 C# 脚本宿主，也无 Python 解释器。",
			"原厂实现：ShellModule 用 ScriptComponent/Script.Support（Roslyn 编译 Script.Support\\ShellCodeFile.cs → 反射调用 IProcessMethods.Process）；PyShellModule 用 libShTool.pyd（CPython，脚本入口 Process(inHandle,outHandle)）。",
			"本产品现状：仅 framework/SunEyeVision.GlobalScript/Host/RemoteLoader.cs:255 具备 Roslyn 编译，但仅服务于全局脚本（固定输出 GlobalUserScript.dll + IScriptMethods 契约），无模块级变量绑定；全树无 Python 运行时依赖。",
			"需主线补：①模块级 C# 脚本宿主（Roslyn 编译到内存程序集 + Init/Process 调用 + 输入输出变量读写绑定 + 编译错误回传 CompileResult）；②Python 运行时（CPython/pythonnet + ioHelper/IoHelper 变量桥接）。",
			"本模块已落地：参数通道（AddInputParam/AddOutputParam/ShellContent/ScriptRefrence/CompileResult）、动态输入输出端口、结果声明（ModuRunTime/ModuStatus/ResultShow）。",
			"脚本能力接通前，本模块在流程中执行将保持此失败。"
		});
		return new NotSupportedException(message);
	}
}
