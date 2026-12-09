using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CoordinateTransform;

/// <summary>
/// 坐标转换模块（原厂 Calculation/CoordinateTransform）。
///
/// 端口与参数声明沿用原厂包（CoordinateTransform.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 输入：划片中心点（Dicing Point → DicingPointX/Y）、划片宽高（DicingImageWidth/Height，声明 IsForce=false 可空）、
///       待转换点（Src Input Point → SrcPointX/Y）；参数 CorrectEnable（Algorithm.xml，默认 False）。
/// 输出：Dst Output Point.DstPointX / DstPointY（原厂声明为数组端口，按单点发布 1 个元素）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class CoordinateTransformModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CoordinateTransformModule(object param)
		: base(param, "CoordinateTransform")
	{
	}

	public override void ExecuteModule()
	{
		SevIO dicingPoint = RequireInput("Dicing Point");
		SevIO sourcePoint = RequireInput("Src Input Point");

		CoordinateTransformInput input = new CoordinateTransformInput(
			ParseBoolean("CorrectEnable"),
			ReadLeaf(dicingPoint, "DicingPointX", "划片中心点 X"),
			ReadLeaf(dicingPoint, "DicingPointY", "划片中心点 Y"),
			ReadOptionalScalar("DicingImageWidth", "划片宽"),
			ReadOptionalScalar("DicingImageHeight", "划片高"),
			ReadLeaf(sourcePoint, "SrcPointX", "输入点 X"),
			ReadLeaf(sourcePoint, "SrcPointY", "输入点 Y"));

		CoordinateTransformPoint dst = CoordinateTransformAlgorithm.Run(input);

		SevIO outputPort = Outputs["Dst Output Point"] ?? throw new InvalidOperationException(
			"坐标转换缺少输出端口 Dst Output Point（检查 CoordinateTransform.xml 声明）");
		SevIO dstX = outputPort.Children["DstPointX"] ?? throw new InvalidOperationException(
			"坐标转换缺少输出端口 Dst Output Point/DstPointX（检查 CoordinateTransform.xml 声明）");
		SevIO dstY = outputPort.Children["DstPointY"] ?? throw new InvalidOperationException(
			"坐标转换缺少输出端口 Dst Output Point/DstPointY（检查 CoordinateTransform.xml 声明）");

		// 原厂输出端口声明 IsArray="true"；单点输入对应 1 个元素。
		PublishOutputValue(dstX, new object[] { (float)dst.X });
		PublishOutputValue(dstY, new object[] { (float)dst.Y });

		ReportedResultOk = true;
	}

	/// <summary>读布尔参数：声明默认 False（CoordinateTransformAlgorithm.xml），未赋值按 false 处理。</summary>
	private bool ParseBoolean(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (!bool.TryParse(text.Trim(), out bool value))
		{
			throw new InvalidOperationException($"坐标转换参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private SevIO RequireInput(string portName)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"坐标转换缺少输入端口 {portName}（检查 CoordinateTransform.xml 声明）");
		if (port.RelateIO == null)
		{
			throw new InvalidOperationException($"坐标转换未取到输入 {portName}（端口未连接）");
		}
		return port;
	}

	/// <summary>
	/// 读可空标量端口（原厂声明 IsForce="false"：划片宽/高）。未连接按 0 处理，
	/// 对应「划片左上角 = 中心点」的退化，不阻断执行。
	/// </summary>
	private double ReadOptionalScalar(string portName, string displayName)
	{
		SevIO port = Inputs[portName] ?? throw new InvalidOperationException(
			$"坐标转换缺少输入端口 {portName}（检查 CoordinateTransform.xml 声明）");
		if (port.RelateIO == null)
		{
			return 0.0;
		}
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"坐标转换输入 {displayName} 已连接但本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	private double ReadLeaf(SevIO port, string leafName, string displayName)
	{
		SevIO source = port;
		if (leafName != null)
		{
			source = port.Children[leafName] ?? throw new InvalidOperationException(
				$"坐标转换缺少输入端口 {port.Name}/{leafName}（检查 CoordinateTransform.xml 声明）");
		}
		object value = source.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException($"坐标转换输入 {displayName} 本次执行无值");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}
}
