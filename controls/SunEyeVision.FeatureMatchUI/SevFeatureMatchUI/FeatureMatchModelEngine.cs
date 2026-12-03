using System;

namespace SunEyeVision.ModuleControl;

/// <summary>建模方式：原厂两个入口分别对应 <c>CreateDipolePatE</c> 与 <c>CreateDipolePyramid</c>。</summary>
public enum FeatureMatchPatternMode
{
	/// <summary>常规特征模板（原厂 CreateDipolePatE）。</summary>
	PatE = 0,

	/// <summary>金字塔特征模板（原厂 CreateDipolePyramid，轮廓匹配使用）。</summary>
	Pyramid = 1
}

/// <summary>
/// 建模参数快照：训练窗在调用引擎前从运行页（模块参数）取一次，只在本次建模内有效。
///
/// 为什么要快照而不是让算法直接读模块参数：缩放范围在 HALCON 里是<b>建模时</b>给定的搜索范围
/// （CreateScaledShapeModel / CreateAnisoShapeModel 的 scaleMin/scaleMax），运行期不能再改；
/// 训练窗训练的那一刻，运行页上的值就是模型属性，必须随模型一起定下来。
/// 训练后若运行页又改了范围，执行期按本快照校验并明确报错，不自动重训。
/// </summary>
public sealed class FeatureMatchTrainOptions
{
	/// <summary>缩放范围模式：0 = 统一缩放，1 = XY 分离缩放（对应原厂 RangeScaleType）。</summary>
	public int RangeScaleType { get; set; }

	/// <summary>统一缩放下限。</summary>
	public double ScaleStart { get; set; } = 1.0;

	/// <summary>统一缩放上限。</summary>
	public double ScaleEnd { get; set; } = 1.0;

	/// <summary>行方向（X）缩放下限。</summary>
	public double ScaleXStart { get; set; } = 1.0;

	/// <summary>行方向（X）缩放上限。</summary>
	public double ScaleXEnd { get; set; } = 1.0;

	/// <summary>列方向（Y）缩放下限。</summary>
	public double ScaleYStart { get; set; } = 1.0;

	/// <summary>列方向（Y）缩放上限。</summary>
	public double ScaleYEnd { get; set; } = 1.0;

	/// <summary>极向（原厂 Polarity）→ HALCON metric：0 忽略全局 / 1 考虑 / 2 忽略局部 / 3 忽略颜色。</summary>
	public int Polarity { get; set; } = 1;

	/// <summary>
	/// 角度步长（度）。null = HALCON <c>angleStep</c> 的 <c>"auto"</c>。
	/// 对应 <c>CreateAnisoShapeModel</c> 第 5 形参（<c>libs/halcon/net/halcondotnetxl.xml:38337-38355</c>）。
	/// </summary>
	public double? AngleStepDegrees { get; set; }

	/// <summary>行方向（X）缩放步长，比例（0.01 = 1%）。null = HALCON <c>scaleRStep</c> 的 <c>"auto"</c>。</summary>
	public double? ScaleXStep { get; set; }

	/// <summary>列方向（Y）缩放步长，比例（0.01 = 1%）。null = HALCON <c>scaleCStep</c> 的 <c>"auto"</c>。</summary>
	public double? ScaleYStep { get; set; }

	/// <summary>
	/// 模板优化档：0 auto / 1 none / 2 point_reduction_low / 3 point_reduction_medium / 4 point_reduction_high。
	/// 对应 <c>CreateAnisoShapeModel</c> 的 <c>optimization</c>。
	/// </summary>
	public int Optimization { get; set; }

	/// <summary>搜索图最小对比度。null = HALCON <c>minContrast</c> 的 <c>"auto"</c>。</summary>
	public int? MinContrast { get; set; }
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
