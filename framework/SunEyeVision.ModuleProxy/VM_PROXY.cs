namespace SunEyeVision.ModuleProxy;

/// <summary>
/// ModuleProxy.dll 五个 VM_PROXY_* 导出的托管 seam（保持原厂「薄封装 → 单例」形态）。
///
/// 原厂导出体证据（.testdata/rea/moduleproxy-pseudocode/）：
///   01685_18003c0e0_VM_PROXY_Init.c              → FUN_180082f30() → FUN_180082f90(单例, p1, p2)
///   01686_18003c160_VM_PROXY_DeInit.c            → FUN_180082f30() → FUN_180084a30(单例)
///   01687_18003c1b0_VM_PROXY_RecvServerCommand.c → FUN_180082f30() → FUN_180085370(单例, p1..p5)
///   01688_18003c200_VM_PROXY_SetServerCallBack.c → FUN_180082f30() → FUN_180084d00(单例, p1, p2)
///   01689_18003c270_VM_PROXY_SetSDKCallBack.c    → FUN_180082f30() → FUN_180084da0(单例, p1, p2)
///
/// 每个导出都先取单例再转调，本类逐条照搬；param_1 为远端命令句柄/路径，
/// 保持原厂 5 个入口的参数个数与顺序，不合并、不改名。
/// R3 证据：PlatformManager 0x1805DE710 通过 IAT 解析 "VM_PROXY_RecvServerCommand"
/// 做动态代理请求-响应（ordinal 3 / RVA 0x20BD0），本仓以本类方法为唯一托管 seam。
/// </summary>
public static class VM_PROXY
{
    /// <summary>VM_PROXY_Init @ 0x18003c0e0。</summary>
    public static int VM_PROXY_Init(nint param1, int param2)
        => CModuProxySingleManager.Instance.MP_Init(param1, param2);

    /// <summary>VM_PROXY_DeInit @ 0x18003c160。</summary>
    public static void VM_PROXY_DeInit()
        => CModuProxySingleManager.Instance.MP_DeInit();

    /// <summary>
    /// VM_PROXY_RecvServerCommand @ 0x18003c1b0。
    /// 动态代理请求-响应入口：按命令号取串并分发到对应回调。
    /// </summary>
    public static void VM_PROXY_RecvServerCommand(nint commandHandle, int commandNo, nint outBuffer,
        ref nuint bufferLength, nint resolveContext)
        => CModuProxySingleManager.Instance.MP_SINGLE_RecvServerCommand(
            commandHandle, commandNo, outBuffer, ref bufferLength, resolveContext);

    /// <summary>VM_PROXY_SetServerCallBack @ 0x18003c200。</summary>
    public static int VM_PROXY_SetServerCallBack(VmCallBackFunc func, nint context)
        => CModuProxySingleManager.Instance.SetServerCallBack(func, context);

    /// <summary>VM_PROXY_SetSDKCallBack @ 0x18003c270。</summary>
    public static int VM_PROXY_SetSDKCallBack(VmCallBackFunc func, nint context)
        => CModuProxySingleManager.Instance.SetSDKCallBack(func, context);
}
