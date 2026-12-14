using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.VerticalLineFind;

/// <summary>
/// 垂线查找模块（原厂 Location/IMVSVerticalLineFindModu）。
///
/// 端口与参数声明沿用原厂包（IMVSVerticalLineFindModu.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 执行链（原厂 Process 0x18000b5b0）：
///   GetProcessInput(0x18000a7c0) → ProcessAlg(0x18000b880) → ProcessOutput(0x18000bb00)。
/// 顺序照原件：先读输入图像（失败即报错），方式 0 再读输入点，最后读输入直线（四点）。
/// 元素数口径：原厂要求每种输入的元素数恰为 1（IN+0x60/0x64 有效标志），
/// 方式 0 点与直线都要 1 份、方式 1 只看直线；不满足返回 0xE0000309。
/// 输出写入顺序照原厂 ProcessOutput：ModuStatus → MeasureLine(InputLine*) → OutputLineAngle
/// → InputLineAngle →（方式 0）MeasurePoint(InputPoint*) → VerticalLine* → Foot Point*。
/// 原厂状态非 1 时除 ModuStatus 与运行时间外不写任何结果端口；本模块失败直接抛错，不发布半套结果。
/// </summary>
public class VerticalLineFindModule : SevModule
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public VerticalLineFindModule(object param)
		: base(param, "IMVSVerticalLineFindModu")
	{
	}

	public override void ExecuteModule()
	{
		int type = ParseEnum("Type");
		(int width, int height) = ReadImageSize();
		VerticalLineFindInput input = new VerticalLineFindInput
		{
			Type = type,
			ImageWidth = width,
			ImageHeight = height
		};

		// 原厂 GetProcessInput：方式 0 才读输入点，输入直线始终读。
		if (type == VerticalLineFindAlgorithm.TypePoint)
		{
			input.Point = ReadPoint();
		}
		input.Line = ReadLine();

		long started = Stopwatch.GetTimestamp();
		VerticalLineFindOutcome outcome = VerticalLineFindAlgorithm.Run(input);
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
			"垂线查找缺少输入端口 InputImage（检查 IMVSVerticalLineFindModu.xml 声明）");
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
				$"垂线查找未取到输入图像尺寸（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}，" +
				$"尺寸={width}x{height}；原厂 GetProcessInput(0x18000a7c0) 取图失败即返回错误");
		}
		return (width, height);
	}

	/// <summary>读输入点：原厂依次读 PointX、PointY（各取索引 0，元素数须为 1）。</summary>
	private VerticalLineFindPoint ReadPoint()
	{
		SevIO group = Inputs["Input Point"] ?? throw new InvalidOperationException(
			"垂线查找缺少输入端口 Input Point（检查 IMVSVerticalLineFindModu.xml 声明）");
		return new VerticalLineFindPoint(
			ReadSingleLeaf(group, "PointX", "输入点 X"),
			ReadSingleLeaf(group, "PointY", "输入点 Y"));
	}

	/// <summary>读输入直线：原厂依次读 LinePointStartX、StartY、EndX、EndY（各取索引 0，元素数须为 1）。</summary>
	private VerticalLineFindLine ReadLine()
	{
		SevIO group = Inputs["Input Line"] ?? throw new InvalidOperationException(
			"垂线查找缺少输入端口 Input Line（检查 IMVSVerticalLineFindModu.xml 声明）");
		SevIO start = group.Children["LineStartPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输入端口 Input Line/LineStartPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		SevIO end = group.Children["LineEndPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输入端口 Input Line/LineEndPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		float startX = ReadSingleLeaf(start, "LinePointStartX", "直线起点 X");
		float startY = ReadSingleLeaf(start, "LinePointStartY", "直线起点 Y");
		float endX = ReadSingleLeaf(end, "LinePointEndX", "直线终点 X");
		float endY = ReadSingleLeaf(end, "LinePointEndY", "直线终点 Y");
		return new VerticalLineFindLine(startX, startY, endX, endY);
	}

	/// <summary>
	/// 读单个叶子（索引 0）：原厂 GetProcessInput 用 VM_M_GetFloat(name,0,…) 读值并带回元素数，
	/// Process 再要求元素数恰为 1（IN+0x60/0x64），否则返回 0xE0000309。
	/// </summary>
	private float ReadSingleLeaf(SevIO group, string leafName, string displayName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"垂线查找缺少输入端口 {group.Name}/{leafName}（检查 IMVSVerticalLineFindModu.xml 声明）");
		int count = leaf.GetValueCount();
		if (count != 1)
		{
			throw new InvalidOperationException(
				$"垂线查找输入 {displayName} 元素数为 {count}：原厂 Process(0x18000b5b0) 在元素数不为 1 时返回 0xE0000309");
		}
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"垂线查找输入 {displayName} 本次执行无值（原厂 GetProcessInput(0x18000a7c0) 读取失败即返回错误码）");
		}
		return Convert.ToSingle(value, CultureInfo.InvariantCulture);
	}

	private int ReadLeafInt(SevIO group, string leafName)
	{
		object value = group.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>回填输出（顺序照原厂 ProcessOutput 0x18000bb00）。</summary>
	private void PublishResult(VerticalLineFindInput input, VerticalLineFindOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1 表示通过、非 1 表示失败（ProcessOutput 0x18000bb00 仅在状态为 1 时写结果端口）；
		// ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		SevIO measureLine = RequireOutput("MeasureLine");
		SevIO lineStart = measureLine.Children["MeasureLineStartPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输出端口 MeasureLine/MeasureLineStartPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		SevIO lineEnd = measureLine.Children["MeasureLineEndPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输出端口 MeasureLine/MeasureLineEndPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		PublishOutputValue(lineStart.Children["InputLineStartPointX"], new object[] { outcome.MeasureLine.StartX });
		PublishOutputValue(lineStart.Children["InputLineStartPointY"], new object[] { outcome.MeasureLine.StartY });
		PublishOutputValue(lineEnd.Children["InputLineEndPointX"], new object[] { outcome.MeasureLine.EndX });
		PublishOutputValue(lineEnd.Children["InputLineEndPointY"], new object[] { outcome.MeasureLine.EndY });
		PublishOutputValue(RequireOutput("OutputLineAngle"), new object[] { outcome.OutputLineAngle });
		PublishOutputValue(RequireOutput("InputLineAngle"), new object[] { outcome.InputLineAngle });

		if (input.Type == VerticalLineFindAlgorithm.TypePoint)
		{
			SevIO measurePoint = RequireOutput("MeasurePoint");
			PublishOutputValue(measurePoint.Children["InputPointX"], new object[] { outcome.MeasurePoint.X });
			PublishOutputValue(measurePoint.Children["InputPointY"], new object[] { outcome.MeasurePoint.Y });
		}

		SevIO vertical = RequireOutput("VerticalLine");
		SevIO verticalStart = vertical.Children["VerticalLineStartPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输出端口 VerticalLine/VerticalLineStartPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		SevIO verticalEnd = vertical.Children["VerticalLineEndPoint"] ?? throw new InvalidOperationException(
			"垂线查找缺少输出端口 VerticalLine/VerticalLineEndPoint（检查 IMVSVerticalLineFindModu.xml 声明）");
		PublishOutputValue(verticalStart.Children["VerticalLineStartPointX"], new object[] { outcome.VerticalLine.StartX });
		PublishOutputValue(verticalStart.Children["VerticalLineStartPointY"], new object[] { outcome.VerticalLine.StartY });
		PublishOutputValue(verticalEnd.Children["VerticalLineEndPointX"], new object[] { outcome.VerticalLine.EndX });
		PublishOutputValue(verticalEnd.Children["VerticalLineEndPointY"], new object[] { outcome.VerticalLine.EndY });

		SevIO foot = RequireOutput("Foot Point");
		PublishOutputValue(foot.Children["PointProjx"], new object[] { outcome.FootPoint.X });
		PublishOutputValue(foot.Children["PointProjy"], new object[] { outcome.FootPoint.Y });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"垂线查找缺少输出端口 {portName}（检查 IMVSVerticalLineFindModu.xml 声明）");
	}

	/// <summary>
	/// 读枚举参数：Algorithm.xml 的 DefaultValue 是 <c>0</c>，AlgorithmTab 的 Value 是 <c>0x0</c> 形态，
	/// 带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"垂线查找缺少参数 {key}（检查 IMVSVerticalLineFindModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"垂线查找参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
