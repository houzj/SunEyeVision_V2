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
	int CreatePattern(object modelData, FeatureMatchPatternMode mode);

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

	public int CreatePattern(object modelData, FeatureMatchPatternMode mode)
	{
		throw new NotSupportedException(Message);
	}

	public bool CreatePatternByFeatureData(byte[] data, object modelData)
	{
		throw new NotSupportedException(Message);
	}
}
