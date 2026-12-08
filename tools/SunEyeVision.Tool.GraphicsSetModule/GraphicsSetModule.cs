using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.Log;

namespace SunEyeVision.Tool.GraphicsSetModule;

/// <summary>
/// 图形收集模块（原厂 Logic/GraphicsSetModule）。
///
/// 参数通道：<c>UpdateIOData</c> 描述「本模块按图形列表生成的输出端口表」
/// （反编译 GroupDisplayParamForGraphicsSet.SetIOInfoToModule:86-138 写入；
/// native CMyAlgorithmManager::GetParam 0x18000b620 读出；LoadModuleData 0x18000bce0 把保存项
/// <c>IoDataName</c> 映射回 <c>UpdateIOData</c>）。
/// 本产品没有服务端，界面侧改为写同名<b>字符串</b>参数（见 ParamTab/GroupDisplayParamForGraphicsSet），
/// 因此这里按字符串读取（原厂经 IUserBytesData 写 UTF8 字节，内容一致）。
///
/// 执行语义（手册 13.14.17）：图形本身来自订阅，模块只做「把订阅值搬到自己的端口 + 汇总状态」：
/// 1) 没有图形（Clear）时不产出任何图形端口，执行成功；
/// 2) 逐个图形把其叶子端口的订阅源值复制到自己的同名端口；
/// 3) 状态端口 = 订阅的目标状态值，未订阅目标状态时输出 1（区域直接输出，手册说明）。
/// 模块状态/耗时由执行引擎统一上报，本模块不重复发布。
/// </summary>
public class GraphicsSetModuleTool : SevModule
{
	// 原厂模块契约：反射创建只传 proInfo 单参（SevModuleSet.CreateModuleToolReCore）。
	public GraphicsSetModuleTool(object param)
		: base(param, "GraphicsSetModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string raw = ReadUpdateIOData();
		List<GraphicsSetEntry> entries = GraphicsSetLogic.Parse(raw);
		if (entries.Count == 0)
		{
			// 原厂写 "Clear"：没有配置图形，模块照常返回 OK（不产出结果字段）。
			LogHelper.Info("图形收集：未配置任何图形（UpdateIOData=Clear），本轮无图形输出");
			watch.Stop();
			return;
		}

		int copiedLeaves = 0;
		foreach (GraphicsSetEntry entry in entries)
		{
			copiedLeaves += CopyGraphics(entry);
			PublishStatus(entry);
		}

		watch.Stop();
		LogHelper.Info($"图形收集执行完成：图形={entries.Count}，复制参数={copiedLeaves}，耗时={watch.Elapsed.TotalMilliseconds:F1}ms");
	}

	private string ReadUpdateIOData()
	{
		if (TryGetParam("UpdateIOData", out string text))
		{
			return text;
		}
		// 兼容原厂二进制落库：IUserBytesData 同键读取 UTF8 字节。
		if (TryGetBinaryParam("UpdateIOData", out byte[] bytes) && bytes != null && bytes.Length > 0)
		{
			return SunEyeVision.Util.StringUtil.UTF8GetString(bytes);
		}
		return null;
	}

	/// <summary>复制一个图形的所有叶子端口，返回实际复制的叶子数量。</summary>
	private int CopyGraphics(GraphicsSetEntry entry)
	{
		int copied = 0;
		if (entry.IsText)
		{
			// 文本图形：每个特征在原厂是独立的顶层输出端口（AddExcutedAfter 里逐 Filter 加到 Outputs）。
			foreach (GraphicsSetLeaf leaf in entry.Leaves)
			{
				SevIO port = RequireGraphicsPort(leaf.Name, entry);
				copied += CopyFromSource(port, null);
			}
			return copied;
		}

		SevIO combinationPort = FindCombinationPort(entry);
		for (int i = 0; i < entry.Leaves.Count; i++)
		{
			GraphicsSetLeaf leaf = entry.Leaves[i];
			SevIO child = combinationPort.Children[i];
			SevIO source = child.RelateIO;
			if (source == null && combinationPort.RelateIO != null)
			{
				// 按区域订阅：整组组合端口关联到上游组合，叶子按同序号对应（原厂 RelateTab 的按区域方式）。
				SevIO combinationSource = combinationPort.RelateIO;
				if (i < combinationSource.Children.Count)
				{
					source = combinationSource.Children[i];
				}
			}
			if (source == null)
			{
				LogHelper.Info($"图形收集跳过未订阅的图形参数:{entry.PortType}.{leaf.Name}");
				continue;
			}
			copied += CopyFromSource(child, source);
		}
		return copied;
	}

	private SevIO FindCombinationPort(GraphicsSetEntry entry)
	{
		foreach (SevIO port in Outputs)
		{
			if (port == null || port.IsLeafNode || port.Children.Count != entry.Leaves.Count)
			{
				continue;
			}
			bool match = true;
			for (int i = 0; i < entry.Leaves.Count; i++)
			{
				if (!string.Equals(port.Children[i].Name, entry.Leaves[i].Name, StringComparison.Ordinal))
				{
					match = false;
					break;
				}
			}
			if (match)
			{
				return port;
			}
		}
		throw DynamicPortGap(entry.PortType + "（" + entry.Leaves[0].Name + " …）");
	}

	private SevIO RequireGraphicsPort(string portName, GraphicsSetEntry entry)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw DynamicPortGap(entry.PortType + "." + portName);
		}
		return port;
	}

	/// <summary>
	/// 图形端口缺失时的统一报错：原厂端口由界面按图形列表动态创建并在加载时经 DynamicOutData 重建；
	/// 本产品引擎侧（SevEngineWorld）没有新增端口能力，方案重开后动态端口不会恢复。
	/// 这里显式拒绝，避免「参数页有图形、运行却静默无输出」。
	/// </summary>
	private static Exception DynamicPortGap(string detail)
	{
		return new NotSupportedException(
			"图形收集的输出端口缺失：" + detail +
			"。原厂由界面动态创建端口并在加载时重建（native GraphicsSetModule.dll LoadModuleData 0x18000bce0 读取 DynamicOutData），" +
			"本产品引擎侧尚无新增端口能力（SevEngineWorld 只有 FillPorts/RelatePorts），动态图形端口无法持久化恢复");
	}

	/// <summary>把订阅源的值复制到目标端口，返回写入的字段数（0 表示源无值）。</summary>
	private int CopyFromSource(SevIO target, SevIO explicitSource)
	{
		SevIO source = explicitSource ?? target.RelateIO;
		if (source == null)
		{
			return 0;
		}
		int count = source.GetCurValueCount();
		if (count > 0)
		{
			object[] payload = new object[count];
			for (int i = 0; i < count; i++)
			{
				payload[i] = source.GetValue(ExecuteCount, i);
			}
			PublishOutputValue(target, payload);
			return count;
		}
		object single = source.GetValue(ExecuteCount, 0);
		if (single == null)
		{
			return 0;
		}
		PublishOutputValue(target, new object[] { single });
		return 1;
	}

	/// <summary>状态端口：订阅了目标状态就取它的值，否则 1（手册：目标状态为空/未订阅时直接输出区域）。</summary>
	private void PublishStatus(GraphicsSetEntry entry)
	{
		SevIO statusPort = Outputs[entry.StatusName];
		if (statusPort == null)
		{
			throw DynamicPortGap("Status（" + entry.StatusName + "）");
		}
		int status = 1;
		if (statusPort.RelateIO != null)
		{
			object raw = statusPort.RelateIO.GetValue(ExecuteCount, 0);
			if (raw != null)
			{
				string statusText = Convert.ToString(raw, System.Globalization.CultureInfo.InvariantCulture);
				if (!int.TryParse(statusText, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out status))
				{
					throw new InvalidOperationException($"图形收集状态端口 {entry.StatusName} 的订阅值 \"{raw}\" 不是整数");
				}
			}
		}
		PublishOutputValue(statusPort, new object[] { status });
	}
}
