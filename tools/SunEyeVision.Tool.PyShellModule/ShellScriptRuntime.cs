using System;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// 脚本执行能力闸口。
///
/// 取证结论（2026-12，本仓库全树检索 Script/Compile/Roslyn/Python）：
/// 1) Python：原厂 <c>PyShellModule</c> 包自带 libShTool.pyd + shell.py + ioHelper.py + ShellOperate.py
///    （CPython 解释器 + IoHelper 变量桥接，脚本入口 Process(inHandle,outHandle)）；
///    本产品全树无 IronPython / Python.Runtime / pythonnet / .pyd 依赖（libs/ 下只有 halcon）。
/// 2) C# 脚本：原厂 ShellModule 侧才是 Roslyn（ScriptComponent/Script.Support）；
///    本产品只在 <c>framework/SunEyeVision.GlobalScript/Host/RemoteLoader.cs:255</c> 有 Roslyn 编译，
///    但那是全局脚本专用（固定输出 GlobalUserScript.dll + IScriptMethods 契约），无模块级变量绑定。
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
			"脚本执行能力未具备：本产品尚无 Python 解释器，也无模块级 C# 脚本宿主。",
			"原厂实现：PyShellModule 用 libShTool.pyd（CPython，脚本入口 Process(inHandle,outHandle) + ioHelper.IoHelper 读写模块/全局/局部变量）；ShellModule 用 ScriptComponent/Script.Support（Roslyn 编译 → 反射调用 IProcessMethods.Process）。",
			"本产品现状：全树无 IronPython/Python.Runtime/pythonnet/.pyd 依赖；仅 framework/SunEyeVision.GlobalScript/Host/RemoteLoader.cs:255 有 Roslyn 编译，且只服务全局脚本（固定输出 GlobalUserScript.dll + IScriptMethods 契约），无模块级变量绑定。",
			"需主线补：①Python 运行时（CPython/pythonnet + ioHelper/IoHelper 变量桥接 + Process 返回值判定）；②模块级 C# 脚本宿主（Roslyn 编译到内存程序集 + Init/Process 调用 + 变量读写绑定 + 编译错误回传 CompileResult）。",
			"本模块已落地：参数通道（AddInputParam/AddOutputParam/ShellContent/ScriptRefrence/CompileResult）、动态输入输出端口、结果声明（ModuRunTime/ModuStatus）。",
			"脚本能力接通前，本模块在流程中执行将保持此失败。"
		});
		return new NotSupportedException(message);
	}
}
