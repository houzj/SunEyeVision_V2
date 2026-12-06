using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.BoxOverlapCalculation;

/// <summary>
/// Box 重叠率计算模块（原厂 SplitCombination/IMVSBoxOverlapCalculationModu）。
///
/// 端口与参数声明沿用原厂包（IMVSBoxOverlapCalculationModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：两路 Box 输入 → 交集面积 / 较小 Box 面积 → 重叠率。
/// 角度按原厂口径顺时针为正。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class BoxOverlapCalculationModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public BoxOverlapCalculationModule(object param)
		: base(param, "IMVSBoxOverlapCalculationModu")
	{
	}

	public override void ExecuteModule()
	{
		if (!IsConnected("roicenterx1") && !IsConnected("roiwidth1"))
		{
			throw new InvalidOperationException("Box 重叠率计算未取到第一个 Box（InputBOX1 未连接）");
		}
		if (!IsConnected("roicenterx2") && !IsConnected("roiwidth2"))
		{
			throw new InvalidOperationException("Box 重叠率计算未取到第二个 Box（InputBOX2 未连接）");
		}

		Box first = new Box(
			ReadInputDouble("roicenterx1"),
			ReadInputDouble("roicentery1"),
			ReadInputDouble("roiwidth1"),
			ReadInputDouble("roiheight1"),
			ReadInputDouble("roiangle1"));
		Box second = new Box(
			ReadInputDouble("roicenterx2"),
			ReadInputDouble("roicentery2"),
			ReadInputDouble("roiwidth2"),
			ReadInputDouble("roiheight2"),
			ReadInputDouble("roiangle2"));

		double rate = BoxOverlapAlgorithm.Compute(first, second);

		SevIO port = Outputs["OverlapRate"];
		if (port == null)
		{
			throw new InvalidOperationException("Box 重叠率计算缺少输出端口 OverlapRate");
		}
		PublishOutputValue(port, new object[] { (float)rate });
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private double ReadInputDouble(string portName)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"Box 重叠率计算输入 {portName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
