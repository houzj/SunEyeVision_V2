using System;
using System.Collections.Generic;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// Python 脚本模块（原厂 Logic/PyShellModule）。
///
/// 落地范围（本包）：
/// 1) 模块声明与端口：Base/Input2(InputImage)/Input/Output(ModuRunTime/ModuStatus)/TransmitInfo，
///    与 <c>modules/Logic/PyShellModule/PyShellModule.xml</c> 一致；
/// 2) 参数通道：AddInputParam / AddOutputParam / ShellContent / ScriptRefrence / CompileResult
///    （见 <see cref="ShellScriptIoTable"/>）；
/// 3) 执行入口：先按参数校验变量与端口的一致性（配置错误按 InvalidOperationException 报），
///    再因平台缺 Python 运行时抛 <see cref="NotSupportedException"/>(<see cref="ShellScriptRuntime"/>)。
///
/// 不伪造执行结果：解释器接通前不写任何输出端口（含 ModuStatus），由失败态呈现 NG。
/// </summary>
public class PyShellModuleModule : SevModule
{
	public PyShellModuleModule(object param)
		: base(param, "PyShellModule")
	{
	}

	public override void ExecuteModule()
	{
		List<ShellScriptIoRow> inputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.InputParamKey));
		List<ShellScriptIoRow> outputs = ShellScriptIoTable.Parse(ReadBinaryParamOrNull(ShellScriptIoTable.OutputParamKey));
		outputs.RemoveAll(row => ShellScriptIoTable.IsReservedOutput(row.Name));

		string script = ShellScriptIoTable.DecodeText(ReadBinaryParamOrNull(ShellScriptIoTable.ScriptContentKey));
		if (script.Trim().Length == 0)
		{
			throw new InvalidOperationException("Python 脚本模块未配置脚本内容（参数 ShellContent），请先在参数页编写脚本");
		}

		List<string> missing = ShellScriptIoTable.FindMissingPorts(inputs, name => Inputs[name] != null);
		missing.AddRange(ShellScriptIoTable.FindMissingPorts(outputs, name => Outputs[name] != null));
		if (missing.Count > 0)
		{
			throw new InvalidOperationException($"脚本变量与模块端口不一致，缺少端口：{string.Join(",", missing.ToArray())}");
		}

		throw ShellScriptRuntime.CreateNotAvailable();
	}

	/// <summary>读二进制参数；未写过时返回 null（等价原厂参数缺省，不当作读取失败）。</summary>
	private byte[] ReadBinaryParamOrNull(string key)
	{
		return TryGetBinaryParam(key, out byte[] value) ? value : null;
	}
}
