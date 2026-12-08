using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Log;

namespace SunEyeVision.Tool.PointSetMODU_STD;

/// <summary>
/// 点集模块（原厂 Logic/PointSetMODU_STD）。
///
/// 参数通道（反编译 PointSet.cs:409-446 <c>SetParamUnit</c>）：
/// <c>Data1..Data16 = Name#PointN#0|1</c>，另有 <c>LoopEnabled</c>（手册 13.14.12「循环使能」）。
/// 行启用状态另有原厂 UserData[DataN] = <c>"vis,isPoint,displayIndex"</c>（PointSet.cs:139-170），
/// 本包读取它只为排序，不写回（界面侧写入，见 ParamTab/PointSet.cs）。
///
/// 执行语义：
/// 1) 按参数取启用的行，按显示序号排序；
/// 2) 逐行读取输入组合端口 PointN 的两个子端口（X / Y）；
/// 3) 循环使能关闭时覆盖输出，开启时把本次点追加到累积点集（新的一轮流程开始时清空）；
/// 4) 输出组合端口 <c>Points Assemble</c> 的 PointX / PointY 数组（原厂 PointSetMODU_STD.xml Output）。
/// 模块状态/耗时由执行引擎统一上报（SevExecutionEngine.ReportModuleState），本模块不重复发布。
/// </summary>
public class PointSetMODU_STDTool : SevModule
{
	private readonly List<float> _accumulatedX = new List<float>();

	private readonly List<float> _accumulatedY = new List<float>();

	private uint _lastExecuteCount;

	private bool _hasLastExecuteCount;

	// 原厂模块契约：反射创建只传 proInfo 单参（SevModuleSet.CreateModuleToolReCore）。
	public PointSetMODU_STDTool(object param)
		: base(param, "PointSetMODU_STD")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		List<PointSetEntry> entries = ReadEntries();
		bool loopEnabled = ReadLoopEnabled();
		bool isNewRun = IsNewRun();

		List<float> x = new List<float>();
		List<float> y = new List<float>();
		int visibleCount = 0;
		int usedCount = 0;
		foreach (PointSetEntry entry in entries)
		{
			if (!entry.Visible)
			{
				continue;
			}
			visibleCount++;
			if (!TryReadPoint(entry, out float px, out float py))
			{
				// 未连接/无值的行跳过：原厂对非必填点未连接时的行为无静态证据，
				// 这里按「跳过该点」处理并在日志留痕，避免整条流程因可选项被判 NG。
				LogHelper.Info($"点集跳过未连接的行:{entry.ParamName}({entry.InputPort})");
				continue;
			}
			x.Add(px);
			y.Add(py);
			usedCount++;
		}

		if (PointSetLogic.ShouldAppend(loopEnabled, isNewRun))
		{
			_accumulatedX.AddRange(x);
			_accumulatedY.AddRange(y);
		}
		else
		{
			_accumulatedX.Clear();
			_accumulatedY.Clear();
			_accumulatedX.AddRange(x);
			_accumulatedY.AddRange(y);
		}

		if (_accumulatedX.Count == 0)
		{
			throw new InvalidOperationException("点集没有可用输入：请至少连接一个已启用的点");
		}

		PublishPointArray("Points Assemble", "PointX", _accumulatedX);
		PublishPointArray("Points Assemble", "PointY", _accumulatedY);

		watch.Stop();
		LogHelper.Info($"点集执行完成：启用行={visibleCount}，本次取到={usedCount}，累积={_accumulatedX.Count}，循环使能={loopEnabled}，耗时={watch.Elapsed.TotalMilliseconds:F1}ms");
	}

	private List<PointSetEntry> ReadEntries()
	{
		List<PointSetEntry> entries = new List<PointSetEntry>(PointSetLogic.MaxPointCount);
		for (int i = 1; i <= PointSetLogic.MaxPointCount; i++)
		{
			string paramName = "Data" + i.ToString(CultureInfo.InvariantCulture);
			if (!TryGetParam(paramName, out string raw) || string.IsNullOrEmpty(raw))
			{
				continue;
			}
			PointSetEntry entry = PointSetLogic.ParseEntry(paramName, raw);
			entry.DisplayIndex = i;
			if (GetSevIOUserData(paramName, out string userData) && PointSetLogic.TryParseUserData(userData, out bool visible, out _, out int displayIndex))
			{
				// 界面维护的启用位与显示序号优先（与原厂 GetParamUnit 一致：UserData 命中即按它走）。
				entry.Visible = visible;
				entry.DisplayIndex = displayIndex;
			}
			entries.Add(entry);
		}
		return PointSetLogic.Order(entries);
	}

	private bool ReadLoopEnabled()
	{
		return TryGetParam("LoopEnabled", out string text)
			&& !string.IsNullOrEmpty(text)
			&& text.Trim().Equals("True", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 是否为「新一轮流程」的首次执行。
	/// 原厂循环复位由 Group 的循环索引驱动；本包端口里没有循环索引，
	/// 因此按流程执行号变化判定（SevExecutionEngine 每轮流程 ExecuteCount+1，同一轮内不变）。
	/// 若声明包里存在 LoopIndex 输入且已连接，则优先用它（0 表示新一轮）。
	/// </summary>
	private bool IsNewRun()
	{
		SevIO loopIndex = Inputs["LoopIndex"];
		if (loopIndex != null && loopIndex.RelateIO != null)
		{
			object raw = loopIndex.GetValue(ExecuteCount, 0);
			if (PointSetLogic.TryToDouble(raw, out double value))
			{
				return value == 0.0;
			}
		}
		bool newRun = !_hasLastExecuteCount || _lastExecuteCount != ExecuteCount;
		_lastExecuteCount = ExecuteCount;
		_hasLastExecuteCount = true;
		return newRun;
	}

	/// <summary>原厂 UserData[DataN] 的行状态；本产品经 UserData 同名键保存。</summary>
	private bool GetSevIOUserData(string key, out string text)
	{
		text = null;
		byte[] raw = UserData[key];
		if (raw == null || raw.Length == 0)
		{
			return false;
		}
		text = SunEyeVision.Util.StringUtil.UTF8GetString(raw);
		return true;
	}

	/// <summary>
	/// 读一行点：输入组合端口 PointN 的两个子端口按声明顺序（X / Y）。
	/// 端口未连接或本轮无值时返回 false。
	/// 上游给数组（同一端口多个点）时抛 <see cref="NotSupportedException"/>：
	/// 原厂对「数组输入展平」的行为无静态证据，不做猜测。
	/// </summary>
	private bool TryReadPoint(PointSetEntry entry, out float x, out float y)
	{
		x = 0f;
		y = 0f;
		SevIO port = Inputs[entry.InputPort];
		if (port == null)
		{
			throw new InvalidOperationException($"点集缺少输入端口 {entry.InputPort}（检查 PointSetMODU_STD.xml 声明）");
		}
		if (port.Children.Count < 2)
		{
			throw new InvalidOperationException($"点集输入端口 {entry.InputPort} 的子端口不足 2 个（应为 X/Y）");
		}
		SevIO xIo = port.Children[0];
		SevIO yIo = port.Children[1];
		if (xIo.RelateIO == null && yIo.RelateIO == null)
		{
			return false;
		}
		if (xIo.GetCurValueCount() > 1 || yIo.GetCurValueCount() > 1)
		{
			throw new NotSupportedException($"点集输入 {entry.InputPort} 是数组（多点），原厂展平规则未取证，暂不支持");
		}
		object rawX = xIo.GetValue(ExecuteCount, 0);
		object rawY = yIo.GetValue(ExecuteCount, 0);
		if (rawX == null || rawY == null)
		{
			return false;
		}
		if (!PointSetLogic.TryToDouble(rawX, out double dx) || !PointSetLogic.TryToDouble(rawY, out double dy))
		{
			throw new InvalidOperationException($"点集输入 {entry.InputPort} 的值不是数值（X={rawX}、Y={rawY}）");
		}
		x = (float)dx;
		y = (float)dy;
		return true;
	}

	private void PublishPointArray(string portName, string childName, List<float> values)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"点集缺少输出端口 {portName}（检查 PointSetMODU_STD.xml 声明）");
		}
		SevIO child = port.Children[childName];
		if (child == null)
		{
			throw new InvalidOperationException($"点集输出 {portName} 缺少子端口 {childName}");
		}
		object[] payload = new object[values.Count];
		for (int i = 0; i < values.Count; i++)
		{
			payload[i] = values[i];
		}
		PublishOutputValue(child, payload);
	}
}
