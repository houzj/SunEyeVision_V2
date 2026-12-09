namespace SunEyeVision.Tool.FeatureMatch;

/// <summary>
/// 快速特征匹配模块（原厂 Location/IMVSFastFeatureMatchModu）。
///
/// 与原厂一致，Fast 是 HP 的「薄」版本：输入/输出声明除 <c>MatchScaleX</c> / <c>MatchScaleY</c>
/// 外完全相同（<c>IMVSFastFeatureMatchModu.xml</c> vs <c>IMVSHPFeatureMatchModu.xml</c>），
/// 运行页参数 41 项，比 HP 少 <c>RangeScaleType</c>、<c>ScaleXStart/End</c>、<c>ScaleYStart/End</c>
/// 与 <c>ScaleXLimit*</c> / <c>ScaleYLimit*</c>（<c>IMVSFastFeatureMatchModuAlgorithm.xml</c>）。
///
/// 参数默认值证据：<c>IMVSFastFeatureMatchModuAlgorithm.xml</c>
/// ScaleStart/End = 1（:20/:24），MinScore = 0.5（:52），MaxMatchNum = 1（:36），
/// MaxOverlap = 50（:48），SortType = 2（:104），TimeOut = 0（:80），
/// OutLineEnable = True（:156），UseMatchAllMode = False（:160），OKWhenNumIsZero = False（:164）。
/// AngleStart/End = -45/45（:76/:56）同 HP：内核 808 的 ∓180 与页签 CurValue 不参与运行默认，
/// 服务端建参数表取模块 Algorithm.xml 的 DefaultValue（ModuleFrame QueryAlgorithmDefaultConfig）。
/// </summary>
public class FastFeatureMatchModule : FeatureMatchModuleBase
{
	// 原厂模块契约：构造只接收 proInfo 单参（与 HP 同）。
	public FastFeatureMatchModule(object param)
		: base(param, "IMVSFastFeatureMatchModu")
	{
	}

	/// <summary>Fast 没有各向异性尺度参数（无 RangeScaleType / ScaleX / ScaleY）。</summary>
	protected override bool SupportsAnisoScale => false;

	/// <summary>Fast 输出声明没有 MatchScaleX / MatchScaleY。</summary>
	protected override bool HasScaleXYOutputs => false;

	/// <summary>原厂 ROI 管理器类型串 "Full Box Polygon"（反编译 Fast 参数构造 :899）。</summary>
	protected override string RoiTypeDefault => "Full Box Polygon";

	protected override FeatureMatchParameterDefaults Defaults => new FeatureMatchParameterDefaults
	{
		AngleStart = -45,
		AngleEnd = 45,
		MinScore = 0.5,
		MaxMatchNum = 1,
		MaxOverlap = 50,
		SortType = 2,
		TimeOut = 0,
		OutLineEnable = true,
		UseMatchAllMode = false,
		NumLimitEnable = false,
		NumLimitLow = 0,
		NumLimitHigh = 99999,
		OkWhenNumIsZero = false
	};
}
