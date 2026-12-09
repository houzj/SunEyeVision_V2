using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SinglePointAlign;

/// <summary>
/// 单点对位模块（原厂 Calculation/IMVSSinglePointAlignModu）。
///
/// 端口与参数声明沿用原厂包（IMVSSinglePointAlignModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链（原厂）：GetProcessInput(0x180009ea0) → ProcessAlg(0x18000af60) → ProcessOutput(0x18000b280)。
/// 原厂 GetProcessInput 逐个读 6 个 float（TargetPointX/Y、TargetAngle、ObjectPointX/Y、ObjectAngle），
/// 任一读失败即返回错误；ProcessAlg 把点与角度交给 MVDSinglePointAlignCpp，ProcessOutput 依次写
/// DeltaX / DeltaY / DeltaTheta，状态恒为 1（成功）。
/// 角度口径：原厂核心为度（探针证据见 SinglePointAlignAlgorithm 注释），两个角度输入与 DeltaTheta
/// 输出都直接按度读写，模块层不做度/弧度换算。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class SinglePointAlignModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public SinglePointAlignModule(object param)
		: base(param, "IMVSSinglePointAlignModu")
	{
	}

	public override void ExecuteModule()
	{
		SevIO targetPoint = RequireInput("TargetPointInput");
		SevIO objectPoint = RequireInput("ObjectPointInput");

		SinglePointAlignInput input = new SinglePointAlignInput(
			ReadLeaf(targetPoint, "TargetPointX", "目标点 X"),
			ReadLeaf(targetPoint, "TargetPointY", "目标点 Y"),
			ReadLeaf(RequireInput("TargetAngle"), null, "目标点角度"),
			ReadLeaf(objectPoint, "ObjectPointX", "对象点 X"),
			ReadLeaf(objectPoint, "ObjectPointY", "对象点 Y"),
			ReadLeaf(RequireInput("ObjectAngle"), null, "对象点角度"));

		SinglePointAlignOutcome outcome = SinglePointAlignAlgorithm.Run(input);

		PublishOutputValue(RequireOutput("DeltaX"), new object[] { (float)outcome.DeltaX });
		PublishOutputValue(RequireOutput("DeltaY"), new object[] { (float)outcome.DeltaY });
		PublishOutputValue(RequireOutput("DeltaTheta"), new object[] { (float)outcome.DeltaTheta });

		// 原厂 ProcessAlg(0x18000af60) 成功即把 ModuStatus 置 1（OK）。
		ReportedResultOk = true;
	}

	private SevIO RequireInput(string portName)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"单点对位缺少输入端口 {portName}（检查 IMVSSinglePointAlignModu.xml 声明）");
		if (port.RelateIO == null)
		{
			throw new InvalidOperationException(
				$"单点对位未取到输入 {portName}（端口未连接；原厂 GetProcessInput(0x180009ea0) 读取失败即返回错误码）");
		}
		return port;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"单点对位缺少输出端口 {portName}（检查 IMVSSinglePointAlignModu.xml 声明）");
	}

	/// <summary>
	/// 读端口值。组合端口（POINT）传 <paramref name="leafName"/>；标量端口传 null 直接读自身。
	/// 原厂 GetProcessInput 用 VmModule_GetInputScalar_32f 读 float，读不到即失败，这里同样抛错。
	/// </summary>
	private double ReadLeaf(SevIO port, string leafName, string displayName)
	{
		SevIO source = port;
		if (leafName != null)
		{
			source = port.Children[leafName] ?? throw new InvalidOperationException(
				$"单点对位缺少输入端口 {port.Name}/{leafName}（检查 IMVSSinglePointAlignModu.xml 声明）");
		}
		object value = source.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"单点对位输入 {displayName} 本次执行无值（原厂 GetProcessInput(0x180009ea0) 读取失败即返回错误码）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
