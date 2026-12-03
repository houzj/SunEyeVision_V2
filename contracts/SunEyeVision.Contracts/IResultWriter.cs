namespace SunEyeVision.Contracts;

/// <summary>
/// 按名字写结果。名字必须来自工具声明的结果端口；
/// 未声明的名字由宿主直接拒绝，不做"先收着以后再说"的兜底。
/// </summary>
public interface IResultWriter
{
    void Write(string name, object? value);
}
