using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Calculator;

/// <summary>
/// 计算器模块（原厂 Calculation/CalculatorModule）。
///
/// 证据：
///   · 端口：modules/Calculation/CalculatorModule/CalculatorModule.xml:31-38
///     （ModuRunTime / ResultShow / ModuStatus / %var0%）；
///   · 参数协议：CalculatorModuleCs.decompiled.cs:150-154、180-235、275-406
///     （command#start / command#data / command#io / command#restvalue / command#large#*）；
///   · 默认变量 JSON：同文件 323（var0、Expression "0"、Initial 0、Type float）；
///   · 动态端口：原生字符串 <c>MyAlgorithm::DynamicIOInit</c>，参数页侧
///     CalculatorModuleControl.decompiled.cs:419-563（按变量项增删输出、按引用增删输入）；
///   · POINT 子字段：modules/Combination.xml:17-24（pointx/pointy）。
///
/// 实现范围：
///   1) 变量项以 JSON 持久化到同名参数（原厂参数页从 <c>module.Params["var0"]</c> 读回，
///      CalculatorModuleControl.decompiled.cs:313-336）；
///   2) 执行时按 Index 顺序求值，支持 float/int/string 与单变量 POINT；
///   3) Summation=True 时按 Initial 起累加，command#restvalue 清零（原厂 DoResetValue，
///      CalculatorModuleCs.decompiled.cs:129-144）；
///   4) 未取证的表达式/类型分支抛 NotSupportedException，不返回假成功。
/// </summary>
public class CalculatorModule : SevModule
{
	private static readonly string[] ReservedOutputs =
	{
		"ModuRunTime", "ModuStatus", "ResultShow"
	};

	/// <summary>
	/// 变量项清单（本方实现内部参数）：原厂把变量项放在 DynamicVmIO 端口与模型数据里，
	/// 本框架没有 DynamicVmIO 类型，额外用这个参数保证方案重开后仍能按名字重建动态端口。
	/// 每行一个变量项 JSON，不改变原厂可见参数面。
	/// </summary>
	private const string ItemsParam = "CalculatorItems";

	private static readonly Regex NamePattern = new Regex("^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$", RegexOptions.Compiled);

	private readonly List<CalculatorItem> _items = new List<CalculatorItem>();

	private readonly Dictionary<string, double> _accumulators = new Dictionary<string, double>(StringComparer.Ordinal);

	private readonly Dictionary<string, string> _largeBuffers = new Dictionary<string, string>(StringComparer.Ordinal);

	private readonly HashSet<string> _createdPorts = new HashSet<string>(StringComparer.Ordinal);

	public CalculatorModule(object param)
		: base(param, "CalculatorModule")
	{
	}

	/// <summary>原厂 <c>CalculatorModuleTool.IsContainsModel</c> / <c>IsDynamicModu</c>（decompiled.cs:243-246）。</summary>
	public override bool IsContainsModel => true;

	public override bool IsDynamicModu => true;

	protected override void OnModuleCreated()
	{
		LoadItemsFromOutputs();
		// 方案装载期 Outputs 尚不可用（Count==0），默认变量项交给 OnParamsRestored；
		// 新建模块此时声明包已提供 %var0%，补一条默认项供参数页显示。
		if (_items.Count == 0 && Outputs.Count > 0)
		{
			AddOrReplaceItem(CreateDefaultItem());
		}
		if (_items.Count > 0)
		{
			RebuildPorts();
		}
	}

	protected override void OnParamsRestored()
	{
		base.OnParamsRestored();
		LoadItemsFromOutputs();
		if (_items.Count == 0 && Outputs.Count > 0)
		{
			AddOrReplaceItem(CreateDefaultItem());
		}
		RebuildPorts(persist: false);
	}

	private static CalculatorItem CreateDefaultItem()
	{
		return new CalculatorItem
		{
			Name = "var0",
			Expression = "0",
			Initial = 0d,
			Summation = false,
			Index = 0,
			Type = "float"
		};
	}

	/// <summary>
	/// 命令参数消费：与原厂 <c>MyAlgorithm::SetParam</c> 的 command#* 分支同语义
	/// （CalculatorModuleCs.decompiled.cs:191-206、320-325、453-498）。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		base.OnParamChanged(key, value);
		HandleCommand(key, value == null ? null : Encoding.UTF8.GetBytes(value));
	}

	protected override void OnBinaryParamChanged(string key)
	{
		base.OnBinaryParamChanged(key);
		byte[] payload = TryGetBinaryParam(key, out byte[] data) ? data : null;
		HandleCommand(key, payload);
	}

	/// <summary>命令参数是一次性语义，不落盘；变量项参数（var0…）需要保留。</summary>
	protected override bool IsTransientParam(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return key.StartsWith("command#", StringComparison.Ordinal);
	}

	private void HandleCommand(string key, byte[] payload)
	{
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		if (string.Equals(key, CalculatorParam.ResetValueCommand, StringComparison.Ordinal))
		{
			_accumulators.Clear();
			return;
		}
		if (string.Equals(key, CalculatorParam.StartCommand, StringComparison.Ordinal))
		{
			_items.Clear();
			_accumulators.Clear();
			_largeBuffers.Clear();
			return;
		}
		if (string.Equals(key, CalculatorParam.DataCommand, StringComparison.Ordinal))
		{
			string json = DecodeText(payload);
			if (!string.IsNullOrWhiteSpace(json))
			{
				AddOrReplaceItem(CalculatorItem.FromJson(json));
			}
			return;
		}
		if (string.Equals(key, CalculatorParam.IoCommand, StringComparison.Ordinal))
		{
			RebuildPorts();
			return;
		}
		if (key.StartsWith("command#large#", StringComparison.Ordinal))
		{
			HandleLargeChunk(key, DecodeText(payload));
		}
	}

	private void HandleLargeChunk(string key, string text)
	{
		string[] parts = key.Split('#');
		if (parts.Length < 4)
		{
			return;
		}
		string stage = parts[2];
		string itemName = parts.Length > 3 ? parts[3] : string.Empty;
		if (string.IsNullOrEmpty(itemName))
		{
			return;
		}
		if (string.Equals(stage, "start", StringComparison.Ordinal))
		{
			_largeBuffers[itemName] = text;
			return;
		}
		if (!_largeBuffers.TryGetValue(itemName, out string buffer))
		{
			buffer = string.Empty;
		}
		buffer += text;
		if (string.Equals(stage, "end", StringComparison.Ordinal))
		{
			_largeBuffers.Remove(itemName);
			if (!string.IsNullOrWhiteSpace(buffer))
			{
				AddOrReplaceItem(CalculatorItem.FromJson(buffer));
			}
			return;
		}
		_largeBuffers[itemName] = buffer;
	}

	private static string DecodeText(byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(payload).TrimEnd('\0');
	}

	private void AddOrReplaceItem(CalculatorItem item)
	{
		ValidateItem(item);
		int existing = _items.FindIndex(candidate => string.Equals(candidate.Name, item.Name, StringComparison.Ordinal));
		if (existing >= 0)
		{
			_items[existing] = item;
		}
		else
		{
			if (item.Index < 0)
			{
				item.Index = _items.Count;
			}
			_items.Add(item);
		}
		_items.Sort((left, right) => left.Index.CompareTo(right.Index));
		// 原厂参数页按 module.Params[<输出名去百分号>] 读回变量项（CalculatorModuleControl.decompiled.cs:323），
		// 因此变量项必须以同名参数持久化，而不是只存在内存里。
		SetParamValue(item.Name, item.ToJson());
		PersistItems();
	}

	private void PersistItems()
	{
		SetParamValue(ItemsParam, string.Join("\n", _items.Select(item => item.ToJson()).ToArray()));
	}

	private void ValidateItem(CalculatorItem item)
	{
		if (item == null || string.IsNullOrWhiteSpace(item.Name))
		{
			throw new InvalidOperationException("计算器变量项缺少 Name");
		}
		if (item.Name.Length > 32 || !NamePattern.IsMatch(item.Name))
		{
			throw new InvalidOperationException(
				$"计算器变量名无效（原厂规则：1..32 字符，中文/字母/数字/下划线）：{item.Name}");
		}
		if (string.IsNullOrWhiteSpace(item.Expression))
		{
			item.Expression = "0";
		}
	}

	private void LoadItemsFromOutputs()
	{
		_items.Clear();
		if (TryGetParam(ItemsParam, out string list) && !string.IsNullOrWhiteSpace(list))
		{
			foreach (string line in list.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
			{
				try
				{
					CalculatorItem item = CalculatorItem.FromJson(line);
					if (!_items.Any(existing => string.Equals(existing.Name, item.Name, StringComparison.Ordinal)))
					{
						_items.Add(item);
					}
				}
				catch (Exception)
				{
					// 损坏的变量项不阻断其余项恢复；执行时会按剩余项运行。
				}
			}
		}
		foreach (SevIO output in Outputs)
		{
			if (output == null || ReservedOutputs.Contains(output.Name))
			{
				continue;
			}
			string name = StripPercent(output.Name);
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			if (_items.Any(item => string.Equals(item.Name, name, StringComparison.Ordinal)))
			{
				continue;
			}
			CalculatorItem item = null;
			if (TryGetParam(name, out string json) && !string.IsNullOrWhiteSpace(json))
			{
				try
				{
					item = CalculatorItem.FromJson(json);
				}
				catch (Exception)
				{
					item = null;
				}
			}
			if (item == null)
			{
				item = new CalculatorItem
				{
					Name = name,
					Expression = "0",
					Initial = 0d,
					Summation = false,
					Index = _items.Count,
					Type = string.IsNullOrEmpty(output.TypeName) ? "float" : output.TypeName
				};
			}
			ValidateItem(item);
			_items.Add(item);
		}
		_items.Sort((left, right) => left.Index.CompareTo(right.Index));
	}

	private static string StripPercent(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		return name.StartsWith("%", StringComparison.Ordinal) && name.EndsWith("%", StringComparison.Ordinal)
			? name.Substring(1, name.Length - 2)
			: name;
	}

	public override void ExecuteModule()
	{
		if (_items.Count == 0)
		{
			AddOrReplaceItem(CreateDefaultItem());
			RebuildPorts();
		}
		Stopwatch watch = Stopwatch.StartNew();
		Dictionary<string, double> numericValues = new Dictionary<string, double>(StringComparer.Ordinal);
		Dictionary<string, string> stringValues = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, (double X, double Y)> pointValues = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
		List<string> display = new List<string>();
		bool success = true;
		string error = null;
		foreach (CalculatorItem item in _items)
		{
			try
			{
				if (string.Equals(item.Type, "POINT", StringComparison.Ordinal))
				{
					(double X, double Y) point = EvaluatePoint(item, numericValues, stringValues, pointValues);
					pointValues[item.Name] = point;
					numericValues[item.Name] = point.X;
					display.Add(item.Name + "=(" + Format(point.X) + "," + Format(point.Y) + ")");
					PublishItem(item, point.X, point.Y);
					continue;
				}
				if (string.Equals(item.Type, "string", StringComparison.Ordinal))
				{
					string text = CalculatorExpression.EvaluateString(
						item.Expression,
						(type, name, index) => ResolveNumeric(type, name, index, numericValues, stringValues, pointValues),
						(type, name, index) => ResolveString(name, index, stringValues));
					stringValues[item.Name] = text;
					display.Add(item.Name + "=" + text);
					PublishItem(item, text);
					continue;
				}
				double value = CalculatorExpression.Evaluate(
					item.Expression,
					(type, name, index) => ResolveNumeric(type, name, index, numericValues, stringValues, pointValues));
				if (item.Summation)
				{
					double baseValue = _accumulators.TryGetValue(item.Name, out double accumulated) ? accumulated : item.Initial;
					value = baseValue + value;
					_accumulators[item.Name] = value;
				}
				double output = string.Equals(item.Type, "int", StringComparison.Ordinal)
					? Math.Round(value, MidpointRounding.AwayFromZero)
					: value;
				numericValues[item.Name] = output;
				display.Add(item.Name + "=" + Format(output));
				PublishItem(item, output);
			}
			catch (NotSupportedException)
			{
				throw;
			}
			catch (Exception ex)
			{
				success = false;
				error = ex.Message;
				display.Add(item.Name + "=ERR");
				if (string.Equals(item.Type, "POINT", StringComparison.Ordinal))
				{
					PublishItem(item, 0d, 0d);
				}
				else if (string.Equals(item.Type, "string", StringComparison.Ordinal))
				{
					PublishItem(item, string.Empty);
				}
				else
				{
					PublishItem(item, 0d);
				}
				break;
			}
		}
		watch.Stop();
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)watch.Elapsed.TotalMilliseconds });
		string resultShow = success ? string.Join("; ", display) : "ERR: " + error;
		PublishOutputValue(RequireOutput("ResultShow"), new object[] { resultShow });
		ReportedResultOk = success;
	}

	private (double X, double Y) EvaluatePoint(CalculatorItem item,
		Dictionary<string, double> numericValues, Dictionary<string, string> stringValues,
		Dictionary<string, (double X, double Y)> pointValues)
	{
		if (!CalculatorExpression.TryParseSingleVariable(item.Expression, out string type, out string name, out int index))
		{
			throw new NotSupportedException(
				$"计算器 POINT 变量 {item.Name} 的表达式不是单个变量占位符，复合点表达式未取证，未实现：{item.Expression}");
		}
		if (!string.Equals(type, "POINT", StringComparison.Ordinal))
		{
			throw new NotSupportedException(
				$"计算器 POINT 变量 {item.Name} 引用了非 POINT 类型 {type}，未取证，未实现");
		}
		if (index >= 0)
		{
			throw new NotSupportedException(
				$"计算器 POINT 变量 {item.Name} 使用了下标 [{index}]，POINT 下标语义未取证，未实现");
		}
		if (pointValues.TryGetValue(name, out (double X, double Y) local))
		{
			return local;
		}
		SevIO port = FindInputPort(name)
			?? throw new InvalidOperationException($"计算器 POINT 变量 {item.Name} 引用的输入端口不存在：{name}");
		if (port.RelateIO == null && index < 0)
		{
			throw new InvalidOperationException($"计算器 POINT 变量 {item.Name} 引用的输入端口未连接：{name}");
		}
		SevIO xLeaf = port.Children["pointx"] ?? port.Children["PointX"];
		SevIO yLeaf = port.Children["pointy"] ?? port.Children["PointY"];
		if (xLeaf == null || yLeaf == null)
		{
			throw new InvalidOperationException($"计算器 POINT 变量 {item.Name} 引用的端口不是 POINT 组合：{name}");
		}
		double x = ToDouble(xLeaf.GetValue(ExecuteCount, 0));
		double y = ToDouble(yLeaf.GetValue(ExecuteCount, 0));
		if (index == 0)
		{
			return (x, 0);
		}
		if (index == 1)
		{
			return (0, y);
		}
		return (x, y);
	}

	private double ResolveNumeric(string type, string name, int index,
		Dictionary<string, double> numericValues, Dictionary<string, string> stringValues,
		Dictionary<string, (double X, double Y)> pointValues)
	{
		if (pointValues.TryGetValue(name, out (double X, double Y) point))
		{
			return index == 1 ? point.Y : point.X;
		}
		if (numericValues.TryGetValue(name, out double local))
		{
			return local;
		}
		if (stringValues.TryGetValue(name, out string textValue))
		{
			if (double.TryParse(textValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
			{
				return parsed;
			}
			throw new InvalidOperationException($"计算器变量 {name} 是字符串，无法参与数值运算");
		}
		SevIO port = FindInputPort(name)
			?? throw new InvalidOperationException($"计算器表达式引用的输入端口不存在：{name}");
		if (port.RelateIO == null)
		{
			throw new InvalidOperationException($"计算器表达式引用的输入端口未连接：{name}");
		}
		object value = port.GetValue(ExecuteCount, Math.Max(0, index));
		if (value == null && port.Children.Count > 0)
		{
			SevIO leaf = port.Children.FirstOrDefault();
			value = leaf?.GetValue(ExecuteCount, 0);
		}
		if (value == null)
		{
			throw new InvalidOperationException($"计算器表达式引用的输入端口本轮无值：{name}");
		}
		if (value is string text)
		{
			if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
			{
				return parsed;
			}
			throw new InvalidOperationException($"计算器输入 {name} 的字符串值无法转为数值：{text}");
		}
		return ToDouble(value);
	}

	private string ResolveString(string name, int index, Dictionary<string, string> stringValues)
	{
		if (stringValues.TryGetValue(name, out string local))
		{
			return local;
		}
		SevIO port = FindInputPort(name)
			?? throw new InvalidOperationException($"计算器表达式引用的输入端口不存在：{name}");
		if (port.RelateIO == null)
		{
			throw new InvalidOperationException($"计算器表达式引用的输入端口未连接：{name}");
		}
		object value = port.GetValue(ExecuteCount, Math.Max(0, index));
		return value == null ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture);
	}

	private SevIO FindInputPort(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		SevIO port = Inputs[name];
		if (port != null)
		{
			return port;
		}
		port = Inputs.GetIO(name);
		if (port != null)
		{
			return port;
		}
		int separator = name.LastIndexOfAny(new[] { '.', '/', '\\' });
		if (separator >= 0 && separator + 1 < name.Length)
		{
			string leafName = name.Substring(separator + 1);
			return Inputs[leafName] ?? Inputs.GetIO(leafName);
		}
		return null;
	}

	private static double ToDouble(object value)
	{
		if (value == null)
		{
			throw new InvalidOperationException("计算器输入值为空");
		}
		if (value is double doubleValue)
		{
			return doubleValue;
		}
		if (value is float floatValue)
		{
			return floatValue;
		}
		if (value is int intValue)
		{
			return intValue;
		}
		if (value is long longValue)
		{
			return longValue;
		}
		if (value is bool boolValue)
		{
			return boolValue ? 1d : 0d;
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private void PublishItem(CalculatorItem item, double numeric)
	{
		SevIO port = EnsurePort(item);
		PublishOutputValue(port, new object[] { item.Type == "int" ? (object)(int)numeric : (object)(float)numeric });
	}

	private void PublishItem(CalculatorItem item, string text)
	{
		SevIO port = EnsurePort(item);
		PublishOutputValue(port, new object[] { text });
	}

	private void PublishItem(CalculatorItem item, double x, double y)
	{
		SevIO port = EnsurePort(item);
		SevIO xLeaf = port.Children["pointx"] ?? port.Children["PointX"];
		SevIO yLeaf = port.Children["pointy"] ?? port.Children["PointY"];
		if (xLeaf == null || yLeaf == null)
		{
			throw new InvalidOperationException($"计算器 POINT 变量 {item.Name} 的输出端口缺少 pointx/pointy 子端口");
		}
		PublishOutputValue(xLeaf, new object[] { (float)x });
		PublishOutputValue(yLeaf, new object[] { (float)y });
	}

	private SevIO EnsurePort(CalculatorItem item)
	{
		string canonical = "%" + item.Name + "%";
		string typeName = string.Equals(item.Type, "POINT", StringComparison.Ordinal) ? "POINT" : item.Type;
		SevIO port = Outputs[canonical] ?? Outputs[item.Name];
		if (port == null && string.Equals(item.Name, "var0", StringComparison.Ordinal))
		{
			// 声明包里的首个动态变量端口（CalculatorModule.xml:36）。
			port = Outputs["%var0%"];
		}
		if (port != null && !string.Equals(port.TypeName, typeName, StringComparison.OrdinalIgnoreCase))
		{
			Outputs.Remove(port);
			port = null;
		}
		if (port == null)
		{
			port = new SevIO
			{
				Name = canonical,
				TypeName = typeName,
				Root = this,
				Parent = this,
				Index = item.Index
			};
			if (string.Equals(typeName, "POINT", StringComparison.Ordinal))
			{
				SevIO xLeaf = new SevIO { Name = "pointx", TypeName = "float", Root = this, Parent = port };
				SevIO yLeaf = new SevIO { Name = "pointy", TypeName = "float", Root = this, Parent = port };
				port.Children.Add(xLeaf);
				port.Children.Add(yLeaf);
			}
			Outputs.Add(port);
			_createdPorts.Add(canonical);
		}
		return port;
	}

	private void RebuildPorts(bool persist = true)
	{
		HashSet<string> names = new HashSet<string>(_items.Select(item => "%" + item.Name + "%"), StringComparer.Ordinal);
		foreach (string created in _createdPorts.ToList())
		{
			if (!names.Contains(created))
			{
				SevIO port = Outputs[created];
				if (port != null)
				{
					Outputs.Remove(port);
				}
				_createdPorts.Remove(created);
			}
		}
		foreach (CalculatorItem item in _items)
		{
			EnsurePort(item);
			if (!persist)
			{
				continue;
			}
			string json = item.ToJson();
			if (!TryGetParam(item.Name, out string existing) || !string.Equals(existing, json, StringComparison.Ordinal))
			{
				SetParamValue(item.Name, json);
			}
		}
		if (persist)
		{
			PersistItems();
		}
	}

	/// <summary>
	/// 模型数据：原厂 <c>GetModel</c>/<c>ImportModel</c> 把变量项序列化为
	/// <c>CalculatorModelData/ItemsData</c>（CalculatorModuleCs.decompiled.cs:275-406）。
	/// 本实现用同一 JSON 列表做等价序列化，供撤销重做/模型导入使用。
	/// </summary>
	public override byte[] GetModel()
	{
		StringBuilder builder = new StringBuilder();
		builder.Append("<CalculatorModel>");
		foreach (CalculatorItem item in _items)
		{
			builder.Append("<Item>");
			builder.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(item.ToJson())));
			builder.Append("</Item>");
		}
		builder.Append("</CalculatorModel>");
		return Encoding.UTF8.GetBytes(builder.ToString());
	}

	public override void ImportModel(object model)
	{
		byte[] data = model as byte[];
		if (data == null || data.Length == 0)
		{
			// 原厂 ImportModel(null) 写入默认变量项（CalculatorModuleCs.decompiled.cs:320-325）。
			_items.Clear();
			AddOrReplaceItem(CreateDefaultItem());
			RebuildPorts();
			return;
		}
		string xml = Encoding.UTF8.GetString(data);
		MatchCollection matches = Regex.Matches(xml, "<Item>(.*?)</Item>", RegexOptions.Singleline);
		_items.Clear();
		foreach (Match match in matches)
		{
			string base64 = match.Groups[1].Value.Trim();
			if (string.IsNullOrEmpty(base64))
			{
				continue;
			}
			string json = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
			AddOrReplaceItem(CalculatorItem.FromJson(json));
		}
		RebuildPorts();
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"计算器缺少输出端口 {portName}（检查 CalculatorModule.xml 声明）");
	}

	private static string Format(double value)
	{
		return value.ToString("0.############", CultureInfo.InvariantCulture);
	}
}
