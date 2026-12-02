namespace SunEyeVision.Contracts;

/// <summary>
/// 工程算法入口。框架只认 <see cref="ToolId"/>，不认具体类型；
/// 算法实现只依赖本程序集，不引用宿主、控件库或任何模块。
/// </summary>
public interface IToolAlgorithm : IDisposable
{
    /// <summary>与工具声明一致的唯一身份；框架按它登记与解析。</summary>
    string ToolId { get; }

    /// <summary>执行一次。异常向上抛出，由框架转成该次运行的失败结果。</summary>
    void Execute(IAlgorithmContext context);
}
