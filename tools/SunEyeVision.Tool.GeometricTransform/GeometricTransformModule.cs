using System;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.GeometricTransform;

/// <summary>
/// 几何变换模块（原厂 ImageProcessing/IMVSGeometricTransformModu）。
///
/// 端口与参数声明沿用原厂包（IMVSGeometricTransformModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：输入图像 → 按镜像方向翻转 → 按旋转角度旋转（90/180/270）→ 输出图像。
/// 原厂参数键由原生模块读取：MirrorOrientation / RotateAngle（IMVSGeometricTransformModu.dll 内字符串）。
/// ModuStatus / ModuRunTime 由执行引擎统一上报（SevExecutionEngine.ReportModuleState），模块不重复发布。
/// </summary>
public class GeometricTransformModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public GeometricTransformModule(object param)
		: base(param, "IMVSGeometricTransformModu")
	{
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImageValue(null, "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat");
		if (image?.ImageBuffer == null)
		{
			throw new InvalidOperationException("几何变换未取到输入图像（InputImage.InImage）");
		}

		GeometricOptions options = new GeometricOptions
		{
			MirrorOrientation = ReadInt("MirrorOrientation"),
			RotateAngle = ReadInt("RotateAngle")
		};

		ImageData output = GeometricTransformAlgorithm.Run(image, options);

		SevIO port = Outputs["OutputImage"];
		if (port == null)
		{
			throw new InvalidOperationException("几何变换缺少输出端口 OutputImage");
		}
		PublishOutputValue(port.Children["OutImage"], new object[] { output });
		PublishOutputValue(port.Children["OutImageWidth"], new object[] { output.Width });
		PublishOutputValue(port.Children["OutImageHeight"], new object[] { output.Height });
		PublishOutputValue(port.Children["OutImagePixelFormat"], new object[] { (int)output.DetailedPixelFormat });
	}

	private int ReadInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"几何变换缺少参数 {key}（检查 IMVSGeometricTransformModuAlgorithm.xml 声明）");
		}
		return (int)Math.Round(double.Parse(text, CultureInfo.InvariantCulture));
	}
}
