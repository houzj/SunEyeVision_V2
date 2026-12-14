using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.C2CMeasure;

/// <summary>
/// 圆圆测量模块（原厂 Measurement/IMVSC2CMeasureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSC2CMeasureModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 执行链：两圆（圆心 + 半径）→ 圆心距、圆心连线角度、两圆交点、位置关系 → 6 组判据写 ModuStatus。
/// 参数键与原生模块一致（ChooseCoordinate / SourceSelect / OutputAngleRange /
/// Inter1XLimit* / Inter1YLimit* / Inter2XLimit* / Inter2YLimit* / AngleLimit* / DistLimit*）。
/// 输入端口只声明圆环（InputCircleAnnulus1/2，Style=ROIANNULUS），圆参数挂在
/// CircleCenterPoint1/2 与 InputCircle1/2Radius、InnerRadius、StartAngle、AngleExtend 上；
/// 原厂 `0x18000baa0` 只接受整圆（|InnerRadius|、|StartAngle| ≤ 0.0001，AngleExtend ≈0 或 ≈360），
/// 否则返回 0xE000030E，本模块同样报错。
/// 来源选择（原厂 `0x18000d9f0` Process 按 `this+0x3e0` 分派，`0x180014960` SetParam 只接受 0/1）：
/// 0=RunParam_Subscribe（订阅两个圆，本工具已实现）、1=RunParam_Draw（圆卡尺 1/2 查找并拟合，
/// 尚未迁移）。Algorithm.xml 与 AlgorithmTab 的默认值都是 1，因此默认配置直接报 NotSupportedException。
/// 物理坐标系：原厂只在 CalibMatrix 输入存在时（`0x18000b590` 读 9 个元素后置 this[0x14b74]=1，
/// `0x18000cb00` 对圆心与交点做 CalibTrans 并输出 MeasureCalibMatrix）输出物理坐标；本工具同口径实现，
/// 矩阵语义见 <see cref="MeasureCalib"/>（图像 pixel → 物理 world，行优先 3×3）。
/// 位置修正输入原厂只在绘制方式（FindProcess）使用，订阅链 `0x18000baa0` 不读取，本工具同样不消费。
/// 输出顺序照原厂 `0x18000cb00`：ModuStatus → 圆 1 → 圆环 1 → 圆 2 → 圆环 2 →
/// 交点 1 → 交点 2 → 角度 → 距离 → C2CType；圆环输出固定回填内径 0、起始角 0、角度范围 360。
/// ModuStatus 由本模块按判据自报（原厂 `0x18000c8f0` 的 1/0 语义），端口值由执行引擎统一发布。
/// </summary>
public class C2CMeasureModule : SevModule
{
	/// <summary>来源选择：订阅（原厂 RunParam_Subscribe）。</summary>
	private const int SourceSubscribe = 0;

	/// <summary>来源选择：绘制（原厂 RunParam_Draw，圆卡尺 1/2）。</summary>
	private const int SourceDraw = 1;

	/// <summary>弧段校验容差（原厂 `0x18000baa0` 的 0.0001）。</summary>
	private const double ArcTolerance = 0.0001;

	/// <summary>整圆的角度范围（原厂 `0x18000cb00` 回填的 0x43b40000 = 360f）。</summary>
	private const float FullAngleExtend = 360f;

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public C2CMeasureModule(object param)
		: base(param, "IMVSC2CMeasureModu")
	{
	}

	/// <summary>
	/// 创建后写入参数页「ROI区域→形状」所需的 RoiType 二进制。
	///
	/// 偏移纠偏：上次报告的 4011837（vm-full）/ 3866157（vm-comm）是 MoudleFrame 里
	/// 「RoiType」参数名字符串的位置，不是值。按「参数名 + 263 = 长度字节、+264 = 值」的
	/// 原厂条目结构重新取证，C2C 节点 RoiType 的值实际在
	/// vm-full.sol!SolutionFile/MoudleFrame 偏移 4012101（长度字节 4012100 = 02）与
	/// vm-comm.sol 偏移 3866421（长度字节 3866420 = 02），两方案均为 2 字节 01 00（FullScreen 头）。
	///
	/// 但该值不能照搬：C2C 参数页 IMVSC2CMeasureModuAlgorithmTab.xml:656 声明
	/// FullScreenEnable=False，ROISelecter.NormalizeParseRoiProtocol 遇 FullScreen/Avoid
	/// 直接 return、不生成任何 ROI 条目（framework/.../ROISelecter.cs:2373-2375），形状栏必然空白。
	/// 改用原厂同族证据：线圆测量（IMVSL2CMeasureModu，参数页同为 ROISelecter_Com +
	/// FullScreenEnable=False）的原厂 RoiType 是两条圆卡尺：vm-full 偏移 4074037（长度字节
	/// 4074036 = 0x44 = 68，68 字节）与 vm-comm 偏移 3928357 逐字节一致，
	/// 即 L2CMeasureModule.cs:63-66 已落地的字节。C2C 的「绘制」来源同样是圆卡尺 1/2
	/// （见本类 EnsureSubscribeSource / 原厂 RunParam_Draw），故照搬该同族默认结构。
	///
	/// 缺键时 ModuleParam 读 GetBinaryData 返回 E0000001，ROISelecter.GetBinaryData 吞异常后
	/// 形状栏同样空白；这里只在首次创建（键不存在）时补默认值，不改写用户已保存值。
	/// </summary>
	protected override void OnModuleCreated()
	{
		// 原厂同族字节（IMVSL2CMeasureModu）：06 00 [RoiCircleCaliper 32B] × 2，中心 0.5/0.25 与 0.5/0.75，nNum=30。
		SetBinaryParamDefault("RoiType", Convert.FromHexString(
			"06000000003f0000803ecdcccc3d0000000000000000cdcc4c3dabaaaa3b1e000000" +
			"06000000003f0000403fcdcccc3d0000000000000000cdcc4c3dabaaaa3b1e000000"));
	}

	public override void ExecuteModule()
	{
		// 原厂 GetProcessInput 先经 FUN_1800080c0 校验 InputImage 完整性；图像不参与几何计算。
		ValidateImageInputIntegrity();
		MeasureCalib calib = MeasureCalib.ReadInputOrNull(Inputs["CalibMatrix"], ExecuteCount);
		int coordinate = ParseEnum("ChooseCoordinate");
		ValidateCoordinate(coordinate, calib);
		EnsureSubscribeSource();

		C2CMeasureCircle circle1 = ReadCircle("InputCircleAnnulus1", "CircleCenterPoint1", "InputCircle1", "圆 1");
		C2CMeasureCircle circle2 = ReadCircle("InputCircleAnnulus2", "CircleCenterPoint2", "InputCircle2", "圆 2");
		C2CMeasureOptions options = new C2CMeasureOptions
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
			AngleLimitEnable = ParseBool("AngleLimitEnable"),
			AngleLimitLow = ParseFloat("AngleLimitLow"),
			AngleLimitHigh = ParseFloat("AngleLimitHigh"),
			DistLimitEnable = ParseBool("DistLimitEnable"),
			DistLimitLow = ParseFloat("DistLimitLow"),
			DistLimitHigh = ParseFloat("DistLimitHigh")
		};

		long started = Stopwatch.GetTimestamp();
		C2CMeasureOutcome outcome = C2CMeasureAlgorithm.Run(circle1, circle2, options, calib);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		// 原厂先在输入结构体上就地做 CalibTrans，再从同一份结构体写圆/圆环端口（半径保持像素量）。
		PublishResult(TransformCircle(circle1, calib), TransformCircle(circle2, calib), outcome, runTime);
	
		PublishFixture();
	}

	/// <summary>按标定矩阵变换圆心（半径不参与，原厂 CalibTrans 只换点坐标）。</summary>
	public static C2CMeasureCircle TransformCircle(C2CMeasureCircle circle, MeasureCalib calib)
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
	/// 坐标系取值。原厂 C2C 只在 CalibMatrix 存在时输出物理坐标（`0x18000b590` 置 this[0x14b74]=1、
	/// `0x18000cb00` 只判该标志），ChooseCoordinate 本身不参与分派；矩阵读取、校验与「全零=未标定」
	/// 口径见 <see cref="MeasureCalib"/>。选择“特定坐标系”却无合法矩阵时不能冒充物理坐标，直接报错。
	/// </summary>
	private static void ValidateCoordinate(int coordinate, MeasureCalib calib)
	{
		if (coordinate == C2CMeasureAlgorithm.CoordinateImage)
		{
			return;
		}
		if (coordinate == C2CMeasureAlgorithm.CoordinateSpec)
		{
			if (calib == null)
			{
				throw new NotSupportedException(
					"圆圆测量坐标系选择=特定坐标系需要已连接且合法的 CalibMatrix；当前无标定矩阵");
			}
			return;
		}
		throw new NotSupportedException($"圆圆测量坐标系取值 {coordinate} 不受支持（1=图像坐标系、2=特定坐标系）");
	}

	/// <summary>
	/// 原厂 `0x18000d9f0` 在来源选择非 0 时走 FindProcess（圆卡尺 1/2 找圆并拟合，`CircleChoose` 决定用哪个卡尺），
	/// 该链依赖圆查找与拟合能力，本工具未迁移。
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
				"圆圆测量来源选择=绘制（圆卡尺 1/2）需要圆查找与拟合链，尚未迁移；请把来源选择改为订阅并连接两个输入圆");
		}
		throw new NotSupportedException($"圆圆测量来源选择取值 {sourceSelect} 不受支持（0=订阅、1=绘制）");
	}

	/// <summary>
	/// 读一个输入圆：原厂 `0x18000baa0` 依次读 Radius、CenterX、CenterY（三者齐备才置在位标志），
	/// 再忽略错误地读 InnerRadius / StartAngle / AngleExtend（缺失按 0）；
	/// 后三者不满足整圆条件时原厂返回 0xE000030E，本工具同样拒绝。
	/// </summary>
	private C2CMeasureCircle ReadCircle(string groupName, string pointName, string prefix, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"圆圆测量缺少输入端口 {groupName}（检查 IMVSC2CMeasureModu.xml 声明）");
		SevIO center = group.Children[pointName] ?? throw new InvalidOperationException(
			$"圆圆测量缺少输入端口 {groupName}/{pointName}（检查 IMVSC2CMeasureModu.xml 声明）");
		C2CMeasureCircle circle = new C2CMeasureCircle
		{
			Radius = ReadLeaf(group, prefix + "Radius", displayName + "半径"),
			CenterX = ReadLeaf(center, prefix + "CenterX", displayName + "圆心 X"),
			CenterY = ReadLeaf(center, prefix + "CenterY", displayName + "圆心 Y")
		};
		double innerRadius = ReadOptionalLeaf(group, prefix + "InnerRadius");
		double startAngle = ReadOptionalLeaf(group, prefix + "StartAngle");
		double angleExtend = ReadOptionalLeaf(group, prefix + "AngleExtend");
		if (Math.Abs(innerRadius) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"圆圆测量{displayName}内径 {innerRadius} 非 0：原厂 0x18000baa0 只接受整圆，返回 0xE000030E");
		}
		if (Math.Abs(startAngle) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"圆圆测量{displayName}起始角 {startAngle} 非 0：原厂 0x18000baa0 只接受整圆，返回 0xE000030E");
		}
		if (Math.Abs(angleExtend) >= ArcTolerance && Math.Abs(angleExtend - FullAngleExtend) > ArcTolerance)
		{
			throw new InvalidOperationException(
				$"圆圆测量{displayName}角度范围 {angleExtend} 不是整圆（0 或 360）：原厂 0x18000baa0 返回 0xE000030E");
		}
		return circle;
	}

	private double ReadLeaf(SevIO group, string leafName, string displayName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"圆圆测量缺少输入端口 {group.Name}/{leafName}（检查 IMVSC2CMeasureModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			throw new InvalidOperationException(
				$"圆圆测量输入 {displayName} 本次执行无值（订阅方式下两圆的圆心与半径必填；原厂缺圆返回 0xE0000309）");
		}
		return Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>原厂对 InnerRadius / StartAngle / AngleExtend 不检查读取结果，缺失按 0 处理。</summary>
	private double ReadOptionalLeaf(SevIO group, string leafName)
	{
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"圆圆测量缺少输入端口 {group.Name}/{leafName}（检查 IMVSC2CMeasureModu.xml 声明）");
		object value = leaf.GetValue(ExecuteCount, 0);
		return value == null ? 0.0 : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 回填输出（原厂 0x18000cb00 的写入顺序：ModuStatus → 圆 1 → 圆环 1 → 圆 2 → 圆环 2 →
	/// 交点 1 → 交点 2 → 角度 → 距离 → C2CType）。
	/// MeasureCalibMatrix、卡尺检测区与位置修正输出只在物理坐标系/绘制方式下写，本工具三种模式未迁移，整组不写。
	/// </summary>
	private void PublishResult(C2CMeasureCircle circle1, C2CMeasureCircle circle2, C2CMeasureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂 6 组判据全过为 1、任一越界为 0（0x18000c8f0）；ModuStatus 端口由引擎统一发布，这里只自报结果状态。
		ReportedResultOk = outcome.Status == 1;

		// 原厂 0x18000cb00:100-119：物理模式先写 MeasureCalibMatrix（原样透传 9 个 float），再写圆/圆环/交点。
		if (outcome.CalibMatrixValues != null)
		{
			PublishOutputValue(RequireOutput("MeasureCalibMatrix"), ToObjects(outcome.CalibMatrixValues));
		}

		SevIO measureCircle1 = RequireOutput("MeasureCircle1");
		SevIO circle1Center = measureCircle1.Children["MeasureCircle1CenterPoint"] ?? throw new InvalidOperationException(
			"圆圆测量缺少输出端口 MeasureCircle1/MeasureCircle1CenterPoint（检查 IMVSC2CMeasureModu.xml 声明）");
		PublishOutputValue(circle1Center.Children["Circle1CenterX"], new object[] { (float)circle1.CenterX });
		PublishOutputValue(circle1Center.Children["Circle1CenterY"], new object[] { (float)circle1.CenterY });
		PublishOutputValue(measureCircle1.Children["Circle1Radius"], new object[] { (float)circle1.Radius });

		SevIO annulus1 = RequireOutput("MeasureCircleAnnulus1");
		SevIO annulus1Center = annulus1.Children["MeasureCircleAnnulus1CenterPoint"] ?? throw new InvalidOperationException(
			"圆圆测量缺少输出端口 MeasureCircleAnnulus1/MeasureCircleAnnulus1CenterPoint（检查 IMVSC2CMeasureModu.xml 声明）");
		PublishOutputValue(annulus1Center.Children["CircleAnnulus1CenterX"], new object[] { (float)circle1.CenterX });
		PublishOutputValue(annulus1Center.Children["CircleAnnulus1CenterY"], new object[] { (float)circle1.CenterY });
		PublishOutputValue(annulus1.Children["CircleAnnulus1Radius"], new object[] { (float)circle1.Radius });
		PublishOutputValue(annulus1.Children["CircleAnnulus1InnerRadius"], new object[] { 0f });
		PublishOutputValue(annulus1.Children["CircleAnnulus1StartAngle"], new object[] { 0f });
		PublishOutputValue(annulus1.Children["CircleAnnulus1AngleExtend"], new object[] { FullAngleExtend });

		SevIO measureCircle2 = RequireOutput("MeasureCircle2");
		SevIO circle2Center = measureCircle2.Children["MeasureCircle2CenterPoint"] ?? throw new InvalidOperationException(
			"圆圆测量缺少输出端口 MeasureCircle2/MeasureCircle2CenterPoint（检查 IMVSC2CMeasureModu.xml 声明）");
		PublishOutputValue(circle2Center.Children["Circle2CenterX"], new object[] { (float)circle2.CenterX });
		PublishOutputValue(circle2Center.Children["Circle2CenterY"], new object[] { (float)circle2.CenterY });
		PublishOutputValue(measureCircle2.Children["Circle2Radius"], new object[] { (float)circle2.Radius });

		SevIO annulus2 = RequireOutput("MeasureCircleAnnulus2");
		SevIO annulus2Center = annulus2.Children["MeasureCircleAnnulus2CenterPoint"] ?? throw new InvalidOperationException(
			"圆圆测量缺少输出端口 MeasureCircleAnnulus2/MeasureCircleAnnulus2CenterPoint（检查 IMVSC2CMeasureModu.xml 声明）");
		PublishOutputValue(annulus2Center.Children["CircleAnnulus2CenterX"], new object[] { (float)circle2.CenterX });
		PublishOutputValue(annulus2Center.Children["CircleAnnulus2CenterY"], new object[] { (float)circle2.CenterY });
		PublishOutputValue(annulus2.Children["CircleAnnulus2Radius"], new object[] { (float)circle2.Radius });
		PublishOutputValue(annulus2.Children["CircleAnnulus2InnerRadius"], new object[] { 0f });
		PublishOutputValue(annulus2.Children["CircleAnnulus2StartAngle"], new object[] { 0f });
		PublishOutputValue(annulus2.Children["CircleAnnulus2AngleExtend"], new object[] { FullAngleExtend });

		SevIO intersection1 = RequireOutput("Intersection 1");
		PublishOutputValue(intersection1.Children["PointInter1x"], new object[] { outcome.InterPoint1.X });
		PublishOutputValue(intersection1.Children["PointInter1y"], new object[] { outcome.InterPoint1.Y });

		SevIO intersection2 = RequireOutput("Intersection 2");
		PublishOutputValue(intersection2.Children["PointInter2x"], new object[] { outcome.InterPoint2.X });
		PublishOutputValue(intersection2.Children["PointInter2y"], new object[] { outcome.InterPoint2.Y });

		PublishOutputValue(RequireOutput("Angle"), new object[] { outcome.Angle });
		PublishOutputValue(RequireOutput("Dist"), new object[] { outcome.Dist });
		PublishOutputValue(RequireOutput("C2CType"), new object[] { outcome.TypeName });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"圆圆测量缺少输出端口 {portName}（检查 IMVSC2CMeasureModu.xml 声明）");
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
			throw new InvalidOperationException($"圆圆测量缺少参数 {key}（检查 IMVSC2CMeasureModuAlgorithm.xml 声明）");
		}
		return bool.Parse(text);
	}

	private float ParseFloat(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"圆圆测量缺少参数 {key}（检查 IMVSC2CMeasureModuAlgorithm.xml 声明）");
		}
		if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			throw new InvalidOperationException($"圆圆测量参数 {key} 取值无法解析：{text}");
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
			throw new InvalidOperationException($"圆圆测量缺少参数 {key}（检查 IMVSC2CMeasureModuAlgorithm.xml 声明）");
		}
		string trimmed = text.Trim();
		int value;
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"圆圆测量参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
