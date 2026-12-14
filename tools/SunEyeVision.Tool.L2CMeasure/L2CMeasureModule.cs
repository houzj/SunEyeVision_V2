using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.L2CMeasure;

/// <summary>
/// 线圆测量模块（原厂 Measurement/IMVSL2CMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSL2CMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：直线（起点 + 终点）与圆（圆心 + 半径）→ 垂足、垂直距离、直线与圆交点、角度 → 8 组判据写 ModuStatus。
/// 参数键与原生模块一致（ChooseCoordinate / SourceSelect / OutputAngleRange /
/// Inter1XLimit* / Inter1YLimit* / Inter2XLimit* / Inter2YLimit* / ProjXLimit* / ProjYLimit* / AngleLimit* / DistLimit*）。
/// 输入端口：直线挂在 Input Line/LineStartPoint、Input Line/LineEndPoint 的 LinePointStartX/Y、LinePointEndX/Y 上；
/// 圆挂在 InputCircleAnnulus/CircleCenterPoint 的 CircleCenterX/Y 与 CircleRadius、InnerRadius、StartAngle、AngleExtend 上。
/// 原厂 `0x180015e30` 只接受整圆（|InnerRadius|、|StartAngle| ≤ 0.0001，AngleExtend ≈0 或 ≈360），否则返回 0xE000030E，
/// 且直线四点与圆心/半径任一缺失即在位标志为 0，返回 0xE0000309，本模块同样报错。
/// 来源选择（原厂 `0x180018e10` Process 按 `this+0x3fc` 分派，`0x180022f10` SetParam 只接受 0/1）：
/// 0=RunParam_Subscribe（订阅直线与圆，本工具已实现）、1=RunParam_Draw（直线/圆查找并拟合，尚未迁移）。
/// Algorithm.xml 与 AlgorithmTab 的默认值都是 1，因此默认配置直接报 NotSupportedException。
/// 物理坐标系：原厂仅在「CalibMatrix 输入存在（`0x180015750` 读 9 个元素后置 this[0x14b6c]=1）且
/// ChooseCoordinate=="2"」时输出物理坐标：`0x180017260` 输出 MeasureCalibMatrix、对直线两端与圆心、
/// 两个交点与垂足做 CalibTrans；半径/直线角度/夹角/距离保持像素量。本工具同口径实现，
/// 矩阵语义见 <see cref="MeasureCalib"/>。
/// 位置修正输入原厂只在绘制方式（FindProcess）使用，订阅链 `0x180015e30` 不读取，本工具同样不消费。
/// 输出顺序照原厂 `0x180017260`：ModuStatus → 直线起点/终点 → 直线角度 → 圆心 → 圆半径 →
/// 圆环（圆心/半径/内径 0/起始角 0/角度范围 360）→ 交点 1 → 交点 2 → 垂足 → 角度 → 距离；
/// 状态为 0（判据越界）时原厂除 ModuStatus 外不写任何结果端口，本模块同样跳过。
/// ModuStatus 由本模块按判据写入（原厂 `0x180016c40`），不交给执行引擎覆盖。
/// </summary>
public class L2CMeasureModule : SevModule
{
	/// <summary>来源选择：订阅（原厂 RunParam_Subscribe）。</summary>
	private const int SourceSubscribe = 0;

	/// <summary>来源选择：绘制（原厂 RunParam_Draw，直线/圆查找）。</summary>
	private const int SourceDraw = 1;

	/// <summary>弧段校验容差（原厂 `0x180015e30` 的 0.0001）。</summary>
	private const double ArcTolerance = 0.0001;

	/// <summary>整圆的角度范围（原厂 `0x180017260` 回填的 0x43b40000 = 360f）。</summary>
	private const float FullAngleExtend = 360f;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public L2CMeasureModule(object param)
		: base(param, "IMVSL2CMeasureModu")
	{
	}

	/// <summary>
	/// 创建后写入参数页「ROI区域→形状」所需的 RoiType 二进制。
	/// 原厂新建线圆测量节点默认形态 = 一条直线卡尺 + 一条圆卡尺（type=5 + type=6），与用户实机截图一致。
	/// 取证（原厂工具层原生 DLL，非方案文件）：
	/// - DLL：C:/Program Files/VisionMaster4.4.0/Applications/Module(sp)/x64/Measurement/
	///   IMVSL2CMeasureModu/IMVSL2CMeasureModu.dll（sha256 833258c325f85c0d1962dd2d80760f8a6c437034cfdab380a20d2b4693f895cf）。
	/// - CIMVSL2CMeasureModu::ResetMember @0x1800263a0 写入默认卡尺成员：
	///   直线块 this+0xc0 = [0.25,0.25,0.75,0.25,-1.0,0.2,0,nNum=20]（0x1800263a0.c 中 this+0xc0..0xdc 赋值）；
	///   圆块   this+0xe0 = [0.5,0.75,0.1,0,0,0.05,-1.0,nNum=30]（同文件 this+0xe0..0xfc 赋值）。
	/// - CIMVSL2CMeasureModu::SaveModuleData @0x1800259b0:51-57 把成员直接序列化进 RoiType（长度 0x44=68B）：
	///   this[0x4ad0]=5 / this[0x4ad1]=0 + memcpy(this+0x4ad2, this+0xc0, 0x20) → 直线条目；
	///   this[0x4af2]=6 / this[0x4af3]=0 + memcpy(this+0x4af4, this+0xe0, 0x20) → 圆条目。
	/// - CIMVSL2CMeasureModu::SetParam @0x180022f10:241-312 按同一布局解析（RoiType 前 32B→this+0xc0，
	///   后 32B→this+0xe0，e0/e4=圆心、e8=半径、f4=宽度），印证成员与字节一一对应。
	/// 字段口径见 framework/SunEyeVision.PlatformSDKCS/Sev.PlatformSDKCS/RoiLineCaliper.cs:9-29、
	/// RoiCircleCaliper.cs:9-29；本 DLL 无自有 ResetDefaultRoi，形态来自 ResetMember + SaveModuleData。
	/// 缺键时客户端 ModuleParam 读 GetBinaryData 返回 E0000001，ROISelecter.GetBinaryData 吞异常后
	/// 形状栏空白；这里只在首次创建（键不存在）时补原厂默认值，不绘制、不改写用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		// 原厂字节（工具层 DLL ResetMember 成员 + SaveModuleData 序列化口径逐字段推导）：
		// 05 00 [RoiLineCaliper 32B]（起终点 0.25,0.25→0.75,0.25，nNum=20）
		// + 06 00 [RoiCircleCaliper 32B]（圆心 0.5,0.75，半径 0.1，nNum=30）。
		SetBinaryParamDefault("RoiType", Convert.FromHexString(
			"05000000803e0000803e0000403f0000803e000080bfcdcc4c3e0000000014000000" +
			"06000000003f0000403fcdcccc3d0000000000000000cdcc4c3d000080bf1e000000"));
	}

	public override void ExecuteModule()
	{
		ValidateImageInputIntegrity(); // 原厂 GetProcessInput 的 GetInputImage 校验；图像不参与几何计算
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);
		EnsureSubscribeSource();

		L2CMeasureLine line = ReadLine();
		L2CMeasureCircle circle = ReadCircle();
		// 原厂 0x180017260:154-156 只有 ChooseCoordinate=="2" 才走物理坐标，图像坐标系下即使接了矩阵也不变换。
		MeasureCalib physical = coordinate == L2CMeasureAlgorithm.CoordinateSpec ? calib : null;
		L2CMeasureOptions options = new L2CMeasureOptions
		{
			ChooseCoordinate = coordinate,
			OutputAngleRange = ParseEnum("OutputAngleRange"),
			Inter1XLimitEnable = ParseBool("Inter1XLimitEnable"),
			Inter1XLimitLow = ParseFloat("Inter1XLimitLow"),
			Inter1XLimitHigh = ParseFloat("Inter1XLimitHigh"),
			Inter1YLimitEnable = ParseBool("Inter1YLimitEnable"),
			Inter1YLimitLow = ParseFloat("Inter1YLimitLow"),
			Inter1YLimitHigh = ParseFloat("Inter1YLimitHigh"),
			Inter2XLimitEnable = ParseBool("Inter2XLimitEnable"),
			Inter2XLimitLow = ParseFloat("Inter2XLimitLow"),
			Inter2XLimitHigh = ParseFloat("Inter2XLimitHigh"),
			Inter2YLimitEnable = ParseBool("Inter2YLimitEnable"),
			Inter2YLimitLow = ParseFloat("Inter2YLimitLow"),
			Inter2YLimitHigh = ParseFloat("Inter2YLimitHigh"),
			ProjXLimitEnable = ParseBool("ProjXLimitEnable"),
			ProjXLimitLow = ParseFloat("ProjXLimitLow"),
			ProjXLimitHigh = ParseFloat("ProjXLimitHigh"),
			ProjYLimitEnable = ParseBool("ProjYLimitEnable"),
			ProjYLimitLow = ParseFloat("ProjYLimitLow"),
			ProjYLimitHigh = ParseFloat("ProjYLimitHigh"),
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistLimitEnable = ParseBool("DistLimitEnable"),
			DistLimitLow = ParseFloat("DistLimitLow"),
			DistLimitHigh = ParseFloat("DistLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		L2CMeasureOutcome outcome = L2CMeasureAlgorithm.Run(line, circle, options, physical);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		// 原厂 0x180017260:169-171 先在输入结构体上就地 CalibTrans，再从同一份结构体写直线/圆端口（半径保持像素量）。
		PublishResult(TransformLine(line, physical), TransformCircle(circle, physical), outcome, runTime);
	
		PublishFixture();
	}

	/// <summary>按标定矩阵变换线段两个端点（线段角度不参与，原厂 CalibTrans 只换点坐标）。</summary>
	public static L2CMeasureLine TransformLine(L2CMeasureLine line, MeasureCalib calib)
	{
		if (calib == null)
		{
			return line;
		}
		double startX = line.StartX;
		double startY = line.StartY;
		double endX = line.EndX;
		double endY = line.EndY;
		calib.Apply(ref startX, ref startY);
		calib.Apply(ref endX, ref endY);
		line.StartX = startX;
		line.StartY = startY;
		line.EndX = endX;
		line.EndY = endY;
		return line;
	}

	/// <summary>按标定矩阵变换圆心（半径不参与，原厂 CalibTrans 只换点坐标）。</summary>
	public static L2CMeasureCircle TransformCircle(L2CMeasureCircle circle, MeasureCalib calib)
	{
		if (calib == null)
		{
			return circle;
		}
		double x = circle.CenterX;
		double y = circle.CenterY;
		calib.Apply(ref x, ref y);
		circle.CenterX = x;
		circle.CenterY = y;
		return circle;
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
	/// 坐标系取值。原厂 `0x180017260:154-156` 只在「CalibMatrix 标志为 1 且 ChooseCoordinate=="2"」时输出物理坐标；
	/// 图像坐标系下矩阵连接也不参与变换（原厂同形）。选特定坐标系却无合法矩阵时直接报错，不冒充物理坐标。
	/// 矩阵读取、校验与「全零=未标定」口径见 <see cref="MeasureCalib"/>。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == L2CMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == L2CMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"线圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"线圆测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
	}

	/// <summary>
	/// 原厂 `0x180018e10` 在来源选择非 0 时走 FindProcess（直线/圆卡尺查找并拟合），
	/// 该链依赖直线查找与圆查找能力，本工具未迁移。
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
				"线圆测量来源选择=绘制（直线/圆查找）需要查找与拟合链，尚未迁移；请把来源选择改为订阅并连接直线与圆");
		}
		throw new NotSupportedException($"线圆测量来源选择取值 {sourceSelect} 不受支持（0=订阅、1=绘制）");
	}

	/// <summary>
	/// 读输入直线：原厂 `0x180015e30` 依次读 LinePointStartX/Y、LinePointEndX/Y，
	/// 四点齐备才置直线在位标志。
	/// </summary>
	private L2CMeasureLine ReadLine()
	{
		SevIO group = Inputs["Input Line"] ?? throw new InvalidOperationException(
			"线圆测量缺少输入端口 Input Line（检查 IMVSL2CMeasureModu.xml 声明）");
		SevIO start = group.Children["LineStartPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输入端口 Input Line/LineStartPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		SevIO end = group.Children["LineEndPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输入端口 Input Line/LineEndPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		return new L2CMeasureLine
		{
			StartX = ReadLeaf(start, "LinePointStartX", "直线起点 X"),
			StartY = ReadLeaf(start, "LinePointStartY", "直线起点 Y"),
			EndX = ReadLeaf(end, "LinePointEndX", "直线终点 X"),
			EndY = ReadLeaf(end, "LinePointEndY", "直线终点 Y")
		};
	}

	/// <summary>
	/// 读输入圆：原厂 `0x180015e30` 依次读 Radius、CenterX、CenterY（三者齐备才置在位标志），
	/// 再忽略错误地读 InnerRadius / StartAngle / AngleExtend（缺失按 0）；
	/// 后三者不满足整圆条件时原厂返回 0xE000030E，本工具同样拒绝。
	/// </summary>
	private L2CMeasureCircle ReadCircle()
	{
		SevIO group = Inputs["InputCircleAnnulus"] ?? throw new InvalidOperationException(
			"线圆测量缺少输入端口 InputCircleAnnulus（检查 IMVSL2CMeasureModu.xml 声明）");
		SevIO center = group.Children["CircleCenterPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输入端口 InputCircleAnnulus/CircleCenterPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		L2CMeasureCircle circle = new L2CMeasureCircle
		{
			Radius = ReadLeaf(group, "CircleRadius", "圆半径"),
			CenterX = ReadLeaf(center, "CircleCenterX", "圆心 X"),
			CenterY = ReadLeaf(center, "CircleCenterY", "圆心 Y")
		};
		double innerRadius = ReadOptionalLeaf(group, "CircleInnerRadius");
		double startAngle = ReadOptionalLeaf(group, "CircleStartAngle");
		double angleExtend = ReadOptionalLeaf(group, "CircleAngleExtend");
		if (Math.Abs(innerRadius) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"线圆测量圆内径 {innerRadius} 非 0：原厂 0x180015e30 只接受整圆，返回 0xE000030E");
		}
		if (Math.Abs(startAngle) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"线圆测量圆起始角 {startAngle} 非 0：原厂 0x180015e30 只接受整圆，返回 0xE000030E");
		}
		if (Math.Abs(angleExtend) >= ArcTolerance && Math.Abs(angleExtend - FullAngleExtend) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"线圆测量圆角度范围 {angleExtend} 不是整圆（0 或 360）：原厂 0x180015e30 返回 0xE000030E");
		}
		return circle;
	}

	private double ReadLeaf(SevIO group, string leafName, string displayName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"线圆测量缺少输入端口 {group.Name}/{leafName}（检查 IMVSL2CMeasureModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"线圆测量输入 {displayName} 本次执行无值（订阅方式下直线四点与圆心/半径必填；原厂缺线或缺圆返回 0xE0000309）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>原厂对 InnerRadius / StartAngle / AngleExtend 不检查读取结果，缺失按 0 处理。</summary>
	private double ReadOptionalLeaf(SevIO group, string leafName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"线圆测量缺少输入端口 {group.Name}/{leafName}（检查 IMVSL2CMeasureModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		return value == null ? 0.0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 回填输出（原厂 0x180017260 的写入顺序：ModuStatus → 直线起点/终点 → 直线角度 → 圆心 → 圆半径 →
	/// 圆环 → 交点 1 → 交点 2 → 垂足 → 角度 → 距离）。判据越界（Status=0）时原厂只写 ModuStatus，
	/// 其余结果端口整组不写，本模块保持一致；卡尺检测区、位置修正与 MeasureCalibMatrix
	/// 只在绘制方式/物理坐标系下写，本工具两种模式未迁移，整组不写。
	/// </summary>
	private void PublishResult(L2CMeasureLine line, L2CMeasureCircle circle, L2CMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过、0=NG（下文 if (Status == 0) 分支即 NG）；ModuStatus 端口由引擎统一发布。
		ReportedResultOk = outcome.Status == 1;
		if (outcome.Status == 0)
		{
			return;
		}

		// 原厂 0x180017260:154-157 在判据通过后、写直线/圆之前输出 MeasureCalibMatrix（原样透传 9 个 float）。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

		SevIO measureLine = RequireOutput("MeasureLine");
		SevIO lineStart = measureLine.Children["MeasureLineStartPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输出端口 MeasureLine/MeasureLineStartPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		SevIO lineEnd = measureLine.Children["MeasureLineEndPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输出端口 MeasureLine/MeasureLineEndPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		PublishOutputValue(lineStart.Children["InputLineStartPointX"], new object[] { (float)line.StartX });
		PublishOutputValue(lineStart.Children["InputLineStartPointY"], new object[] { (float)line.StartY });
		PublishOutputValue(lineEnd.Children["InputLineEndPointX"], new object[] { (float)line.EndX });
		PublishOutputValue(lineEnd.Children["InputLineEndPointY"], new object[] { (float)line.EndY });
		PublishOutputValue(RequireOutput("InputLineAngle"), new object[] { outcome.LineAngle });

		SevIO measureCircle = RequireOutput("MeasureCircle");
		SevIO circleCenter = measureCircle.Children["MeasureCircleCenterPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输出端口 MeasureCircle/MeasureCircleCenterPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		PublishOutputValue(circleCenter.Children["InputCircleCenterPointX"], new object[] { (float)circle.CenterX });
		PublishOutputValue(circleCenter.Children["InputCircleCenterPointY"], new object[] { (float)circle.CenterY });
		PublishOutputValue(measureCircle.Children["InputCircleRadius"], new object[] { (float)circle.Radius });

		SevIO annulus = RequireOutput("MeasureCircleAnnulus");
		SevIO annulusCenter = annulus.Children["InputCircleAnnulusCenterPoint"] ?? throw new InvalidOperationException(
			"线圆测量缺少输出端口 MeasureCircleAnnulus/InputCircleAnnulusCenterPoint（检查 IMVSL2CMeasureModu.xml 声明）");
		PublishOutputValue(annulusCenter.Children["InputCircleAnnulusCenterPointX"], new object[] { (float)circle.CenterX });
		PublishOutputValue(annulusCenter.Children["InputCircleAnnulusCenterPointY"], new object[] { (float)circle.CenterY });
		PublishOutputValue(annulus.Children["InputCircleAnnulusRadius"], new object[] { (float)circle.Radius });
		PublishOutputValue(annulus.Children["InputCircleAnnulusInnerRadius"], new object[] { 0f });
		PublishOutputValue(annulus.Children["InputCircleAnnulusStartAngle"], new object[] { 0f });
		PublishOutputValue(annulus.Children["InputCircleAnnulusAngleExtend"], new object[] { FullAngleExtend });

		SevIO intersection1 = RequireOutput("Intersection 1");
		PublishOutputValue(intersection1.Children["PointInter1x"], new object[] { outcome.InterPoint1.X });
		PublishOutputValue(intersection1.Children["PointInter1y"], new object[] { outcome.InterPoint1.Y });

		SevIO intersection2 = RequireOutput("Intersection 2");
		PublishOutputValue(intersection2.Children["PointInter2x"], new object[] { outcome.InterPoint2.X });
		PublishOutputValue(intersection2.Children["PointInter2y"], new object[] { outcome.InterPoint2.Y });

		SevIO foot = RequireOutput("Foot Point");
		PublishOutputValue(foot.Children["PointProjx"], new object[] { outcome.ProjectPoint.X });
		PublishOutputValue(foot.Children["PointProjy"], new object[] { outcome.ProjectPoint.Y });

		PublishOutputValue(RequireOutput("Angle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("Dist"), new object[] { outcome.Dist });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"线圆测量缺少输出端口 {portName}（检查 IMVSL2CMeasureModu.xml 声明）");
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
			throw new InvalidOperationException($"线圆测量缺少参数 {key}（检查 IMVSL2CMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"线圆测量缺少参数 {key}（检查 IMVSL2CMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"线圆测量参数 {key} 取值无法解析：{text}");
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
			throw new InvalidOperationException($"线圆测量缺少参数 {key}（检查 IMVSL2CMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"线圆测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
