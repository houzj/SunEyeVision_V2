using System;
using System.Text;
using SunEyeVision.Controls.Interface;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Core;

/// <summary>
/// 模块脚本（ShellModule / PyShellModule）变量通道：方案级全局变量模块与流程/组的局部变量模块。
///
/// 证据（2026-12-09 反编译，原件在 VisionMaster4.4.0/Applications/Module(sp)/x64/Logic/）：
/// - 原厂 <c>Script.Methods.ScriptMethods.GlobalVariableModule</c> 是 <c>new VarModule(13000, 模块 ID)</c>
///   （<c>Script.Methods.decompiled.cs:954</c>）；<c>LocalVariable</c> 取 <c>Algorithm.GetLocalVarModuleID</c>
///   （同文件 :961-978），底层对应 <c>Shell_GetLocalVarModuleByID(nModuleID, ref nVarModuleID)</c>
///   （<c>Script.Algorithm.decompiled.cs:5171</c>）。
/// - 读写落在 <c>Shell_SetVarValueString / Shell_GetVarValueString(nModuleID, nVarModuleID, name, ...)</c>
///   （<c>Script.Algorithm.decompiled.cs:5177/5180</c>，托管实现在同文件 :5680/5689）。
/// - 本侧变量表由 <c>GlobalVariableModule</c> 承载，脚本取值通道键是 <c>GlobalScipt-&lt;名&gt;</c>：
///   读 <c>VariableManager.cs:1784</c>、写 :1804；模块侧字符串参数入口
///   <c>SevGlobalVariableModule.cs:212</c>、二进制参数入口 :275，两侧最终都进
///   <c>HandleSetValue</c>（同文件 :915-938，变量不存在时抛 <c>IMVS_EC_PARAM</c>，与原厂失败口径一致）。
/// </summary>
public static class SevScriptVariableChannel
{
	/// <summary>方案级全局变量模块 ID（原厂 <c>ToolControl.xaml.cs:72</c> globalVarID = 13000）。</summary>
	public const uint GlobalVariableModuleId = 13000u;

	/// <summary>通道不可用时的错误码（原厂 <c>VarAlgorithm</c> 空名/空值同样返回该值，:5684）。</summary>
	public const int NotAvailable = -536870911;

	private const string ScriptValuePrefix = "GlobalScipt-";

	/// <summary>
	/// 读变量字符串：成功返回 0 并给出值，否则返回错误码（原厂 <c>GetVarValueString</c> 失败返回非 0，
	/// 脚本侧 <c>VarModule.GetValue</c> 据此返回 null，<c>Script.Methods.decompiled.cs:2927-2935</c>）。
	/// </summary>
	public static int ReadValue(uint varModuleId, string name, out string value)
	{
		value = null;
		if (varModuleId == 0u || string.IsNullOrEmpty(name))
		{
			return NotAvailable;
		}
		SevModule module = FindModule(varModuleId);
		if (module == null)
		{
			return NotAvailable;
		}
		if (!module.ParamBinary.TryGetValue(ScriptValuePrefix + name, out byte[] bytes) || bytes == null)
		{
			return NotAvailable;
		}
		value = StringUtil.UTF8GetString(bytes);
		return 0;
	}

	/// <summary>
	/// 写变量字符串：成功返回 0。写入走变量模块的二进制参数入口，由模块按变量类型解析后回写变量表
	/// （原厂 <c>SetVarValueString</c> 同样由 ShellSDK 按变量实际类型写入，<c>Script.Algorithm.decompiled.cs:5680</c>）。
	/// 变量不存在时返回 <c>IMVS_EC_PARAM</c>，不静默新建变量。
	/// </summary>
	public static int WriteValue(uint varModuleId, string name, string value)
	{
		if (varModuleId == 0u || string.IsNullOrEmpty(name))
		{
			return NotAvailable;
		}
		SevModule module = FindModule(varModuleId);
		if (module == null)
		{
			return NotAvailable;
		}
		string key = ScriptValuePrefix + name;
		module.ParamBinary[key] = Encoding.UTF8.GetBytes(value ?? string.Empty);
		try
		{
			module.NotifyBinaryParamChanged(key);
		}
		catch (SevCoreException exception)
		{
			return exception.errorCode != 0 ? exception.errorCode : NotAvailable;
		}
		return 0;
	}

	/// <summary>
	/// 取当前模块所属流程或组的局部变量模块 ID。
	/// 原厂 <c>LocalVariable</c> 在流程/组没有局部变量模块时返回 null（<c>Script.Methods.decompiled.cs:961-978</c>），
	/// 本侧只查不建，未建时返回 false。
	/// </summary>
	public static bool TryResolveLocalModuleId(SevModule owner, out uint varModuleId)
	{
		varModuleId = 0u;
		if (owner == null)
		{
			return false;
		}
		object cursor = owner.Parent;
		while (cursor is SevModule parent)
		{
			if (parent is SevModuleSet set && (set is ISevProcedure || set is ISevGroup))
			{
				ISevModule local = set.AddOrGetLocalVariableModule();
				if (local == null)
				{
					return false;
				}
				varModuleId = local.ID;
				return true;
			}
			cursor = parent.Parent;
		}
		return false;
	}

	private static SevModule FindModule(uint moduleId)
	{
		SevSolution solution = SevSolution.Instance;
		return solution == null ? null : ((ISevEngineGraph)solution).FindModule(moduleId);
	}
}
