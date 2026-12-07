using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.Array2dCorrect;

/// <summary>
/// 二维阵列模块（原厂 SplitCombination/IMVS2dArrayCorrectModu）。
///
/// 端口与参数声明沿用原厂包（IMVS2dArrayCorrectModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入 Box 阵列（中心/宽高/角度数组）→ 行/列直线拟合 → 交点补齐漏定位 → 修正框 + 行最小包围框。
/// 参数键与原生模块一致：ArrayRowsNum / ArrayColsNum。
/// 原厂要求（帮助页 GUID-140703C9）：每行中心点至少为阵列列数的 0.5 倍、每列至少为行数的 0.5 倍才参与拟合；
/// 修正后目标尺寸保持不变。不满足条件直接报错，不静默输出空结果。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class Array2dCorrectModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public Array2dCorrectModule(object param)
		: base(param, "IMVS2dArrayCorrectModu")
	{
	}

	public override void ExecuteModule()
	{
		double[] centerX = ReadInputArray("roicenterx");
		double[] centerY = ReadInputArray("roicentery");
		double[] width = ReadInputArray("roiwidth");
		double[] height = ReadInputArray("roiheight");
		double[] angle = ReadInputArray("roiangle");
		int count = centerX.Length;
		if (count == 0)
		{
			throw new InvalidOperationException("二维阵列未取到输入 Box（InputBox 未连接或无数据）");
		}
		EnsureSameLength(count, centerY.Length, "roicentery");
		EnsureSameLength(count, width.Length, "roiwidth");
		EnsureSameLength(count, height.Length, "roiheight");
		EnsureSameLength(count, angle.Length, "roiangle");

		List<ArrayBox> boxes = new List<ArrayBox>(count);
		for (int i = 0; i < count; i++)
		{
			boxes.Add(new ArrayBox
			{
				CenterX = centerX[i],
				CenterY = centerY[i],
				Width = width[i],
				Height = height[i],
				Angle = angle[i]
			});
		}

		int rows = ReadInt("ArrayRowsNum");
		int cols = ReadInt("ArrayColsNum");
		ArrayCorrectResult result = Array2dCorrectAlgorithm.Run(boxes, rows, cols);

		PublishOutputValue(Outputs["FixBoxNum"], new object[] { result.FixedBoxes.Count });
		PublishBoxArray("FixRect", result.FixedBoxes, "FixRectCenterX", "FixRectCenterY", "FixRectBoxWidth", "FixRectBoxHeight", "FixRectAngle");
		PublishOutputValue(Outputs["MinRowNum"], new object[] { result.RowBoxes.Count });
		PublishBoxArray("MinRowRect", result.RowBoxes, "MinRowRectCenterX", "MinRowRectCenterY", "MinRowRectBoxWidth", "MinRowRectBoxHeight", "MinRowRectAngle");
	}

	private void PublishBoxArray(string portName, List<ArrayBox> boxes, string centerXName, string centerYName, string widthName, string heightName, string angleName)
	{
		SevIO port = Outputs[portName];
		if (port == null)
		{
			throw new InvalidOperationException($"二维阵列缺少输出端口 {portName}");
		}
		PublishOutputValue(port.Children[centerXName], ToPayload(boxes, box => box.CenterX));
		PublishOutputValue(port.Children[centerYName], ToPayload(boxes, box => box.CenterY));
		PublishOutputValue(port.Children[widthName], ToPayload(boxes, box => box.Width));
		PublishOutputValue(port.Children[heightName], ToPayload(boxes, box => box.Height));
		PublishOutputValue(port.Children[angleName], ToPayload(boxes, box => box.Angle));
	}

	private static object[] ToPayload(List<ArrayBox> boxes, Func<ArrayBox, double> selector)
	{
		object[] payload = new object[boxes.Count];
		for (int i = 0; i < boxes.Count; i++)
		{
			payload[i] = (float)selector(boxes[i]);
		}
		return payload;
	}

	private double[] ReadInputArray(string portName)
	{
		SevIO io = Inputs[portName];
		if (io == null)
		{
			throw new InvalidOperationException($"二维阵列缺少输入端口 {portName}（检查 IMVS2dArrayCorrectModu.xml 声明）");
		}
		int count = io.GetCurValueCount();
		if (count == 0)
		{
			if (io.RelateIO == null)
			{
				return Array.Empty<double>();
			}
			// 端口声明为标量 float，上游只给单值时按单元素处理，不静默丢弃。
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
				throw new InvalidOperationException($"二维阵列输入 {portName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		return values;
	}

	private static void EnsureSameLength(int expected, int actual, string portName)
	{
		if (actual != expected)
		{
			throw new InvalidOperationException($"二维阵列输入 {portName} 数量 {actual} 与中心点数量 {expected} 不一致");
		}
	}

	private double ReadDouble(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"二维阵列缺少参数 {key}（检查 IMVS2dArrayCorrectModuAlgorithm.xml 声明）");
		}
		return double.Parse(text, CultureInfo.InvariantCulture);
	}

	private int ReadInt(string key)
	{
		return (int)Math.Round(ReadDouble(key));
	}
}
