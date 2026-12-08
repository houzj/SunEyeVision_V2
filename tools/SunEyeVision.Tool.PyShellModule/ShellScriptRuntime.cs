namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// 脚本执行能力闸口（模块级 Python 解释器）。
///
/// 取证（2026-12，原厂 Logic/PyShellModule 目录实测）：原厂包内是
/// <c>libShTool.pyd</c> + <c>ShellOperate.py</c> + <c>ioHelper.py</c> + <c>组合数据类型字段定义.py</c> + <c>shell.py</c>，
/// 宿主 <c>PyShellModule.dll</c> 用 CPython C API（Py_CompileStringExFlags / Py_BuildValue）进程内执行，
/// 解释器位于 <c>ModuleProxy/x64</c>（python37.dll + Lib + DLLs）。
///
/// 本产品用 pythonnet 在进程内嵌 CPython，脚本契约（Process(data) + ioHelper/libShTool）与原厂一致；
/// 能力判定只看解释器是否可加载（见 <see cref="PythonScriptHost"/>），不做静默降级。
/// </summary>
internal static class ShellScriptRuntime
{
	/// <summary>模块级 Python 脚本执行能力是否具备（解释器可加载即具备）。</summary>
	internal static bool IsAvailable
	{
		get
		{
			return PythonScriptHost.IsAvailable;
		}
	}

	/// <summary>不可用原因（含运行时定位指引）。</summary>
	internal static string UnavailableReason
	{
		get
		{
			return PythonScriptHost.InitError;
		}
	}
}
