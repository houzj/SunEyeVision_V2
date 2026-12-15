using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.BoxFilter;

/// <summary>
/// Box 过滤模块（原厂 SplitCombination/IMVSBoxFilterModule）。
///
/// 端口与参数声明沿用原厂包（IMVSBoxFilterModule.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：二值掩膜 + Box 数组 → 每个 Box 内 255 像素占比 → 低于最小重叠率的 Box 剔除 → 保留 Box 及原始索引。
/// 参数键与原生模块一致：MinOverlap（IMVSBoxFilterModuleAlgorithm.xml）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class BoxFilterModule : SevModule
{
	private const uint Mono8PixelFormat = 17301505u;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public BoxFilterModule(object param)
		: base(param, "IMVSBoxFilterModule")
	{
	}

	public override void ExecuteModule()
	{
		ImageData mask = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (mask?.ImageBuffer == null)
		{
			throw new InvalidOperationException("Box 过滤未取到二值掩膜图像（InputImage.InImage）");
		}
		if (mask.DetailedPixelFormat != Mono8PixelFormat)
		{
			throw new NotSupportedException($"Box 过滤当前只迁移了 Mono8 输入（输入像素格式 {mask.DetailedPixelFormat}）");
		}

		double[] centerX = ReadInputArray("roicenterx");
		double[] centerY = ReadInputArray("roicentery");
		double[] width = ReadInputArray("roiwidth");
		double[] height = ReadInputArray("roiheight");
		double[] angle = ReadInputArray("roiangle");
		int count = centerX.Length;
		if (centerX.Length != centerY.Length || centerX.Length != width.Length || centerX.Length != height.Length || centerX.Length != angle.Length)
		{
			throw new InvalidOperationException(
				$"Box 过滤输入 Box 字段长度不一致：X={centerX.Length}、Y={centerY.Length}、W={width.Length}、H={height.Length}、A={angle.Length}");
		}

		List<BoxFilterBox> boxes = new List<BoxFilterBox>(count);
		for (int i = 0; i < count; i++)
		{
			boxes.Add(new BoxFilterBox
			{
				CenterX = centerX[i],
				CenterY = centerY[i],
				Width = width[i],
				Height = height[i],
				Angle = angle[i]
			});
		}

		BoxFilterOptions options = new BoxFilterOptions
		{
			MinOverlap = ReadDouble("MinOverlap")
		};

		List<BoxFilterBox> kept = BoxFilterAlgorithm.Run(mask, boxes, options, out List<int> keepIndices);

		PublishIntArray("ObjBoxIndex", keepIndices.ToArray());
		PublishInt("FilterBoxNum", kept.Count);
		PublishFloatArray("ObjCenterX", ConvertAll(kept, box => box.CenterX));
		PublishFloatArray("ObjCenterY", ConvertAll(kept, box => box.CenterY));
		PublishFloatArray("ObjBoxWidth", ConvertAll(kept, box => box.Width));
		PublishFloatArray("ObjBoxHeight", ConvertAll(kept, box => box.Height));
		PublishFloatArray("ObjBoxAngle", ConvertAll(kept, box => box.Angle));
	}

	private static double[] ConvertAll(List<BoxFilterBox> boxes, Func<BoxFilterBox, double> selector)
	{
		double[] values = new double[boxes.Count];
		for (int i = 0; i < boxes.Count; i++)
		{
			values[i] = selector(boxes[i]);
		}
		return values;
	}

	private double[] ReadInputArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"Box 过滤缺少输入端口 {portName}（检查 IMVSBoxFilterModule.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				return Array.Empty<double>();
			}
			// 端口声明为标量 float，上游可能只给单值：按单元素处理，不静默丢弃。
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
				throw new InvalidOperationException($"Box 过滤输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		return values;
	}

	private void PublishFloat(string portName, double value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { (float)value });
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

	private void PublishInt(string portName, int value)
	{
		SevIO io = RequireOutput(portName);
		PublishOutputValue(io, new object[] { value });
	}

	private void PublishIntArray(string portName, int[] values)
	{
		SevIO io = RequireOutput(portName);
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = values[i];
		}
		PublishOutputValue(io, payload);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException($"Box 过滤缺少输出端口 {portName}（检查 IMVSBoxFilterModule.xml 声明）");
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"Box 过滤缺少参数 {key}（检查 IMVSBoxFilterModuleAlgorithm.xml 声明）");
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"Box 过滤参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
