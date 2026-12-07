using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.BoxMerge;

/// <summary>
/// Box 融合模块（原厂 SplitCombination/IMVSBoxMergeModu）。
///
/// 端口与参数声明沿用原厂包（IMVSBoxMergeModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：多 Box + 标签 → 按重叠率/中心距判定融合关系 → 多 Box 顶点最小包围 Box + 标签规则 → 融合 Box 数组。
/// 参数键与原生模块一致：MergeMethod / OverlapThresh / DxThresh / DyThresh / BoxMergeType / SplitChar /
/// PrioritySortType（IMVSBoxMergeModuAlgorithm.xml）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class BoxMergeModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public BoxMergeModule(object param)
		: base(param, "IMVSBoxMergeModu")
	{
	}

	public override void ExecuteModule()
	{
		double[] centerX = ReadInputDoubleArray("roicenterx");
		double[] centerY = ReadInputDoubleArray("roicentery");
		double[] width = ReadInputDoubleArray("roiwidth");
		double[] height = ReadInputDoubleArray("roiheight");
		double[] angle = ReadInputDoubleArray("roiangle");
		if (centerX.Length != centerY.Length || centerX.Length != width.Length || centerX.Length != height.Length || centerX.Length != angle.Length)
		{
			throw new InvalidOperationException(
				$"Box 融合输入 Box 字段长度不一致：X={centerX.Length}、Y={centerY.Length}、W={width.Length}、H={height.Length}、A={angle.Length}");
		}

		int count = centerX.Length;
		string[] labels = ReadInputStringArray("BoxLabel");
		if (labels.Length != 0 && labels.Length != 1 && labels.Length != count)
		{
			throw new InvalidOperationException($"Box 融合标签数 {labels.Length} 与 Box 数 {count} 不匹配");
		}

		List<BoxMergeInput> boxes = new List<BoxMergeInput>(count);
		for (int i = 0; i < count; i++)
		{
			boxes.Add(new BoxMergeInput
			{
				CenterX = centerX[i],
				CenterY = centerY[i],
				Width = width[i],
				Height = height[i],
				Angle = angle[i],
				Label = labels.Length == 0 ? string.Empty : labels[labels.Length == 1 ? 0 : i]
			});
		}

		int splitChar = ReadInt("SplitChar");
		char separator = BoxMergeAlgorithm.SplitCharacter(splitChar);
		string[] priorityTokens = ReadInputStringArray("FlawPriority");
		BoxMergeOptions options = new BoxMergeOptions
		{
			MergeMethod = ReadInt("MergeMethod"),
			OverlapThreshPercent = ReadDouble("OverlapThresh"),
			DxThresh = ReadDouble("DxThresh"),
			DyThresh = ReadDouble("DyThresh"),
			BoxMergeType = ReadInt("BoxMergeType"),
			SplitChar = splitChar,
			PrioritySortType = ReadInt("PrioritySortType"),
			FlawPriority = string.Join(separator.ToString(), priorityTokens)
		};

		List<BoxMergeResult> merged = BoxMergeAlgorithm.Run(boxes, options);

		PublishInt("MergeBoxNum", merged.Count);
		string[] mergedLabels = new string[merged.Count];
		for (int i = 0; i < merged.Count; i++)
		{
			mergedLabels[i] = merged[i].Label;
		}
		PublishStringArray("MergeBoxLabel", mergedLabels);
		PublishFloatArray("MergeBoxCenterX", ConvertAll(merged, item => item.CenterX));
		PublishFloatArray("MergeBoxCenterY", ConvertAll(merged, item => item.CenterY));
		PublishFloatArray("MergeBoxWidth", ConvertAll(merged, item => item.Width));
		PublishFloatArray("MergeBoxHeight", ConvertAll(merged, item => item.Height));
		PublishFloatArray("MergeBoxAngle", ConvertAll(merged, item => item.Angle));
	}

	private static double[] ConvertAll(List<BoxMergeResult> merged, Func<BoxMergeResult, double> selector)
	{
		double[] values = new double[merged.Count];
		for (int i = 0; i < merged.Count; i++)
		{
			values[i] = selector(merged[i]);
		}
		return values;
	}

	private double[] ReadInputDoubleArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"Box 融合缺少输入端口 {portName}（检查 IMVSBoxMergeModu.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				return Array.Empty<double>();
			}
			object single = io.GetValue(ExecuteCount, 0);
			if (single == null)
			{
				return Array.Empty<double>();
			}
			return new[] { Convert.ToDouble(single, CultureInfo.InvariantCulture) };
		}
		double[] values = new double[count];
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(ExecuteCount, i);
			if (value == null)
			{
				throw new InvalidOperationException($"Box 融合输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		return values;
	}

	private string[] ReadInputStringArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"Box 融合缺少输入端口 {portName}（检查 IMVSBoxMergeModu.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				return Array.Empty<string>();
			}
			object single = io.GetValue(ExecuteCount, 0);
			return single == null ? Array.Empty<string>() : new[] { single.ToString() };
		}
		string[] values = new string[count];
		for (int i = 0; i < count; i++)
		{
			object value = io.GetValue(ExecuteCount, i);
			values[i] = value?.ToString() ?? string.Empty;
		}
		return values;
	}

	private void PublishFloatArray(string portName, double[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = (float)values[i];
		}
		PublishOutputValue(io, payload);
	}

	private void PublishStringArray(string portName, string[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = values[i] ?? string.Empty;
		}
		PublishOutputValue(io, payload);
	}

	private void PublishInt(string portName, int value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { value });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException($"Box 融合缺少输出端口 {portName}（检查 IMVSBoxMergeModu.xml 声明）");
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"Box 融合缺少参数 {key}（检查 IMVSBoxMergeModuAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"Box 融合参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key), MidpointRounding.AwayFromZero);
	}
}
