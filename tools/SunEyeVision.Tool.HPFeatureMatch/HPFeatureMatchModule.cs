namespace SunEyeVision.Tool.FeatureMatch;

/// <summary>
/// 高精度特征匹配模块（原厂 Location/IMVSHPFeatureMatchModu）。
///
/// 与原厂的差异只在实现层：本仓训练窗产出 HALCON 序列化形状模型，执行期用
/// HALCON 形状模型族匹配；参数、端口、默认值与模型槽位协议沿用原厂声明包
/// <c>modules/Location/IMVSHPFeatureMatchModu/</c>（9 个文件与原厂逐字节一致）。
///
/// 参数默认值证据：
/// <list type="bullet">
/// <item><c>IMVSHPFeatureMatchModuAlgorithm.xml</c>：AngleStart/End = -45/45（:76/:56），
/// MinScore = 0.5（:52），MaxMatchNum = 1（:36），MaxOverlap = 50（:48），SortType = 2（:104），
/// TimeOut = 0（:80），OutLineEnable = True（:196），UseMatchAllMode = False（:200），
/// OKWhenNumIsZero = False（:208），NumLimitEnable/Low/High = False/0/99999（:92/:120/:64）。</item>
/// <item>参数页另带 CurValue：MinScore 0.8、AngleStart/End -180/180
/// （<c>IMVSHPFeatureMatchModuAlgorithmTab.xml</c>:74-80 / :126-144）。CurValue 只是设计期声明：
/// 服务端按 Algorithm.xml 的 DefaultValue 建参数表，参数页按 Name 读模块表值（IntegerBx.GetParamUnit），
/// 不回写 CurValue；运行默认仍取 AngleStart/End=-45/45，不取页签/内核 806 的 ∓180。</item>
/// </list>
/// </summary>
public class HPFeatureMatchModule : FeatureMatchModuleBase
{
	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public HPFeatureMatchModule(object param)
		: base(param, "IMVSHPFeatureMatchModu")
	{
	}

	/// <summary>HP 运行页有 RangeScaleType 与 ScaleX/ScaleY 尺度范围（AlgorithmTab.xml:151-296）。</summary>
	protected override bool SupportsAnisoScale => true;

	/// <summary>输出声明含 MatchScaleX / MatchScaleY（IMVSHPFeatureMatchModu.xml:113-114）。</summary>
	protected override bool HasScaleXYOutputs => true;

	/// <summary>
	/// 原厂 ROI 管理器类型串 "Full Box Polygon"
	/// （artifacts/decompile/Location-HPFeatureMatch/IMVSHPFeatureMatchModuCs.decompiled.cs:1101）。
	/// 参数页的可选类型是 "Box Polygon" + 允许全屏（AlgorithmTab.xml:22-30），两者不冲突。
	/// </summary>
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
