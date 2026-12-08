using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.FormatModule;

/// <summary>
/// 格式化模块（原厂 Logic/FormatModule）。
///
/// 执行语义（用户手册 13.14.7 + 反编译 FormatModuleControl/Apps.XmlParser.ParamTab/Format.cs）：
///   1) StringInput 存 JSON 规格（见 <see cref="FormatLogic"/> 头注释）；
///   2) 规格里的占位符 &lt;type:varN(...)&gt; 对应输入端口 varN（Format.cs:1684 按 FilterList 顺序建立 var0..varN）；
///   3) 每行数据求值后输出一条字符串（format_out 为 string 数组，手册「格式化结果 string 型，代表返回每条参数格式化后的结果」）；
///   4) 行间结束符/分隔符 DelimDelimiter 仅在行自身没有结束符时补（手册 13.14.7「结束符&分隔符」）。
/// 参数通道：StringInput（二进制 UTF-8，Format.cs:721 GetParamUnit / :1668 OkExcute 写回）。
/// </summary>
public class FormatModuleModule : SevModule
{
	private const int MaxVarIndex = 1024;

	private readonly Dictionary<int, object> _values = new Dictionary<int, object>();

	public FormatModuleModule(object param)
		: base(param, "FormatModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();
		_values.Clear();

		TryGetBinaryParam(FormatLogic.ParamKey, out byte[] binary);
		TryGetParam(FormatLogic.ParamKey, out string text);
		FormatSpec spec = FormatLogic.Parse(binary, text);

		string[] rows = FormatLogic.Evaluate(spec, ReadVariable);

		PublishOutputValue(Outputs["format_out"], new object[] { rows });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { 1 });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>
	/// 取占位符下标对应的输入值：输入端口名 var{N}（原厂 Format.cs:1684 起以 var0、var1… 命名并绑定 RelateIO）。
	/// 未连接或读不到值时返回 null（由求值侧输出空串，与原厂「订阅未连接不判错」一致）。
	/// </summary>
	private object ReadVariable(int index)
	{
		if (index < 0 || index > MaxVarIndex)
		{
			throw new NotSupportedException($"格式化占位符下标 {index} 超出支持范围 0..{MaxVarIndex}");
		}
		if (_values.TryGetValue(index, out object cached))
		{
			return cached;
		}
		SevIO io = Inputs["var" + index.ToString(System.Globalization.CultureInfo.InvariantCulture)];
		object value = io?.GetValue(uint.MaxValue, 0);
		_values[index] = value;
		return value;
	}
}
