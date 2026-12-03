namespace SunEyeVision.Contracts;

/// <summary>
/// 按名字读参数。名字来自工具声明，不是算法里自由拼的字符串；
/// 缺参数时不返回默认值，由调用方决定是报错还是允许缺省。
/// </summary>
public interface IParameterReader
{
    /// <summary>取到返回 true；没声明或类型不符返回 false。</summary>
    bool TryGet<T>(string name, out T value);

    /// <summary>取不到直接抛异常，不做静默兜底。</summary>
    T Require<T>(string name);
}
