using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ColorRecognition;

/// <summary>
/// 颜色识别模块（原厂 ColorProcessing/IMVSColorRecognitionModu）。
///
/// 端口与参数声明沿用原厂包（IMVSColorRecognitionModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 原厂执行链：彩色图像 + ROI（− 屏蔽区）→ 颜色模型（KNN）→ 最佳标签名/分数/置信度 + 各类别分数 +
/// 模型与样本 H/S/I 通道数据 + ROI/屏蔽区/夹具回填。
/// 其中「颜色模型」是参数页训练产物（SetModelData 加密 .bin，算法 SDK 只提供 ImportModel/SaveModelData），
/// 二进制格式无证据，因此本模块 **显式拒绝执行** 并登记缺口，不猜测模型格式（见 ColorRecognitionAlgorithm）。
/// ROI/屏蔽区默认值与夹具透传链路已落地：后续补上模型解析后只需在 ExecuteModule 内接算法，不动端口合同。
/// </summary>
public class ColorRecognitionModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ColorRecognitionModule(object param)
		: base(param, "IMVSColorRecognitionModu")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>RoiType</c>、屏蔽区读 <c>ExternRoiType</c>；
	/// 参数不存在时控件读取失败（ROISelecter.cs:1393-1414）。
	/// 本模块 FullScreenEnable=True（IMVSColorRecognitionModuAlgorithmTab.xml:14-22），新节点写全屏头；
	/// 重开方案不覆盖用户已保存的 ROI 与屏蔽区。
	/// </summary>
	protected override void OnModuleCreated()
	{
		ColorRecognitionParam toolParam = new ColorRecognitionParam(ID);
		if (!HasBinaryParam(toolParam.RoiManager.RoiName))
		{
			toolParam.RoiManager.SetDefaultRoi();
		}
		if (!HasBinaryParam("ExternRoiType"))
		{
			toolParam.EnsureEmptyExternRoi();
		}
	}

	public override void ExecuteModule()
	{
		// 先按原厂参数页校验 KNN 参数值域，再如实报告模型格式缺口（不空实现冒充跑通）。
		ColorRecognitionAlgorithm.ValidateKnnK(ParseInt("KnnK"));
		ColorRecognitionAlgorithm.GetKnnDistanceName(ParseInt("KnnDistance"));
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("颜色识别位置修正（Fixture* 输入）尚未迁移");
		}
		ColorRecognitionAlgorithm.EnsureRuntimeSupported();
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException(
				$"颜色识别缺少参数 {key}（检查 IMVSColorRecognitionModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"颜色识别参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
