using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.Fixture;

/// <summary>
/// 位置修正模块（原厂 Location/IMVSFixtureModu）。
///
/// 端口与参数声明沿用原厂包（IMVSFixtureModu.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）：
/// 输入 <c>Origin</c>（POINT：InPointX、InPointY）、<c>InAngle</c>、<c>MatchScaleX</c>、<c>MatchScaleY</c>；
/// 输出 <c>ModuRunTime</c>、<c>ModuStatus</c>、<c>Position Correction Info</c>
/// （Fixtured Point：FixtureInitPointX/Y、FixtureInitAngle、FixtureInitScaleX/Y；
/// Unfixtured Point：FixtureRunPointX/Y、FixtureRunAngle、FixtureRunScaleX/Y）。
///
/// 执行链（原厂 Process 0x180009a80）：依次读 5 个输入 → 判定就绪 → 写运行组（基准未锁定再写基准组）
/// → 发布 ModuStatus 与两组结果。可选端口 MatchScaleX/Y 未连接时取默认 1.0 且视为就绪，
/// 其余任何未就绪都只发布 ModuStatus=0、不发布结果（与原件一致）。
///
/// 基准状态不落盘：原件 SaveModuleData(0x18000ab60) 只存参数表 + 动态 IO，
/// Algorithm.xml 里的 FixInit* / FixRun* / BasisInitDataFlag / InitFlag 在 SetParam(0x18000a6e0)
/// 中只做 sscanf 解析、不参与逻辑。因此基准组/运行组只存在于模块内存，重开方案为空。
/// </summary>
public class FixtureModule : SevModule
{
	/// <summary>命令参数名（AlgorithmTab 的 <c>Command_FixtureModule Name="FixtureInit"</c>）。</summary>
	private const string FixtureInitKey = "FixtureInit";

	/// <summary>基准组/运行组与两个标志的内存状态（原厂 CMyAlgorithmManager 字段）。</summary>
	private readonly FixtureState _state = new FixtureState();

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public FixtureModule(object param)
		: base(param, "IMVSFixtureModu")
	{
	}

	public override void ExecuteModule()
	{
		// 原厂 Process 读取顺序：InPointX、InPointY、InAngle、MatchScaleX、MatchScaleY。
		FixtureInput input = new FixtureInput();
		ReadOriginPoint(input);
		input.Angle = ReadInput(Inputs["InAngle"], "InAngle", out input.AngleState);
		input.ScaleX = ReadInput(Inputs["MatchScaleX"], "MatchScaleX", out input.ScaleXState);
		input.ScaleY = ReadInput(Inputs["MatchScaleY"], "MatchScaleY", out input.ScaleYState);

		long started = Stopwatch.GetTimestamp();
		// 就绪判定、可选缩放默认 1.0、缩放范围判定都在算法层按原件顺序完成。
		FixtureOutcome outcome = FixtureAlgorithm.Run(_state, input);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>
	/// 参数写入钩子：只消费 <c>FixtureInit</c> 命令（原厂 SetParam 0x18000a6e0 的 "FixtureInit" 分支）。
	/// 其余参数（AlogrithmVersion、FixInit* / FixRun*、BasisInitDataFlag、InitFlag、LogLevel、DynamicIn/OutData）
	/// 在原件只做解析不参与逻辑，此处按参数表正常存取、不解释。
	/// </summary>
	protected override void OnParamChanged(string key, string value)
	{
		if (!string.Equals(key, FixtureInitKey, StringComparison.Ordinal))
		{
			return;
		}
		int code = FixtureAlgorithm.InitBasis(_state);
		if (code != 0)
		{
			// 原件把 0xA0000002 返给调用方；本方经 SevCoreException 沿参数写入通道回传
			// （NameValueItem.SetParamUnitByZmq 按 errorCode 提示，口径同全局变量模块的命令处理）。
			throw new SevCoreException(code);
		}
	}

	/// <summary>读 Origin 组合的两个叶子：原厂先 InPointX 再 InPointY。</summary>
	private void ReadOriginPoint(FixtureInput input)
	{
		SevIO origin = Inputs["Origin"] ?? throw new InvalidOperationException(
			"位置修正缺少输入端口 Origin（检查 IMVSFixtureModu.xml 声明）");
		input.PointX = ReadInput(RequireChild(origin, "InPointX"), "Origin.InPointX", out input.PointXState);
		input.PointY = ReadInput(RequireChild(origin, "InPointY"), "Origin.InPointY", out input.PointYState);
	}

	/// <summary>
	/// 读一个 float 输入并给出原件状态码语义：未连接/无元素 → Absent，已连接但本次无值 → NoValue，取到值 → Ok。
	/// 对应原件 <c>VM_M_GetFloat</c> 的 0xE000031B / 0xE000031C / 0。
	/// </summary>
	private float ReadInput(SevIO port, string displayName, out FixtureInputState state)
	{
		if (port == null)
		{
			throw new InvalidOperationException(
				$"位置修正缺少输入端口 {displayName}（检查 IMVSFixtureModu.xml 声明）");
		}
		if (port.RelateIO == null)
		{
			state = FixtureInputState.Absent;
			return 0f;
		}
		object raw = port.GetValue(ExecuteCount, 0);
		if (raw == null && ExecuteCount != uint.MaxValue)
		{
		// 轮次错位兜底：创建基准（参数页自执行）时 ExecuteCount 常为 0，落后于
		// 上游检测模块的执行号（实测请求轮=0、端口轮=47、上游轮=46），严格计数校验
		// 会拒绝并置 null → 输入被判 NoValue → IsReady=false → 基准点创建失败。
		// 与框架基类 ReadInputImageValue / BlobFind 同口径，取端口最新值。
		raw = port.GetValue(uint.MaxValue, 0);
		}
		if (raw == null)
		{
		state = FixtureInputState.NoValue;
		return 0f;
		}
		state = FixtureInputState.Ok;
		return Convert.ToSingle(raw, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 发布结果：原厂先写运行时间与 ModuStatus；仅 ModuStatus=1 时写两组结果，
	/// 状态 0 只发布 ModuStatus（原件非成功分支不写 Fixture* 端口）。
	/// </summary>
	private void PublishResult(FixtureOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// 原厂状态 1=通过（下文 if (Status != 1) 分支即 NG）；ModuStatus 端口由引擎统一发布。
		ReportedResultOk = outcome.Status == 1;
		if (outcome.Status != 1)
		{
			return;
		}

		SevIO info = RequireOutput("Position Correction Info");
		SevIO fixtured = RequireChild(info, "Fixtured Point");
		PublishOutputValue(RequireChild(fixtured, "FixtureInitPointX"), new object[] { outcome.Init.PointX });
		PublishOutputValue(RequireChild(fixtured, "FixtureInitPointY"), new object[] { outcome.Init.PointY });
		PublishOutputValue(RequireChild(info, "FixtureInitAngle"), new object[] { outcome.Init.Angle });
		PublishOutputValue(RequireChild(info, "FixtureInitScaleX"), new object[] { outcome.Init.ScaleX });
		PublishOutputValue(RequireChild(info, "FixtureInitScaleY"), new object[] { outcome.Init.ScaleY });

		SevIO unfixtured = RequireChild(info, "Unfixtured Point");
		PublishOutputValue(RequireChild(unfixtured, "FixtureRunPointX"), new object[] { outcome.Run.PointX });
		PublishOutputValue(RequireChild(unfixtured, "FixtureRunPointY"), new object[] { outcome.Run.PointY });
		PublishOutputValue(RequireChild(info, "FixtureRunAngle"), new object[] { outcome.Run.Angle });
		PublishOutputValue(RequireChild(info, "FixtureRunScaleX"), new object[] { outcome.Run.ScaleX });
		PublishOutputValue(RequireChild(info, "FixtureRunScaleY"), new object[] { outcome.Run.ScaleY });
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"位置修正缺少输出端口 {portName}（检查 IMVSFixtureModu.xml 声明）");
	}

	private SevIO RequireChild(SevIO parent, string childName)
	{
		return parent.Children[childName] ?? throw new InvalidOperationException(
			$"位置修正缺少端口 {parent.Name}/{childName}（检查 IMVSFixtureModu.xml 声明）");
	}
}
