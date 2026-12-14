using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ParallelCalculate;

/// <summary>
/// 平行线计算模块（原厂 Location/IMVSParallelCalculateModu）。
///
/// 端口与参数声明沿用原厂包（IMVSParallelCalculateModu.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 执行链（原厂 Process 0x18000b4e0）：
///   GetProcessInput(0x18000a7e0) → ProcessAlg(0x18000b7c0) → ProcessOutput(0x18000ba40)。
/// 顺序照原件：先读输入图像（失败即报错），方式 0 再读输入点，最后读输入直线（四点）。
/// 元素数口径：原厂要求每种输入的元素数恰为 1（IN+0x60/0x64 有效标志），
/// 方式 0 点与直线都要 1 份、方式 1 只看直线；不满足返回 0xE0000309。
/// 输出写入顺序照原厂 ProcessOutput：ModuStatus → MeasureLine(InputLine*) → InputLineAngle
/// →（方式 0）MeasurePoint(InputPoint*) + ParallelLine →（方式 1）ParallelLine1 + ParallelLine2。
/// 原厂状态非 1 时除 ModuStatus 与运行时间外不写任何结果端口；本模块失败直接抛错，不发布半套结果。
/// </summary>
public class ParallelCalculateModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public ParallelCalculateModule(object param)
		: base(param, "IMVSParallelCalculateModu")
	{
	}

	public override void ExecuteModule()
	{
		int wayToChoose = ParseEnum("WayToChoose");
		(int width, int height) = ReadImageSize();
		ParallelCalculateInput input = new ParallelCalculateInput
		{
			WayToChoose = wayToChoose,
			LineLength = ParseFloat("LineLength"),
			ImageWidth = width,
			ImageHeight = height
		};

		// 原厂 GetProcessInput：方式 0 才读输入点，输入直线始终读。
		if (wayToChoose == ParallelCalculateAlgorithm.WayToChoosePointLine)
		{
			input.Point = ReadPoint();
		}
		input.Line = ReadLine();

		long started = Stopwatch.GetTimestamp();
		ParallelCalculateOutcome outcome = ParallelCalculateAlgorithm.Run(input);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(input, outcome, runTime);
	}

	/// <summary>
	/// 读输入图像尺寸：直连时端口值是 <see cref="ImageData"/>；模块结果回写后平台把 image 端口承载为 chunk，
	/// 宽高改由组合声明的 InImageWidth / InImageHeight 叶子给出（同 CircleFindModule.ReadInputImage 口径）。
	/// 原厂 GetProcessInput 第一步取图像，失败即返回错误。
	/// </summary>
	private (int Width, int Height) ReadImageSize()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"平行线计算缺少输入端口 InputImage（检查 IMVSParallelCalculateModu.xml 声明）");
		object raw = port.Children["InImage"]?.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.Width > 0 && direct.Height > 0)
		{
			return (direct.Width, direct.Height);
		}
		int width = ReadLeafInt(port, "InImageWidth");
		int height = ReadLeafInt(port, "InImageHeight");
		if (width <= 0 || height <= 0)
		{
			throw new InvalidOperationException(
				$"平行线计算未取到输入图像尺寸（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}，" +
				$"尺寸={width}x{height}；原厂 GetProcessInput(0x18000a7e0) 取图失败即返回错误");
		}
		return (width, height);
	}

	/// <summary>读输入点：原厂依次读 PointX、PointY（各取索引 0，元素数须为 1）。</summary>
	private ParallelCalculatePoint ReadPoint()
	{
		SevIO group = Inputs["Input Point"] ?? throw new InvalidOperationException(
			"平行线计算缺少输入端口 Input Point（检查 IMVSParallelCalculateModu.xml 声明）");
		return new ParallelCalculatePoint(
			ReadSingleLeaf(group, "PointX", "输入点 X"),
			ReadSingleLeaf(group, "PointY", "输入点 Y"));
	}

	/// <summary>读输入直线：原厂依次读 LinePointStartX、StartY、EndX、EndY（各取索引 0，元素数须为 1）。</summary>
	private ParallelCalculateLine ReadLine()
	{
		SevIO group = Inputs["Input Line"] ?? throw new InvalidOperationException(
			"平行线计算缺少输入端口 Input Line（检查 IMVSParallelCalculateModu.xml 声明）");
		SevIO start = group.Children["LineStartPoint"] ?? throw new InvalidOperationException(
			"平行线计算缺少输入端口 Input Line/LineStartPoint（检查 IMVSParallelCalculateModu.xml 声明）");
		SevIO end = group.Children["LineEndPoint"] ?? throw new InvalidOperationException(
			"平行线计算缺少输入端口 Input Line/LineEndPoint（检查 IMVSParallelCalculateModu.xml 声明）");
		float startX = ReadSingleLeaf(start, "LinePointStartX", "直线起点 X");
		float startY = ReadSingleLeaf(start, "LinePointStartY", "直线起点 Y");
		float endX = ReadSingleLeaf(end, "LinePointEndX", "直线终点 X");
		float endY = ReadSingleLeaf(end, "LinePointEndY", "直线终点 Y");
		return new ParallelCalculateLine(startX, startY, endX, endY);
	}

	/// <summary>
	/// 读单个叶子（索引 0）：原厂 GetProcessInput 用 VM_M_GetFloat(name,0,…) 读值并带回元素数，
	/// Process 再要求元素数恰为 1（IN+0x60/0x64），否则返回 0xE0000309。
	/// </summary>
	private float ReadSingleLeaf(SevIO group, string leafName, string displayName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"平行线计算缺少输入端口 {group.Name}/{leafName}（检查 IMVSParallelCalculateModu.xml 声明）");
		int count = leaf.GetValueCount();
		if (count != 1)
		{
			throw new InvalidOperationException(
				$"平行线计算输入 {displayName} 元素数为 {count}：原厂 Process(0x18000b4e0) 在元素数不为 1 时返回 0xE0000309");
		}
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"平行线计算输入 {displayName} 本次执行无值（原厂 GetProcessInput(0x18000a7e0) 读取失败即返回错误码）");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private int ReadLeafInt(SevIO group, string leafName)
	{
		object value = group.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>回填输出（顺序照原厂 ProcessOutput 0x18000ba40）。</summary>
	private void PublishResult(ParallelCalculateInput input, ParallelCalculateOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		SevIO measureLine = RequireOutput("MeasureLine");
		SevIO lineStart = measureLine.Children["MeasureLineStartPoint"] ?? throw new InvalidOperationException(
			"平行线计算缺少输出端口 MeasureLine/MeasureLineStartPoint（检查 IMVSParallelCalculateModu.xml 声明）");
		SevIO lineEnd = measureLine.Children["MeasureLineEndPoint"] ?? throw new InvalidOperationException(
			"平行线计算缺少输出端口 MeasureLine/MeasureLineEndPoint（检查 IMVSParallelCalculateModu.xml 声明）");
		PublishOutputValue(lineStart.Children["InputLineStartPointX"], new object[] { (float)outcome.MeasureLine.StartX });
		PublishOutputValue(lineStart.Children["InputLineStartPointY"], new object[] { (float)outcome.MeasureLine.StartY });
		PublishOutputValue(lineEnd.Children["InputLineEndPointX"], new object[] { (float)outcome.MeasureLine.EndX });
		PublishOutputValue(lineEnd.Children["InputLineEndPointY"], new object[] { (float)outcome.MeasureLine.EndY });
		PublishOutputValue(RequireOutput("InputLineAngle"), new object[] { outcome.InputLineAngle });

		if (input.WayToChoose == ParallelCalculateAlgorithm.WayToChoosePointLine)
		{
			SevIO measurePoint = RequireOutput("MeasurePoint");
			PublishOutputValue(measurePoint.Children["InputPointX"], new object[] { (float)outcome.MeasurePoint.X });
			PublishOutputValue(measurePoint.Children["InputPointY"], new object[] { (float)outcome.MeasurePoint.Y });
			PublishLine(
				RequireOutput("ParallelLine"), outcome.ParallelLine,
				"ParallelLineStartPoint", "ParallelLineEndPoint",
				"ParallelLineStartPointX", "ParallelLineStartPointY",
				"ParallelLineEndPointX", "ParallelLineEndPointY");
			return;
		}

		PublishLine(
			RequireOutput("ParallelLine1"), outcome.ParallelLine1,
			"ParallelLine1StartPoint", "ParallelLine1EndPoint",
			"ParallelLine1StartPointX", "ParallelLine1StartPointY",
			"ParallelLine1EndPointX", "ParallelLine1EndPointY");
		PublishLine(
			RequireOutput("ParallelLine2"), outcome.ParallelLine2,
			"ParallelLine2StartPoint", "ParallelLine2EndPoint",
			"ParallelLine2StartPointX", "ParallelLine2StartPointY",
			"ParallelLine2EndPointX", "ParallelLine2EndPointY");
	}

	private void PublishLine(
		SevIO group, ParallelCalculateLine line,
		string startGroupName, string endGroupName,
		string startXName, string startYName, string endXName, string endYName)
	{
		SevIO start = group.Children[startGroupName] ?? throw new InvalidOperationException(
			$"平行线计算缺少输出端口 {group.Name}/{startGroupName}（检查 IMVSParallelCalculateModu.xml 声明）");
		SevIO end = group.Children[endGroupName] ?? throw new InvalidOperationException(
			$"平行线计算缺少输出端口 {group.Name}/{endGroupName}（检查 IMVSParallelCalculateModu.xml 声明）");
		PublishOutputValue(start.Children[startXName], new object[] { line.StartX });
		PublishOutputValue(start.Children[startYName], new object[] { line.StartY });
		PublishOutputValue(end.Children[endXName], new object[] { line.EndX });
		PublishOutputValue(end.Children[endYName], new object[] { line.EndY });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"平行线计算缺少输出端口 {portName}（检查 IMVSParallelCalculateModu.xml 声明）");
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"平行线计算缺少参数 {key}（检查 IMVSParallelCalculateModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"平行线计算参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	/// <summary>
	/// 读枚举参数：Algorithm.xml 的 DefaultValue 是 <c>0</c>，AlgorithmTab 的 CurValue 是 <c>0x0</c> 形态，
	/// 带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"平行线计算缺少参数 {key}（检查 IMVSParallelCalculateModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"平行线计算参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
