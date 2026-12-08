using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.GeometryCreate;

/// <summary>
/// 几何创建模块（原厂 ImageGeneration/GeometryCreate）。
///
/// 端口与参数声明沿用原厂包（GeometryCreate.xml / GeometryCreateAlgorithm.xml /
/// GeometryCreateAlgorithmTab.xml / GeometryCreateDisplay.xml）。
/// 执行链：几何输入（绘制通道读参数页 <c>GeometryType</c> 二进制，订阅通道读输入端口的
/// 点/线/圆/矩形阵列）→ 位置修正（未迁移，连接即报错）→ 输出几何 + 各类条数 + 直线角度 + 模块状态。
/// 参数页「输入类型」只管几何从哪来：绘制值写进二进制参数，订阅值直接走端口；
/// 原生模块运行期不读 InputType/ElementType（GeometryCreate.dll 无这两个参数名），只在端口全空时回落到绘制值。
/// 位置修正未迁移：FixtureInitPointX/FixtureRunPointX 任一连接即抛 NotSupportedException。
/// ModuStatus 按原厂结果定义写入（创建到任一图形为 1，全空为 0）。
/// </summary>
public class GeometryCreateModule : SevModule
{
	/// <summary>圆输出的角度跨度固定 360（原厂只回填圆心与半径，内半径/起始角恒 0）。</summary>
	private const float FullCircleAngleExtend = 360f;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public GeometryCreateModule(object param)
		: base(param, "GeometryCreate")
	{
	}

	/// <summary>
	/// 创建后钩子：参数页「形状」读 <c>GeometryType</c> 二进制，缺失时控件显示黄框。
	/// 仅当参数不存在时写空条目头，重开方案不覆盖用户已画的值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		GeometryCreateParam toolParam = new GeometryCreateParam(ID);
		if (!HasBinaryParam(GeometryCreateParam.RoiName))
		{
			toolParam.WriteEmptyRoi();
		}
	}

	public override void ExecuteModule()
	{
		EnsureFixtureAbsent();

		GeometryCreateInput input = ReadGeometry();
		GeometryCreateOutcome outcome = GeometryCreateAlgorithm.Run(input);
		PublishResult(outcome);
	
		PublishFixture();
	}

	/// <summary>
	/// 位置修正（夹具）：原厂只在夹具有效时把输入 10 个值原样透传到 OutputFixture*。
	/// 证据：IMVSCircleFindModu.dll <c>FUN_18000bba0 @0x18000bba0</c>（CVmAlgModuleBase::ProcessOutput）
	/// 仅当 moduleState+0xc == 1 时写 10 个 OutputFixture* 叶子，不做坐标换算；
	/// 取值与归一化见 IMVSImageFixtureModu.dll <c>FUN_180008100 @0x180008100</c>：
	/// 逐项取值（任一缺失即无效）、角度归一到 (-180,180]、缩放 0 按 1。
	/// 工具层不做坐标变换（原厂亦不做），下游按该信息自行修正。
	/// </summary>
	private void PublishFixture()
	{
		SevIO port = Outputs["Output Position Correction Info"];
		if (port == null)
		{
			throw new InvalidOperationException("缺少输出端口 Output Position Correction Info（位置修正夹具）");
		}
		string[] sources =
		{
			"FixtureInitPointX", "FixtureInitPointY", "FixtureInitAngle", "FixtureInitScaleX", "FixtureInitScaleY",
			"FixtureRunPointX", "FixtureRunPointY", "FixtureRunAngle", "FixtureRunScaleX", "FixtureRunScaleY"
		};
		string[] targets =
		{
			"OutputFixtureInitPointX", "OutputFixtureInitPointY", "OutputFixtureInitAngle",
			"OutputFixtureInitScaleX", "OutputFixtureInitScaleY",
			"OutputFixtureRunPointX", "OutputFixtureRunPointY", "OutputFixtureRunAngle",
			"OutputFixtureRunScaleX", "OutputFixtureRunScaleY"
		};
		double[] values = new double[sources.Length];
		for (int i = 0; i < sources.Length; i++)
		{
			if (Inputs[sources[i]]?.RelateIO == null)
			{
				return;
			}
			object raw = Inputs[sources[i]].GetValue(ExecuteCount, 0);
			if (raw == null)
			{
				return;
			}
			values[i] = Convert.ToDouble(raw, System.Globalization.CultureInfo.InvariantCulture);
		}
		values[2] = FixtureNormalizeAngle(values[2]);
		values[7] = FixtureNormalizeAngle(values[7]);
		for (int i = 0; i < values.Length; i++)
		{
			if ((i == 3 || i == 4 || i == 8 || i == 9) && values[i] == 0.0)
			{
				values[i] = 1.0;
			}
		}
		for (int i = 0; i < targets.Length; i++)
		{
			PublishOutputValue(port.Children[targets[i]], new object[] { (float)values[i] });
		}
	}

	/// <summary>角度归一到 (-180,180]（原厂 IMVSImageFixtureModu.dll FUN_180008100 口径）。</summary>
	private static double FixtureNormalizeAngle(double angle)
	{
		while (angle > 180.0)
		{
			angle -= 360.0;
		}
		while (angle < -180.0)
		{
			angle += 360.0;
		}
		return angle;
	}



	private void EnsureFixtureAbsent()
	{
		if (IsConnected("FixtureInitPointX") || IsConnected("FixtureRunPointX"))
		{
			throw new NotSupportedException("几何创建位置修正（Fixture* 输入）尚未迁移");
		}
	}

	private bool IsConnected(string portName)
	{
		return Inputs[portName]?.RelateIO != null;
	}

	/// <summary>
	/// 读取几何输入：先读端口阵列，四类全空时回落到参数页绘制值（原厂 0x1800097c0 的类型标志：
	/// 只有四类端口参数全部不存在才算绘制通道，任一类有端口值就全走端口）。
	/// </summary>
	private GeometryCreateInput ReadGeometry()
	{
		GeometryCreateInput input = new GeometryCreateInput();

		ReadPointPorts(input);
		ReadLinePorts(input);
		ReadCirclePorts(input);
		ReadBoxPorts(input);

		if (input.Points.Count == 0 && input.Lines.Count == 0 && input.Circles.Count == 0 && input.Boxes.Count == 0)
		{
			ReadDrawParam(input);
		}
		return input;
	}

	private void ReadPointPorts(GeometryCreateInput input)
	{
		double[] xs = ReadPortValues("InputPointX");
		double[] ys = ReadPortValues("InputPointY");
		int count = Math.Min(xs.Length, ys.Length);
		for (int i = 0; i < count; i++)
		{
			input.Points.Add(new GeometryPoint { X = xs[i], Y = ys[i] });
		}
	}

	private void ReadLinePorts(GeometryCreateInput input)
	{
		double[] startXs = ReadPortValues("LinePointStartX");
		double[] startYs = ReadPortValues("LinePointStartY");
		double[] endXs = ReadPortValues("LinePointEndX");
		double[] endYs = ReadPortValues("LinePointEndY");
		int count = Math.Min(Math.Min(startXs.Length, startYs.Length), Math.Min(endXs.Length, endYs.Length));
		for (int i = 0; i < count; i++)
		{
			input.Lines.Add(new GeometryLine
			{
				StartX = startXs[i],
				StartY = startYs[i],
				EndX = endXs[i],
				EndY = endYs[i]
			});
		}
	}

	private void ReadCirclePorts(GeometryCreateInput input)
	{
		double[] centerXs = ReadPortValues("InputCircleCenterX");
		double[] centerYs = ReadPortValues("InputCircleCenterY");
		double[] radii = ReadPortValues("CircleRadius");
		int count = Math.Min(Math.Min(centerXs.Length, centerYs.Length), radii.Length);
		for (int i = 0; i < count; i++)
		{
			input.Circles.Add(new GeometryCircle
			{
				CenterX = centerXs[i],
				CenterY = centerYs[i],
				Radius = radii[i]
			});
		}
	}

	private void ReadBoxPorts(GeometryCreateInput input)
	{
		double[] centerXs = ReadPortValues("InputBoxCenterX");
		double[] centerYs = ReadPortValues("InputBoxCenterY");
		double[] widths = ReadPortValues("InputBoxWidth");
		double[] heights = ReadPortValues("InputBoxHeight");
		double[] angles = ReadPortValues("InputBoxAngle");
		int count = Math.Min(
			Math.Min(Math.Min(centerXs.Length, centerYs.Length), Math.Min(widths.Length, heights.Length)),
			angles.Length);
		for (int i = 0; i < count; i++)
		{
			input.Boxes.Add(new GeometryBox
			{
				CenterX = centerXs[i],
				CenterY = centerYs[i],
				Width = widths[i],
				Height = heights[i],
				Angle = angles[i]
			});
		}
	}

	/// <summary>
	/// 读参数页绘制值（<c>GeometryType</c> 条目流）。条目格式与解析口径在
	/// <see cref="GeometryCreateAlgorithm.ParseDrawEntries"/>（原厂 GeometryCreate.dll:0x180010950），
	/// 这里只补归一化坐标换算所需的图像尺寸。
	/// </summary>
	private void ReadDrawParam(GeometryCreateInput input)
	{
		if (!TryGetBinaryParam(GeometryCreateParam.RoiName, out byte[] data) || data == null
			|| data.Length < GeometryCreateAlgorithm.EntryHeaderLength)
		{
			return;
		}

		(int width, int height) = ReadImageSize();
		input.IsNormalized = true;
		input.ImageWidth = width;
		input.ImageHeight = height;
		GeometryCreateAlgorithm.ParseDrawEntries(data, input);
	}

	/// <summary>读输入图像尺寸：优先用图像端口随图发布的宽高叶子参数，其次取端口上的图像对象。</summary>
	private (int Width, int Height) ReadImageSize()
	{
		int width = ReadLeafInt("InImageWidth");
		int height = ReadLeafInt("InImageHeight");
		if (width > 0 && height > 0)
		{
			return (width, height);
		}
		object raw = Inputs["InImage"]?.GetValue(ExecuteCount, 0);
		if (raw is ImageData image && image.Width > 0 && image.Height > 0)
		{
			return (image.Width, image.Height);
		}
		return (0, 0);
	}

	private int ReadLeafInt(string leafName)
	{
		object value = Inputs["InputImage"]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	/// <summary>读一个输入叶子的本执行所有值；未连接或本轮无值时返回空数组。</summary>
	private double[] ReadPortValues(string leafName)
	{
		SevIO io = Inputs[leafName];
		if (io == null)
		{
			return Array.Empty<double>();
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
				throw new InvalidOperationException($"几何创建输入 {leafName} 第 {i} 个数据在本次执行无值");
			}
			values[i] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		return values;
	}

	/// <summary>
	/// 回填输出（原厂 0x18000a9c0 的 List*/单值/计数/状态段）：列表按条数写，
	/// 非数组输出只在有数据时写首元素；圆的内半径/起始角恒 0、角度跨度恒 360。
	/// </summary>
	private void PublishResult(GeometryCreateOutcome outcome)
	{
		PublishInt("OutputPointNum", outcome.Points.Count);
		PublishInt("LineNum", outcome.Lines.Count);
		PublishInt("CircleNum", outcome.Circles.Count);
		PublishInt("BoxNum", outcome.Boxes.Count);

		if (outcome.Points.Count > 0)
		{
			PublishFloatArray("ListPointX", Select(outcome.Points, p => p.X));
			PublishFloatArray("ListPointY", Select(outcome.Points, p => p.Y));
			PublishFloat("PointX", outcome.Points[0].X);
			PublishFloat("PointY", outcome.Points[0].Y);
		}

		if (outcome.Lines.Count > 0)
		{
			PublishFloatArray("ListStartX", Select(outcome.Lines, l => l.StartX));
			PublishFloatArray("ListStartY", Select(outcome.Lines, l => l.StartY));
			PublishFloatArray("ListEndX", Select(outcome.Lines, l => l.EndX));
			PublishFloatArray("ListEndY", Select(outcome.Lines, l => l.EndY));
			PublishFloatArray("ListLineAngle", outcome.LineAngles.ToArray());
			PublishFloat("StartX", outcome.Lines[0].StartX);
			PublishFloat("StartY", outcome.Lines[0].StartY);
			PublishFloat("EndX", outcome.Lines[0].EndX);
			PublishFloat("EndY", outcome.Lines[0].EndY);
			PublishFloat("LineAngle", outcome.LineAngles[0]);
		}

		if (outcome.Circles.Count > 0)
		{
			PublishFloatArray("ListCircleCenterX", Select(outcome.Circles, c => c.CenterX));
			PublishFloatArray("ListCircleCenterY", Select(outcome.Circles, c => c.CenterY));
			PublishFloatArray("ListRadius", Select(outcome.Circles, c => c.Radius));
			PublishFloatArray("ListCircleInnerRadius", new double[outcome.Circles.Count]);
			PublishFloatArray("ListCircleStartAngle", new double[outcome.Circles.Count]);
			PublishFloatArray("ListCircleAngleExtend", Repeat(outcome.Circles.Count, FullCircleAngleExtend));
			PublishFloat("CircleCenterX", outcome.Circles[0].CenterX);
			PublishFloat("CircleCenterY", outcome.Circles[0].CenterY);
			PublishFloat("Radius", outcome.Circles[0].Radius);
		}

		if (outcome.Boxes.Count > 0)
		{
			PublishFloatArray("ListBoxCenterX", Select(outcome.Boxes, b => b.CenterX));
			PublishFloatArray("ListBoxCenterY", Select(outcome.Boxes, b => b.CenterY));
			PublishFloatArray("ListBoxWidth", Select(outcome.Boxes, b => b.Width));
			PublishFloatArray("ListBoxHeight", Select(outcome.Boxes, b => b.Height));
			PublishFloatArray("ListBoxAngle", Select(outcome.Boxes, b => b.Angle));
		}

		PublishInt("ModuStatus", outcome.Status);
	}

	private static double[] Select<T>(List<T> items, Func<T, double> selector)
	{
		double[] values = new double[items.Count];
		for (int i = 0; i < items.Count; i++)
		{
			values[i] = selector(items[i]);
		}
		return values;
	}

	private static double[] Repeat(int count, double value)
	{
		double[] values = new double[count];
		for (int i = 0; i < count; i++)
		{
			values[i] = value;
		}
		return values;
	}

	private void PublishFloat(string portName, double value)
	{
		PublishOutputValue(RequireOutput(portName), new object[] { (float)value });
	}

	private void PublishInt(string portName, int value)
	{
		PublishOutputValue(RequireOutput(portName), new object[] { value });
	}

	private void PublishFloatArray(string portName, double[] values)
	{
		object[] payload = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			payload[i] = (float)values[i];
		}
		PublishOutputValue(RequireOutput(portName), payload);
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"几何创建缺少输出端口 {portName}（检查 GeometryCreate.xml 声明）");
	}
}
