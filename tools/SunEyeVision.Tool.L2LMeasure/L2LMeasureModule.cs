using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.L2LMeasure;

/// <summary>
/// 线线测量模块（原厂 Measurement/IMVSL2LMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSL2LMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：两条输入直线（起点/终点）→ 交点、夹角、绝对距离、5 个角度标识点 → 4 组判据写 ModuStatus。
/// 参数键与原生模块一致（ChooseCoordinate / SourceSelect / OutputAngleRange /
/// InterXLimit* / InterYLimit* / AngleLimit* / DistLimit*）。
/// 来源选择（原厂 `0x180019190` Process 按 `this+0x1e8` 分派，`0x180022ad0` SetParam 只接受 0/1）：
/// 0=RunParam_Subscribe（订阅两条线，本工具已实现）、1=RunParam_Draw（直线卡尺 1/2，需卡尺查找与拟合链，
/// 尚未迁移）。Algorithm.xml 与 AlgorithmTab 的默认值都是 1，因此默认配置直接报 NotSupportedException。
/// 物理坐标系：原厂仅在「CalibMatrix 输入存在（`0x180015850` 读到 9 个元素后置 this[0x174]=1）且
/// ChooseCoordinate=="2"」时输出物理坐标：`0x180016b20` 对两条线端点与交点做 CalibTrans 并输出
/// MeasureCalibMatrix，线角度/夹角/绝对距离保持像素量；本工具同口径实现，矩阵语义见 <see cref="MeasureCalib"/>。
/// ModuStatus 由本模块按判据写入（原厂 `0x1800167e0`），不交给执行引擎覆盖。
/// </summary>
public class L2LMeasureModule : SevModule
{
	/// <summary>来源选择：订阅（原厂 RunParam_Subscribe）。</summary>
	private const int SourceSubscribe = 0;

	/// <summary>来源选择：绘制（原厂 RunParam_Draw，直线卡尺 1/2）。</summary>
	private const int SourceDraw = 1;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public L2LMeasureModule(object param)
		: base(param, "IMVSL2LMeasureModu")
	{
	}

	/// <summary>
	/// 创建后写入参数页「ROI区域→形状」所需的 RoiType 二进制。
	/// 原厂新建线线测量节点默认形态 = 两条直线卡尺（type=5 + type=5），与用户实机截图一致。
	/// 取证（原厂工具层原生 DLL，非方案文件）：
	/// - DLL：C:/Program Files/VisionMaster4.4.0/Applications/Module(sp)/x64/Measurement/
	///   IMVSL2LMeasureModu/IMVSL2LMeasureModu.dll（sha256 595045eba22580180949f09f16bd7ecfa68e88904448f9b0645d1efb088c675d）。
	/// - CIMVSL2LMeasureModu::ResetMember @0x1800254b0 写入默认卡尺成员：
	///   直线块1 this+0x90 = [0.25,0.25,0.75,0.25,-1.0,0.2,0,nNum=20]；
	///   直线块2 this+0xb0 = [0.25,0.75,0.75,0.75,-1.0,0.2,0,nNum=20]（0x1800257xx.c:101-116）。
	/// - CIMVSL2LMeasureModu::SaveModuleData @0x180024ac0:40-46 把成员直接序列化进 RoiType（长度 0x44=68B）：
	///   this[0x48b8]=5 / this[0x48b9]=0 + memcpy(this+0x48ba, this+0x90, 0x20) → 第一条直线；
	///   this[0x48da]=5 / this[0x48db]=0 + memcpy(this+0x48dc, this+0xb0, 0x20) → 第二条直线。
	/// - CIMVSL2LMeasureModu::FixInitRoi @0x180019690 按同族 _MVBI_BOX_F 使用 this+0x90/+0xb0 两块，印证字段口径。
	/// 字段口径见 framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiLineCaliper.cs:9-29。
	/// 本 DLL 无自有 ResetDefaultRoi，形态来自 ResetMember + SaveModuleData，不是基类 IMAGE(1) 默认；
	/// AlgorithmTab.xml:763-773 的 ROISelecter_Com 亦声明 &lt;ROISelection&gt;LineCaliper&lt;/ROISelection&gt;。
	/// 仅键不存在时写，重开方案不覆盖用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		// 原厂字节（工具层 DLL ResetMember 成员 + SaveModuleData 序列化口径逐字段推导）：
		// 05 00 [RoiLineCaliper 32B] × 2（起终点 0.25,0.25→0.75,0.25 与 0.25,0.75→0.75,0.75，nNum=20）。
		SetBinaryParamDefault("RoiType", Convert.FromHexString(
			"05000000803e0000803e0000403f0000803e000080bfcdcc4c3e0000000014000000" +
			"05000000803e0000403f0000403f0000403f000080bfcdcc4c3e0000000014000000"));
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetProcessInput 的 GetInputImage 校验；图像不参与几何计算
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);
		EnsureSubscribeSource();

		L2LMeasureLine line1 = ReadLine("Input Line 1", "Line1StartPoint", "Line1EndPoint", "Line1");
		L2LMeasureLine line2 = ReadLine("Input Line 2", "Line2StartPoint", "Line2EndPoint", "Line2");
		// 原厂 0x180016b20:187-188 只有 ChooseCoordinate=="2" 才走物理坐标，图像坐标系下即使接了矩阵也不变换。
		MeasureCalib physical = coordinate == L2LMeasureAlgorithm.CoordinateSpec ? calib : null;
		L2LMeasureOptions options = new L2LMeasureOptions
		{
			ChooseCoordinate = coordinate,
			OutputAngleRange = ParseEnum("OutputAngleRange"),
			InterXLimitEnable = ParseBool("InterXLimitEnable"),
			InterXLimitLow = ParseFloat("InterXLimitLow"),
			InterXLimitHigh = ParseFloat("InterXLimitHigh"),
			InterYLimitEnable = ParseBool("InterYLimitEnable"),
			InterYLimitLow = ParseFloat("InterYLimitLow"),
			InterYLimitHigh = ParseFloat("InterYLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistLimitEnable = ParseBool("DistLimitEnable"),
			DistLimitLow = ParseFloat("DistLimitLow"),
			DistLimitHigh = ParseFloat("DistLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		L2LMeasureOutcome outcome = L2LMeasureAlgorithm.Run(line1, line2, options, physical);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(
			L2LMeasureAlgorithm.TransformLine(line1, physical),
			L2LMeasureAlgorithm.TransformLine(line2, physical),
			outcome,
			runTime);
	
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



	/// <summary>
	/// 坐标系取值。原厂 `0x180016b20:181-206` 只在「CalibMatrix 标志为 1 且 ChooseCoordinate=="2"」时输出物理坐标；
	/// 图像坐标系下矩阵连接也不参与变换（原厂同形）。选特定坐标系却无合法矩阵时直接报错，不冒充物理坐标。
	/// 矩阵读取、校验与「全零=未标定」口径见 <see cref="MeasureCalib"/>。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == L2LMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == L2LMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"线线测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"线线测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
	}

	/// <summary>
	/// 原厂 `0x180019190` 在来源选择非 0 时走 FindProcess（直线卡尺 1/2 找线并拟合，`LineChoose` 决定用哪条线），
	/// 该链依赖卡尺查找与拟合能力，本工具未迁移。
	/// </summary>
	private void EnsureSubscribeSource()
	{
		int sourceSelect = ParseEnum("SourceSelect");
		if (sourceSelect == SourceSubscribe)
		{
			return;
		}
		if (sourceSelect == SourceDraw)
		{
			throw new NotSupportedException(
				"线线测量来源选择=绘制（直线卡尺 1/2）需要卡尺查找与拟合链，尚未迁移；请把来源选择改为订阅并连接两条输入直线");
		}
		throw new NotSupportedException($"线线测量来源选择取值 {sourceSelect} 不受支持（0=订阅、1=绘制）");
	}

	/// <summary>
	/// 读一条线段：原厂 `0x180015ab0` 对每条线读 4 个坐标，四个齐备才置在位标志（+0x94 / +0x98）；
	/// `0x180019190` 两条线在位标志任一为 0 时返回 0xE0000309，不做单线降级。
	/// </summary>
	private L2LMeasureLine ReadLine(string groupName, string startPointName, string endPointName, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"线线测量缺少输入端口 {groupName}（检查 IMVSL2LMeasureModu.xml 声明）");
		return new L2LMeasureLine
		{
			StartX = ReadLeaf(group, startPointName, displayName + "PointStartX"),
			StartY = ReadLeaf(group, startPointName, displayName + "PointStartY"),
			EndX = ReadLeaf(group, endPointName, displayName + "PointEndX"),
			EndY = ReadLeaf(group, endPointName, displayName + "PointEndY")
		};
	}

	private double ReadLeaf(SevIO group, string pointName, string leafName)
	{
		SevIO point = group.Children[pointName] ?? throw new InvalidOperationException(
			$"线线测量缺少输入端口 {group.Name}/{pointName}（检查 IMVSL2LMeasureModu.xml 声明）");
		object value = point.Children[leafName]?.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"线线测量输入 {leafName} 本次执行无值（订阅方式下两条直线的四个坐标必填；原厂缺线返回 0xE0000309）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 回填输出（原厂 0x180016b20 的写入顺序：ModuStatus → 直线 1 起点/终点 → InputLine1Angle →
	/// 直线 2 起点/终点 → InputLine2Angle → 交点 → L2LAngle → L2LAbsDist → 5 个角度标识点）。
	/// 角度标识点在退化输入下原厂不写（提前返回），本工具同样整组跳过。
	/// MeasureCalibMatrix 只在物理坐标系下写，本工具该模式未迁移。
	/// </summary>
	private void PublishResult(L2LMeasureLine line1, L2LMeasureLine line2, L2LMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		// 原厂 0x180016b20:187-189 物理模式先写 MeasureCalibMatrix（原样透传 9 个 float）。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

		SevIO measureLine1 = RequireOutput("MeasureLine1");
		SevIO line1Start = measureLine1.Children["MeasureLine1StartPoint"];
		PublishOutputValue(line1Start.Children["InputLine1StartPointX"], new object[] { (float)line1.StartX });
		PublishOutputValue(line1Start.Children["InputLine1StartPointY"], new object[] { (float)line1.StartY });
		SevIO line1End = measureLine1.Children["MeasureLine1EndPoint"];
		PublishOutputValue(line1End.Children["InputLine1EndPointX"], new object[] { (float)line1.EndX });
		PublishOutputValue(line1End.Children["InputLine1EndPointY"], new object[] { (float)line1.EndY });
		PublishOutputValue(RequireOutput("InputLine1Angle"), new object[] { outcome.Line1Angle });

		SevIO measureLine2 = RequireOutput("MeasureLine2");
		SevIO line2Start = measureLine2.Children["MeasureLine2StartPoint"];
		PublishOutputValue(line2Start.Children["InputLine2StartPointX"], new object[] { (float)line2.StartX });
		PublishOutputValue(line2Start.Children["InputLine2StartPointY"], new object[] { (float)line2.StartY });
		SevIO line2End = measureLine2.Children["MeasureLine2EndPoint"];
		PublishOutputValue(line2End.Children["InputLine2EndPointX"], new object[] { (float)line2.EndX });
		PublishOutputValue(line2End.Children["InputLine2EndPointY"], new object[] { (float)line2.EndY });
		PublishOutputValue(RequireOutput("InputLine2Angle"), new object[] { outcome.Line2Angle });

		SevIO intersection = RequireOutput("Intersection");
		PublishOutputValue(intersection.Children["L2LPointInterX"], new object[] { outcome.InterX });
		PublishOutputValue(intersection.Children["L2LPointInterY"], new object[] { outcome.InterY });

		PublishOutputValue(RequireOutput("L2LAngle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("L2LAbsDist"), new object[] { outcome.AbsDist });

		if (!outcome.HasAnglePoints)
		{
			return;
		}
		for (int i = 0; i < outcome.AnglePoints.Length; i++)
		{
			string portName = "ShowAnglePoint" + (i + 1);
			SevIO point = RequireOutput(portName);
			PublishOutputValue(point.Children[portName + "X"], new object[] { outcome.AnglePoints[i].X });
			PublishOutputValue(point.Children[portName + "Y"], new object[] { outcome.AnglePoints[i].Y });
		}
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"线线测量缺少输出端口 {portName}（检查 IMVSL2LMeasureModu.xml 声明）");
	}

	private static object[] ToObjects(float[] values)
	{
		object[] result = new object[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			result[i] = values[i];
		}
		return result;
	}

	private bool ParseBool(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"线线测量缺少参数 {key}（检查 IMVSL2LMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"线线测量缺少参数 {key}（检查 IMVSL2LMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"线线测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	/// <summary>
	/// 读枚举参数：参数页把 ChooseCoordinate/OutputAngleRange/SourceSelect 写成 <c>0x1</c> 形态
	/// （AlgorithmTab 的 EnumEntry Value 与 Algorithm.xml 的 DefaultValue 都是 <c>0x1</c>），
	/// 带 <c>0x</c> 前缀按十六进制解析。
	/// </summary>
	private int ParseEnum(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"线线测量缺少参数 {key}（检查 IMVSL2LMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"线线测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
