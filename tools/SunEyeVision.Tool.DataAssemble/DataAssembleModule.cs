using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataAssemble;

/// <summary>
/// 数据组装模块（原厂 Communication/DataAssembleModule）。
///
/// 证据：
///   · 端口：modules/Communication/DataAssembleModule/DataAssembleModule.xml:26-36
///     （无固定输入；输出 ModuRunTime/float、ModuStatus/int、AssembleResult/string、AssembleResultHex/byte）；
///   · 参数：DataAssembleModuleAlgorithm.xml:3-14（AssembleType=0、Separator=","、SubscribeField 空）；
///     AlgorithmTab.xml:9-106（AssembleType 0/1、Separator 枚举、PyScriptPath；订阅输入列表）；
///   · 动态输入：DataAssembleModuleControl.decompiled.cs:227-267（名称 \r 写入 SubscribeField，
///     类型 int/float/string，默认 string）；
///   · 脚本方式：原生 <c>CMyAlgorithmManager::ProcessScript</c> 取 <c>packMessage</c>，
///     脚本正文见 modules/Communication/DataAssembleModule/Send.py:8-31。
///
/// 实现范围：
///   1) AssembleType=0（文本组装）按 SubscribeField 顺序用 Separator 连接，同时输出 UTF-8 字节；
///   2) AssembleType=1（脚本组装）按原厂约定把输入值列表字面量交给 packMessage，返回字节写 AssembleResultHex；
///   3) 输入端口按 SubscribeField 建立/复用；类型用内部参数 AssembleInputTypes 持久化；
///   4) 脚本缺失/编译失败/入口缺失/返回非法、输入端口缺失都显式失败（rule-015）。
/// </summary>
public class DataAssembleModule : SevModule
{
	private const string ModuleTypeName = "DataAssembleModule";

	private const string OutputRunTime = "ModuRunTime";

	private const string OutputStatus = "ModuStatus";

	private const string OutputResult = "AssembleResult";

	private const string OutputResultHex = "AssembleResultHex";

	private readonly HashSet<string> _createdInputs = new HashSet<string>(StringComparer.Ordinal);

	public DataAssembleModule(object param)
		: base(param, ModuleTypeName)
	{
	}

	public override bool IsDynamicModu => true;

	private static string ModulePackageDirectory => Path.Combine(
		AppContext.BaseDirectory, "Module(sp)", "x64", "Communication", ModuleTypeName);

	protected override void OnModuleCreated()
	{
		RebuildInputsFromParams();
	}

	protected override void OnParamsRestored()
	{
		base.OnParamsRestored();
		RebuildInputsFromParams();
	}

	public override void ExecuteModule()
	{
		SevIO runTimePort = Outputs[OutputRunTime] ?? throw new InvalidOperationException(
			"数据组装缺少输出端口 ModuRunTime（检查 DataAssembleModule.xml 声明）");
		SevIO statusPort = Outputs[OutputStatus] ?? throw new InvalidOperationException(
			"数据组装缺少输出端口 ModuStatus（检查 DataAssembleModule.xml 声明）");
		SevIO resultPort = Outputs[OutputResult] ?? throw new InvalidOperationException(
			"数据组装缺少输出端口 AssembleResult（检查 DataAssembleModule.xml 声明）");
		SevIO resultHexPort = Outputs[OutputResultHex] ?? throw new InvalidOperationException(
			"数据组装缺少输出端口 AssembleResultHex（检查 DataAssembleModule.xml 声明）");

		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			DataAssembleRequest request = DataAssembleLogic.ParseRequest(
				key => TryGetParam(key, out string value) ? value : null);
			List<DataAssembleInput> inputs = DataAssembleLogic.ParseInputs(
				request.SubscribeField,
				TryGetParam(DataAssembleLogic.ParamInputTypes, out string types) ? types : null);
			List<string> values = ReadInputValues(inputs);

			DataAssembleScriptResult assembled;
			if (request.Mode == DataAssembleMode.Script)
			{
				if (inputs.Count == 0)
				{
					throw new InvalidOperationException(
						"脚本组装未配置输入参数：请在参数页新增输入项（参数 SubscribeField 为空）");
				}
				assembled = DataAssembleScriptRunner.Run(request.ScriptPath, ModulePackageDirectory, values);
			}
			else
			{
				assembled = DataAssembleLogic.AssembleText(values, request.Separator);
			}

			PublishOutputValue(resultPort, new object[] { assembled.Text ?? string.Empty });
			PublishOutputValue(resultHexPort, new object[] { assembled.Payload ?? Array.Empty<byte>() });
			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(statusPort, new object[] { 1 });
			ReportedResultOk = true;
		}
		catch (Exception)
		{
			watch.Stop();
			PublishOutputValue(resultPort, new object[] { string.Empty });
			PublishOutputValue(resultHexPort, new object[] { Array.Empty<byte>() });
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(statusPort, new object[] { 0 });
			ReportedResultOk = false;
			throw;
		}
	}

	private List<string> ReadInputValues(IReadOnlyList<DataAssembleInput> inputs)
	{
		List<string> values = new List<string>(inputs.Count);
		foreach (DataAssembleInput input in inputs)
		{
			SevIO port = Inputs[input.Name] ?? throw new InvalidOperationException(
				"数据组装缺少订阅输入端口 " + input.Name + "（检查 SubscribeField 声明）");
			object value = port.GetValue(ExecuteCount, 0);
			values.Add(DataAssembleLogic.ToScriptText(value, port.TypeName));
		}
		return values;
	}

	private void RebuildInputsFromParams()
	{
		try
		{
			DataAssembleRequest request = DataAssembleLogic.ParseRequest(
				key => TryGetParam(key, out string value) ? value : null);
			List<DataAssembleInput> inputs = DataAssembleLogic.ParseInputs(
				request.SubscribeField,
				TryGetParam(DataAssembleLogic.ParamInputTypes, out string types) ? types : null);
			if (inputs.Count == 0 && _createdInputs.Count == 0)
			{
				// 构造期参数尚未恢复：不写空的类型参数，避免覆盖方案里的值。
				return;
			}
			EnsureInputs(inputs);
		}
		catch (Exception)
		{
			// 装载期声明不完整不阻断方案打开；执行时会按当前参数给出明确错误（rule-015 的失败点在 ExecuteModule）。
		}
	}

	private void EnsureInputs(IReadOnlyList<DataAssembleInput> inputs)
	{
		HashSet<string> declared = new HashSet<string>(StringComparer.Ordinal);
		List<DataAssembleInput> effective = new List<DataAssembleInput>(inputs.Count);
		foreach (DataAssembleInput input in inputs)
		{
			declared.Add(input.Name);
			string typeName = input.TypeName;
			SevIO port = Inputs[input.Name];
			if (port != null && DataAssembleLogic.IsSupportedInputType(port.TypeName))
			{
				// 方案里已存在的端口类型优先（原厂类型保存在模块 IO 模型里，SubscribeField 只存名字）。
				typeName = port.TypeName;
			}
			else if (port != null)
			{
				Inputs.Remove(port);
				_createdInputs.Remove(input.Name);
				port = null;
			}
			if (port == null)
			{
				port = new SevIO
				{
					Name = input.Name,
					TypeName = typeName,
					Root = this,
					Parent = this
				};
				Inputs.Add(port);
				_createdInputs.Add(input.Name);
			}
			effective.Add(new DataAssembleInput(input.Name, typeName));
		}
		foreach (string created in new List<string>(_createdInputs))
		{
			if (declared.Contains(created))
			{
				continue;
			}
			SevIO port = Inputs[created];
			if (port != null)
			{
				Inputs.Remove(port);
			}
			_createdInputs.Remove(created);
		}
		string formatted = DataAssembleLogic.FormatInputTypes(effective);
		if (!TryGetParam(DataAssembleLogic.ParamInputTypes, out string existing)
			|| !string.Equals(existing, formatted, StringComparison.Ordinal))
		{
			// 运行期按已有端口补类型：写回参数但不把方案标记成「已修改」。
			SetRuntimeParamValue(DataAssembleLogic.ParamInputTypes, formatted);
		}
	}
}
