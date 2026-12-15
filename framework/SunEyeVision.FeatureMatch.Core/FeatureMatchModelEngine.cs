using System;

namespace SunEyeVision.ModuleControl;

/// <summary>建模方式：原厂两个入口分别对应 <c>CreateDipolePatE</c> 与 <c>CreateDipolePyramid</c>。</summary>
public enum FeatureMatchPatternMode
{
	/// <summary>常规特征模板（原厂 CreateDipolePatE）。</summary>
	PatE = 0,

	/// <summary>金字塔特征模板（原厂 CreateDipolePyramid，轮廓匹配使用）。</summary>
	Pyramid = 1,

	/// <summary>
	/// 快速特征模板（原厂 CreateFastPatE）。建模方式与常规特征模板相同（同一 HALCON 形状模型），
	/// 差别在原厂算法侧的搜索策略，不在模型本身；这里单列取值只为与训练入口一一对应。
	/// </summary>
	Fast = 2,

	/// <summary>
	/// 灰度匹配模板（原厂 <c>CreateGrayPatEVA</c>）。建模产物是 NCC 模型（HALCON ncc_model），
	/// 与 PatE/Fast/Pyramid 的形状模型字节不互通；模型容器见 HalconNccMatchModel。
	/// </summary>
	GrayVA = 3
}

/// <summary>
/// 建模参数快照：训练窗在调用引擎前从运行页（模块参数）取一次，只在本次建模内有效。
///
/// 轮廓匹配用标准 HALCON <c>create_shape_model</c>，不做缩放搜索；
/// 建模期可调的只有极向（metric）与高级项（角度步长／优化档／最小对比度）。
/// </summary>
public sealed class FeatureMatchTrainOptions
{
	/// <summary>极向（原厂 Polarity）→ HALCON metric：0 忽略全局 / 1 考虑 / 2 忽略局部 / 3 忽略颜色。</summary>
	public int Polarity { get; set; } = 1;

	/// <summary>
	/// 建模角度起点/终点（度），来自原厂运行页 AngleStart/AngleEnd（默认 -180~180）。
	/// 传给 HALCON CreateShapeModel 时换算：angleStart=Start×π/180，
	/// angleExtent=(End−Start)×π/180 —— 注意 HALCON 的 Extent 是「角度跨度」，不是终点角度。
	/// 建模给全范围后，运行页可在建模范围内任意收窄查找角度而无需重训。
	/// </summary>
	public double ModelAngleStartDeg { get; set; } = -180;
	public double ModelAngleEndDeg { get; set; } = 180;

	/// <summary>
	/// 角度步长（度）。null = HALCON <c>angleStep</c> 的 <c>"auto"</c>。
	/// 对应 <c>CreateShapeModel</c> 第 5 形参（<c>libs/halcon/net/halcondotnetxl.xml:38372-38384</c>）。
	/// </summary>
	public double? AngleStepDegrees { get; set; }

	/// <summary>
	/// 模板优化档（点数优化）：0 auto / 1 none / 2 point_reduction_low / 3 point_reduction_medium / 4 point_reduction_high。
	/// 对应 <c>CreateShapeModel</c> 的 <c>optimization</c>（<c>halcondotnetxl.xml:38379</c>）。
	/// <para>R2 语义边界：本参数是 HALCON 建模期点数优化档，不是原厂 <c>OptimizedFlag</c>
	/// （NONE=0 默认模板 / IMG=1 模板不带原图，管「导出是否带原图」；证据 闭口文档:274、
	/// <c>MVD_AlgoParamDefine.h:213-217</c>）。两者语义不同、不可对齐；原厂「带原图」语义由
	/// <c>IncludeImageFlag</c> 承载，故本参数保留 0–4（跨后端合理偏差，详见引擎 ToOptimization 注释）。</para>
	/// </summary>
	public int Optimization { get; set; }

	/// <summary>搜索图最小对比度。null = HALCON <c>minContrast</c> 的 <c>"auto"</c>。</summary>
	public int? MinContrast { get; set; }

	/// <summary>
	/// 匹配极性（原厂 <c>MatchingPolarity</c>：0 不考虑 / 1 考虑，默认 1）。
	/// 灰度匹配把它映射成 NCC 模型的 metric（<c>ignore_global_polarity</c> / <c>use_polarity</c>）；
	/// NCC 的 metric 是建模期属性，运行页改值需要重新训练。
	/// 证据：GrayMatchVAParam.MatchingPolarityEnum（反编译 Cs :414-424）。
	/// </summary>
	public int MatchingPolarity { get; set; } = 1;

	/// <summary>
	/// 灰度匹配金字塔层数是否自动（原厂 <c>PyramidNumLevelFlag</c>：1 自动 / 0 手动，默认 1）。
	/// 证据：GrayMatchVADialogData.pyramidNumLevelFlag 初值 1（反编译 Control :80），
	/// 以及 MVDAlgorithmSDK 训练示例 <c>GrayPatMatchTrainForm.cs:426-430</c>（Flag=0 时才写 PyramidNumLevel）。
	/// </summary>
	public bool NccAutoPyramidLevel { get; set; } = true;

	/// <summary>手动金字塔层数（原厂 <c>PyramidNumLevel</c>，默认 5，范围 1–8；仅手动模式生效）。</summary>
	public int NccPyramidLevel { get; set; } = 5;

	/// <summary>模型起始角度（度，原厂 <c>ModelAngleStart</c>，默认 -45）。</summary>
	public double NccAngleStartDegrees { get; set; } = -45;

	/// <summary>模型终止角度（度，原厂 <c>ModelAngleEnd</c>，默认 45）。</summary>
	public double NccAngleEndDegrees { get; set; } = 45;

	/// <summary>
	/// NCC 角度步长是否自动：true 时 create_ncc_model 的 angleStep 传 "auto"，
	/// false 时传 AngleStepDegrees 固定度数。默认 false 保持现网行为。
	/// </summary>
	public bool NccAutoAngleStep { get; set; }
}

/// <summary>
/// 特征匹配建模引擎接缝。
///
/// 原厂面板通过反射加载 <c>Module(sp)\x64\.CommonControl\PatCreateCSharp.dll</c>，
/// 取其静态 <c>PatCreateManagerCSharp.Instance</c> 后以 dynamic 调用建模方法；
/// 本产品算法统一走自有引擎，这里改为可替换接口：默认实现明确报「算法未接入」，
/// 不把原厂算法程序集作为发布依赖。
/// </summary>
public interface IFeatureMatchModelEngine
{
	/// <summary>按模型数据训练模板；返回原厂约定的整数结果（0 成功）。</summary>
	int CreatePattern(object modelData, FeatureMatchPatternMode mode, FeatureMatchTrainOptions options);

	/// <summary>按模型文件字节（XML 或算法自有格式）恢复模型数据；返回是否成功。</summary>
	bool CreatePatternByFeatureData(byte[] data, object modelData);
}

/// <summary>引擎门面：工具/宿主在启动时注入实现。</summary>
public static class FeatureMatchModelEngine
{
	private static IFeatureMatchModelEngine current;

	public static IFeatureMatchModelEngine Current
	{
		get
		{
			return current ?? UnavailableFeatureMatchModelEngine.Instance;
		}
	}

	/// <summary>注入实现；传 null 恢复为「未接入」状态。</summary>
	public static void SetEngine(IFeatureMatchModelEngine engine)
	{
		current = engine;
	}
}

/// <summary>默认实现：算法未接入时明确报错，不静默成功。</summary>
public sealed class UnavailableFeatureMatchModelEngine : IFeatureMatchModelEngine
{
	public static readonly UnavailableFeatureMatchModelEngine Instance = new UnavailableFeatureMatchModelEngine();

	private const string Message = "特征匹配算法尚未接入，训练与建模暂不可用";

	public int CreatePattern(object modelData, FeatureMatchPatternMode mode, FeatureMatchTrainOptions options)
	{
		throw new NotSupportedException(Message);
	}

	public bool CreatePatternByFeatureData(byte[] data, object modelData)
	{
		throw new NotSupportedException(Message);
	}
}
