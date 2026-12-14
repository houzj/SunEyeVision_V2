using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.AngleBisectorFind;

/// <summary>
/// 角平分线查找模块（原厂 Location/IMVSAngleBisectorFindModu）。
///
/// 端口与参数沿用原厂包（IMVSAngleBisectorFindModu.xml / …Algorithm.xml / …Display.xml）。
/// 工具没有参数（…Algorithm.xml 的 AlgorithmParamList 为空），也没有 ROI 二进制参数，
/// 因此本类不需要 Param 对象，创建钩子也不写任何二进制默认值。
/// 输入：InputImage（四元组）＋ Input Line 1 / Input Line 2（起点/终点四值）。
/// 输出顺序照原厂托管结果类 AngleBisectorFindResult.cs:17-76：
///   ModuStatus → MeasureLine1 → InputLine1Angle → MeasureLine2 → InputLine2Angle →
///   Intersection → L2LAngle → AngleBisector → ShowAnglePoint1..5。
/// 元素数口径：同族几何工具（IMVSVerticalLineFindModu）要求每种直线输入元素数恰为 1，
/// 否则返回 0xE0000309；本模块同一口径，不满足直接报错，不静默取第一个。
/// </summary>
public class AngleBisectorFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public AngleBisectorFindModule(object param)
		: base(param, "IMVSAngleBisectorFindModu")
	{
	}

	public override void ExecuteModule()
	{
		(int width, int height) = ReadImageSize();
		AngleBisectorFindInput input = new AngleBisectorFindInput
		{
			ImageWidth = width,
			ImageHeight = height,
			Line1 = ReadLine("Input Line 1", "Line1Point"),
			Line2 = ReadLine("Input Line 2", "Line2Point")
		};

		long started = Stopwatch.GetTimestamp();
		AngleBisectorFindOutcome outcome = AngleBisectorFindAlgorithm.Run(input);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>
	/// 读输入图像尺寸：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台把 image 端口承载为 chunk，
	/// 宽高改由组合声明的 InImageWidth / InImageHeight 叶子给出（同 VerticalLineFindModule.ReadImageSize 口径）。
	/// 原厂输入项固定为 InImage/InImageWidth/InImageHeight/InImagePixelFormat 四元组（AngleBisectorFindParam.cs:60）。
	/// </summary>
	private (int Width, int Height) ReadImageSize()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"角平分线查找缺少输入端口 InputImage（检查 IMVSAngleBisectorFindModu.xml 声明）");
		object raw = port.Children["InImage"]?.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.Width > 0 && direct.Height > 0)
		{
			return (direct.Width, direct.Height);
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int chunkWidth = ReadLeafInt(port, "InImageWidth");
			int chunkHeight = ReadLeafInt(port, "InImageHeight");
			if (buffer != null && buffer.Length > 0 && chunkWidth > 0 && chunkHeight > 0)
			{
				return (chunkWidth, chunkHeight);
			}
		}
		int width = ReadLeafInt(port, "InImageWidth");
		int height = ReadLeafInt(port, "InImageHeight");
		if (width <= 0 || height <= 0)
		{
			throw new InvalidOperationException(
				$"角平分线查找未取到输入图像尺寸（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}，" +
				$"尺寸={width}x{height}；角平分线按图像边界截断，缺尺寸无法执行");
		}
		return (width, height);
	}

	/// <summary>
	/// 读一条输入直线：原厂 InputItem(INPUT_TYPE_LINE) 的四个叶子名固定为
	/// <c>&lt;前缀&gt;StartX / StartY / EndX / EndY</c>（AngleBisectorFindParam.cs:61-62）。
	/// </summary>
	private AngleBisectorFindLine ReadLine(string portName, string leafPrefix)
	{
		SevIO group = Inputs[portName] ?? throw new InvalidOperationException(
			$"角平分线查找缺少输入端口 {portName}（检查 IMVSAngleBisectorFindModu.xml 声明）");
		float startX = ReadSingleLeaf(group, leafPrefix + "StartX", portName);
		float startY = ReadSingleLeaf(group, leafPrefix + "StartY", portName);
		float endX = ReadSingleLeaf(group, leafPrefix + "EndX", portName);
		float endY = ReadSingleLeaf(group, leafPrefix + "EndY", portName);
		return new AngleBisectorFindLine(startX, startY, endX, endY);
	}

	/// <summary>
	/// 读单个叶子（索引 0）：同族几何工具在原厂 Process 里要求输入直线元素数恰为 1
	/// （IMVSVerticalLineFindModu Process 0x18000b5b0 的 IN+0x60/0x64 判定，不满足返回 0xE0000309）。
	/// 本工具沿用同一口径。
	/// </summary>
	private float ReadSingleLeaf(SevIO group, string leafName, string portName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"角平分线查找缺少输入端口 {portName}/{leafName}（检查 IMVSAngleBisectorFindModu.xml 声明）");
		int count = leaf.GetValueCount();
		if (count != 1)
		{
			throw new InvalidOperationException(
				$"角平分线查找输入 {portName}/{leafName} 元素数为 {count}：同族原厂 Process 在元素数不为 1 时返回 0xE0000309");
		}
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"角平分线查找输入 {portName}/{leafName} 本次执行无值（原厂 GetProcessInput 读取失败即返回错误码）");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private int ReadLeafInt(SevIO group, string leafName)
	{
		object value = group.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>回填输出（顺序照原厂 AngleBisectorFindResult.cs:17-76）。</summary>
	private void PublishResult(AngleBisectorFindOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示找到、0 表示失败；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		SevIO measure1 = RequireOutput("MeasureLine1");
		PublishOutputValue(measure1.Children["MeasureLine1StartPoint"].Children["InputLine1StartPointX"],
			new object[] { outcome.MeasureLine1.StartX });
		PublishOutputValue(measure1.Children["MeasureLine1StartPoint"].Children["InputLine1StartPointY"],
			new object[] { outcome.MeasureLine1.StartY });
		PublishOutputValue(measure1.Children["MeasureLine1EndPoint"].Children["InputLine1EndPointX"],
			new object[] { outcome.MeasureLine1.EndX });
		PublishOutputValue(measure1.Children["MeasureLine1EndPoint"].Children["InputLine1EndPointY"],
			new object[] { outcome.MeasureLine1.EndY });
		PublishOutputValue(RequireOutput("InputLine1Angle"), new object[] { outcome.InputLine1Angle });

		SevIO measure2 = RequireOutput("MeasureLine2");
		PublishOutputValue(measure2.Children["MeasureLine2StartPoint"].Children["InputLine2StartPointX"],
			new object[] { outcome.MeasureLine2.StartX });
		PublishOutputValue(measure2.Children["MeasureLine2StartPoint"].Children["InputLine2StartPointY"],
			new object[] { outcome.MeasureLine2.StartY });
		PublishOutputValue(measure2.Children["MeasureLine2EndPoint"].Children["InputLine2EndPointX"],
			new object[] { outcome.MeasureLine2.EndX });
		PublishOutputValue(measure2.Children["MeasureLine2EndPoint"].Children["InputLine2EndPointY"],
			new object[] { outcome.MeasureLine2.EndY });
		PublishOutputValue(RequireOutput("InputLine2Angle"), new object[] { outcome.InputLine2Angle });

		SevIO intersection = RequireOutput("Intersection");
		PublishOutputValue(intersection.Children["L2LPointInterX"], new object[] { outcome.Intersection.X });
		PublishOutputValue(intersection.Children["L2LPointInterY"], new object[] { outcome.Intersection.Y });
		PublishOutputValue(RequireOutput("L2LAngle"), new object[] { outcome.L2LAngle });

		SevIO bisector = RequireOutput("AngleBisector");
		PublishOutputValue(bisector.Children["AngleBisectorStartPoint"].Children["AngleBisectorStartPointX"],
			new object[] { outcome.Bisector.StartX });
		PublishOutputValue(bisector.Children["AngleBisectorStartPoint"].Children["AngleBisectorStartPointY"],
			new object[] { outcome.Bisector.StartY });
		PublishOutputValue(bisector.Children["AngleBisectorEndPoint"].Children["AngleBisectorEndPointX"],
			new object[] { outcome.Bisector.EndX });
		PublishOutputValue(bisector.Children["AngleBisectorEndPoint"].Children["AngleBisectorEndPointY"],
			new object[] { outcome.Bisector.EndY });

		PublishPoint("ShowAnglePoint1", "ShowAnglePoint1X", "ShowAnglePoint1Y", outcome.ShowAnglePoint1);
		PublishPoint("ShowAnglePoint2", "ShowAnglePoint2X", "ShowAnglePoint2Y", outcome.ShowAnglePoint2);
		PublishPoint("ShowAnglePoint3", "ShowAnglePoint3X", "ShowAnglePoint3Y", outcome.ShowAnglePoint3);
		PublishPoint("ShowAnglePoint4", "ShowAnglePoint4X", "ShowAnglePoint4Y", outcome.ShowAnglePoint4);
		PublishPoint("ShowAnglePoint5", "ShowAnglePoint5X", "ShowAnglePoint5Y", outcome.ShowAnglePoint5);
	}

	private void PublishPoint(string portName, string xLeaf, string yLeaf, AngleBisectorFindPoint point)
	{
		SevIO port = RequireOutput(portName);
		PublishOutputValue(port.Children[xLeaf], new object[] { point.X });
		PublishOutputValue(port.Children[yLeaf], new object[] { point.Y });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"角平分线查找缺少输出端口 {portName}（检查 IMVSAngleBisectorFindModu.xml 声明）");
	}
}
