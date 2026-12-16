namespace SunEyeVision.ModuleProxy;

/// <summary>
/// 原厂 VM_PROXY_* 返回码。
/// 证据：03124_180085370_FUN_180085370.c（RecvServerCommand 空参/容量分支）、
///       03125_180085550_FUN_180085550.c / 03126_180085650_FUN_180085650.c（回调未设置分支）、
///       03116_180082f90_FUN_180082f90.c（Init 空路径分支）。
/// </summary>
public static class VmProxyError
{
    /// <summary>成功（原厂函数通常返回 0）。</summary>
    public const int Ok = 0;

    /// <summary>参数为空 / 未初始化（0xe0000001）。</summary>
    public const int InvalidParam = unchecked((int)0xe0000001);

    /// <summary>输出缓冲容量不足（0xe0000012）；回填所需长度为 strlen + 3。</summary>
    public const int BufferTooSmall = unchecked((int)0xe0000012);

    /// <summary>回调未设置（0xe000001b）。</summary>
    public const int CallBackNotSet = unchecked((int)0xe000001b);

    /// <summary>通用失败（0xe00000ff）：原厂 FUN_180082f90 的 local_218 初值、FUN_180085370 的 local_54 初值。</summary>
    public const int Fail = unchecked((int)0xe00000ff);
}
