using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.MultiPointAlign;

/// <summary>
/// 点集对位模块（原厂 Calculation/IMVSMultiPointAlignModu）。
///
/// 端口与参数声明沿用原厂包（IMVSMultiPointAlignModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链（原厂）：ProcessAlg(0x18000b8d0) 先判点数（>1 才继续，否则 0xE0000001），
/// 再按对顺序 AddAlignPairPoint(运行点, 示教点) 交给 MVDPointSetAlignCpp，ProcessOutput 写 ΔX / ΔY / Δθ。
/// 端口名照原厂：第 1~2 对为 TargetPointInput{n}/ObjectPointInput{n}，第 3~8 对为 TargetInput{n}/ObjectInput{n}
/// （原件命名不一致，不得改名）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class MultiPointAlignModule : SevModule
{
	private const int MaxPairs = 8;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public MultiPointAlignModule(object param)
		: base(param, "IMVSMultiPointAlignModu")
	{
	}

	public override void ExecuteModule()
	{
		List<MultiPointAlignPair> pairs = new List<MultiPointAlignPair>(MaxPairs);
		for (int index = 1; index <= MaxPairs; index++)
		{
			SevIO targetPort = Inputs[TargetPortName(index)];
			SevIO objectPort = Inputs[ObjectPortName(index)];
			if (targetPort == null || objectPort == null)
			{
				throw new InvalidOperationException(
					$"点集对位缺少输入端口 {TargetPortName(index)} / {ObjectPortName(index)}（检查 IMVSMultiPointAlignModu.xml 声明）");
			}

			bool targetConnected = targetPort.RelateIO != null;
			bool objectConnected = objectPort.RelateIO != null;
			if (!targetConnected && !objectConnected)
			{
				continue;
			}
			if (targetConnected != objectConnected)
			{
				throw new InvalidOperationException(
					$"点集对位第 {index} 对输入只连接了" + (targetConnected ? "示教点" : "运行点") +
					$"一侧（{TargetPortName(index)} / {ObjectPortName(index)} 必须成对连接）");
			}

			pairs.Add(new MultiPointAlignPair(
				ReadLeaf(objectPort, "ObjectPointX" + index.ToString(CultureInfo.InvariantCulture), $"第 {index} 对运行点 X"),
				ReadLeaf(objectPort, "ObjectPointY" + index.ToString(CultureInfo.InvariantCulture), $"第 {index} 对运行点 Y"),
				ReadLeaf(targetPort, "TargetPointX" + index.ToString(CultureInfo.InvariantCulture), $"第 {index} 对示教点 X"),
				ReadLeaf(targetPort, "TargetPointY" + index.ToString(CultureInfo.InvariantCulture), $"第 {index} 对示教点 Y")));
		}

		MultiPointAlignOutcome outcome = MultiPointAlignAlgorithm.Run(pairs);

		PublishOutputValue(RequireOutput("DeltaX"), new object[] { (float)outcome.DeltaX });
		PublishOutputValue(RequireOutput("DeltaY"), new object[] { (float)outcome.DeltaY });
		PublishOutputValue(RequireOutput("DeltaTheta"), new object[] { (float)outcome.DeltaTheta });

		// 原厂 ProcessAlg(0x18000b8d0) 成功即把 ModuStatus 置 1（OK）。
		ReportedResultOk = true;
	}

	/// <summary>第 n 对示教点端口名（原厂 1~2 对与 3~8 对命名不同）。</summary>
	private static string TargetPortName(int index)
	{
		return index <= 2 ? "TargetPointInput" + index.ToString(CultureInfo.InvariantCulture) : "TargetInput" + index.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>第 n 对运行点端口名（原厂 1~2 对与 3~8 对命名不同）。</summary>
	private static string ObjectPortName(int index)
	{
		return index <= 2 ? "ObjectPointInput" + index.ToString(CultureInfo.InvariantCulture) : "ObjectInput" + index.ToString(CultureInfo.InvariantCulture);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"点集对位缺少输出端口 {portName}（检查 IMVSMultiPointAlignModu.xml 声明）");
	}

	private double ReadLeaf(SevIO port, string leafName, string displayName)
	{
		SevIO leaf = port.Children[leafName] ?? throw new InvalidOperationException(
			$"点集对位缺少输入端口 {port.Name}/{leafName}（检查 IMVSMultiPointAlignModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"点集对位输入 {displayName} 本次执行无值（原厂 ProcessAlg(0x18000b8d0) 取点失败即返回错误码）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
