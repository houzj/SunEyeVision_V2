using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.DataAnalysis;

/// <summary>
/// 数据分析模块（原厂 Communication/DataAnalysisModule）。
///
/// 证据：
///   · 端口：modules/Communication/DataAnalysisModule/DataAnalysisModule.xml:26-36
///     （输入 Analysis/string；输出 ModuRunTime/float、ModuStatus/int；动态 Output 由参数建立）；
///   · 参数：DataAnalysisModuleAlgorithm.xml:3-10（AnalysisType=0、Separator=","）；
///     AlgorithmTab.xml:11-170（AnalysisType 0/1/2、Separator 枚举、PyScriptPath、AsciiToHex；
///     隐藏输出声明 OutputField，见 DataAnalysisModuleControl.decompiled.cs:418-435）；
///   · 参数键（原生字符串表）：AnalysisType / Separator / OutputField / PyScriptPath / AsciiToHex / BytesData；
///   · 脚本方式：原生 <c>CMyAlgorithmManager::ProcessScript</c> 取 <c>getOutputParam</c> 与
///     <c>handleMessage</c>，只接受 int/float/string 三类；
///     脚本正文见 modules/Communication/DataAnalysisModule/Receive.py:6-41。
///
/// 实现范围：
///   1) AnalysisType=1（脚本解析）按原厂随包脚本执行，脚本返回字典映射到动态输出；
///   2) AnalysisType=0（文本解析）按 OutputField 声明拆分 Separator 文本并逐项转换；
///   3) AnalysisType=2（字节解析）按 BytesData 规则切片，按 ABCD/BADC/DCBA/CDAB 重排后
///      以高字节在前解释 int/float，string 按 UTF-8；
///   4) 脚本缺失/编译失败/入口缺失/返回值非法、声明为空、文本项数不符都显式失败（rule-015）。
/// </summary>
public class DataAnalysisModule : SevModule
{
	private const string ModuleTypeName = "DataAnalysisModule";

	private const string InputAnalysis = "Analysis";

	private const string OutputRunTime = "ModuRunTime";

	private const string OutputStatus = "ModuStatus";

	private readonly HashSet<string> _createdPorts = new HashSet<string>(StringComparer.Ordinal);

	public DataAnalysisModule(object param)
		: base(param, ModuleTypeName)
	{
	}

	public override bool IsDynamicModu => true;

	/// <summary>模块声明包目录（随包 Receive.py 也在这里）。</summary>
	private static string ModulePackageDirectory => Path.Combine(
		AppContext.BaseDirectory, "Module(sp)", "x64", "Communication", ModuleTypeName);

	protected override void OnModuleCreated()
	{
		RebuildPortsFromParams();
	}

	protected override void OnParamsRestored()
	{
		base.OnParamsRestored();
		RebuildPortsFromParams();
	}

	public override void ExecuteModule()
	{
		SevIO runTimePort = Outputs[OutputRunTime] ?? throw new InvalidOperationException(
			"数据分析缺少输出端口 ModuRunTime（检查 DataAnalysisModule.xml 声明）");
		SevIO statusPort = Outputs[OutputStatus] ?? throw new InvalidOperationException(
			"数据分析缺少输出端口 ModuStatus（检查 DataAnalysisModule.xml 声明）");
		SevIO analysisPort = Inputs[InputAnalysis] ?? throw new InvalidOperationException(
			"数据分析缺少输入端口 Analysis（检查 DataAnalysisModule.xml 声明）");

		Stopwatch watch = Stopwatch.StartNew();
		try
		{
			DataAnalysisRequest request = DataAnalysisLogic.ParseRequest(
				key => TryGetParam(key, out string value) ? value : null,
				key => TryGetBinaryParam(key, out byte[] value) ? value : null);

			object raw = analysisPort.GetValue(ExecuteCount, 0);
			DataAnalysisLogic.NormalizeInput(raw, out string text, out byte[] bytes);

			switch (request.Mode)
			{
				case DataAnalysisMode.Script:
					// Analysis 端口声明为 string：原厂把输入文本直接交给 handleMessage（Receive.py 的 info 就是十六进制文本）。
					// 仅当上游真的给到字节数组时，才按字节转成十六进制文本。
					ExecuteScript(request, raw is byte[] ? DataAnalysisLogic.ToHex(bytes) : text);
					break;
				case DataAnalysisMode.Text:
					ExecuteText(request, text);
					break;
				case DataAnalysisMode.Byte:
					ExecuteByte(request, bytes);
					break;
				default:
					throw new InvalidOperationException("数据分析 AnalysisType 未取证：" + (int)request.Mode);
			}

			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(statusPort, new object[] { 1 });
			ReportedResultOk = true;
		}
		catch (Exception)
		{
			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(statusPort, new object[] { 0 });
			ReportedResultOk = false;
			throw;
		}
	}

	private void ExecuteScript(DataAnalysisRequest request, string hexText)
	{
		DataAnalysisScriptResult result = DataAnalysisScriptRunner.Run(
			request.ScriptPath, ModulePackageDirectory, hexText);

		EnsureOutputs(result.Declared);
		// 脚本声明即动态输出定义，按原厂 OutputField 格式回写，方案重开后仍能重建端口。
		string field = DataAnalysisLogic.FormatOutputField(result.Declared);
		if (!string.Equals(request.OutputField, field, StringComparison.Ordinal))
		{
			// 运行期发现脚本声明变化：写回参数但不把方案标记成「已修改」（原厂只在参数页确认时写）。
			SetRuntimeParamValue(DataAnalysisLogic.ParamOutputField, field);
		}

		foreach (DataAnalysisOutput output in result.Declared)
		{
			SevIO port = RequireOutput(output.Name);
			if (result.Values.TryGetValue(output.Name, out object value))
			{
				PublishOutputValue(port, new[] { value });
				continue;
			}
			// 声明了但脚本未返回：按原厂默认值输出（Receive.py 声明 outPut3 但示例只返回两项）。
			PublishOutputValue(port, new[] { CreateDefaultValue(output.Type) });
		}
	}

	private void ExecuteText(DataAnalysisRequest request, string text)
	{
		List<DataAnalysisOutput> outputs = DataAnalysisLogic.ParseOutputField(request.OutputField);
		if (outputs.Count == 0)
		{
			throw new InvalidOperationException(
				"文本解析未声明输出参数：请在参数页新增输出项（参数 OutputField 为空）");
		}
		EnsureOutputs(outputs);
		Dictionary<string, object> values = DataAnalysisLogic.ParseText(text, request.Separator, outputs);
		foreach (DataAnalysisOutput output in outputs)
		{
			PublishOutputValue(RequireOutput(output.Name), new[] { values[output.Name] });
		}
	}

	private void ExecuteByte(DataAnalysisRequest request, byte[] bytes)
	{
		List<DataByteRule> rules = DataAnalysisLogic.ParseByteRules(request.BytesData);
		if (rules.Count == 0)
		{
			throw new InvalidOperationException(
				"字节解析未声明输出参数：请在参数页新增输出项并填写起止位置（参数 BytesData 为空）");
		}
		List<DataAnalysisOutput> outputs = new List<DataAnalysisOutput>(rules.Count);
		foreach (DataByteRule rule in rules)
		{
			outputs.Add(new DataAnalysisOutput(rule.Name, rule.Type));
		}
		EnsureOutputs(outputs);
		Dictionary<string, object> values = DataAnalysisLogic.ParseBytes(bytes, request.AsciiToHex, rules);
		foreach (DataAnalysisOutput output in outputs)
		{
			PublishOutputValue(RequireOutput(output.Name), new[] { values[output.Name] });
		}
	}

	private void RebuildPortsFromParams()
	{
		try
		{
			DataAnalysisRequest request = DataAnalysisLogic.ParseRequest(
				key => TryGetParam(key, out string value) ? value : null,
				key => TryGetBinaryParam(key, out byte[] value) ? value : null);
			List<DataAnalysisOutput> outputs;
			if (request.Mode == DataAnalysisMode.Byte)
			{
				outputs = new List<DataAnalysisOutput>();
				foreach (DataByteRule rule in DataAnalysisLogic.ParseByteRules(request.BytesData))
				{
					outputs.Add(new DataAnalysisOutput(rule.Name, rule.Type));
				}
			}
			else
			{
				// 脚本方式的动态输出同样持久化在 OutputField（原厂参数页 ProtocolOutputParam.SetIOParams）。
				outputs = DataAnalysisLogic.ParseOutputField(request.OutputField);
			}
			// 声明为空时同样调用：移除本方创建过的动态输出，保留固定端口。
			EnsureOutputs(outputs);
		}
		catch (Exception)
		{
			// 装载期声明不完整不阻断方案打开；执行时会按当前参数给出明确错误（rule-015 的失败点在 ExecuteModule）。
		}
	}

	private void EnsureOutputs(IReadOnlyList<DataAnalysisOutput> outputs)
	{
		HashSet<string> declared = new HashSet<string>(StringComparer.Ordinal);
		foreach (DataAnalysisOutput output in outputs)
		{
			if (string.Equals(output.Name, OutputRunTime, StringComparison.Ordinal)
				|| string.Equals(output.Name, OutputStatus, StringComparison.Ordinal))
			{
				throw new InvalidOperationException("动态输出名与固定端口重名：" + output.Name);
			}
			declared.Add(output.Name);
			string typeName = output.TypeName;
			SevIO port = Outputs[output.Name];
			if (port != null && !string.Equals(port.TypeName, typeName, StringComparison.OrdinalIgnoreCase))
			{
				Outputs.Remove(port);
				_createdPorts.Remove(output.Name);
				port = null;
			}
			if (port == null)
			{
				port = new SevIO
				{
					Name = output.Name,
					TypeName = typeName,
					Root = this,
					Parent = this
				};
				Outputs.Add(port);
				_createdPorts.Add(output.Name);
			}
		}
		foreach (string created in new List<string>(_createdPorts))
		{
			if (declared.Contains(created))
			{
				continue;
			}
			SevIO port = Outputs[created];
			if (port != null)
			{
				Outputs.Remove(port);
			}
			_createdPorts.Remove(created);
		}
	}

	private SevIO RequireOutput(string name)
	{
		return Outputs[name] ?? throw new InvalidOperationException(
			"数据分析缺少动态输出端口 " + name + "（检查 OutputField/BytesData 声明）");
	}

	private static object CreateDefaultValue(DataValueType type)
	{
		switch (type)
		{
			case DataValueType.Int:
				return 0;
			case DataValueType.Float:
				return 0f;
			case DataValueType.String:
				return string.Empty;
			default:
				throw new InvalidOperationException("未知动态输出类型：" + (int)type);
		}
	}
}
