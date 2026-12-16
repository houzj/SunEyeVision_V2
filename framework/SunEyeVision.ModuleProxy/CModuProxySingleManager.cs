using System.Runtime.InteropServices;

namespace SunEyeVision.ModuleProxy;

/// <summary>
/// 原厂 CModuProxySingleManager 单例（ModuleProxy.dll）。
/// 对应原厂实例 DAT_1802387c0（sizeof 0x1e8）、一次性构造标志 DAT_1802389a8、
/// 取单例 FUN_180082f30(0x180082f30)、构造 FUN_180082d50(0x180082d50)、
/// atexit 清理注册 FUN_18017bf70(0x18017bf70)。
///
/// 铁律：保留「单例 + 双回调槽 + RecvServerCommand 命令分发」原厂形态，不压平。
/// 无函数体证据的部分一律标「按调用闭包逐步补」，不猜测。
/// </summary>
public sealed class CModuProxySingleManager
{
    // ── 单例（对应 FUN_180082f30 / DAT_1802387c0 / DAT_1802389a8）──────────────
    private static readonly Lazy<CModuProxySingleManager> s_instance =
        new(() => new CModuProxySingleManager());

    /// <summary>取单例：对应原厂 FUN_180082f30（一次构造 + atexit 注册）。</summary>
    public static CModuProxySingleManager Instance => s_instance.Value;

    // ── 双回调槽（对应原厂单例 +0x198/+0x1a0 Server、+0x1a8/+0x1b0 SDK）────────
    // 注：原厂 +0x1d8 = m_rwlockSDKCallBack，+0x1e0 = m_rwlockServerCallBack
    //     （证据 03116_180082f90.c:160-177 的 pthread_rwlock_init）。
    private readonly ReaderWriterLockSlim _rwlockSdkCallBack = new();   // 原厂 +0x1d8
    private readonly ReaderWriterLockSlim _rwlockServerCallBack = new(); // 原厂 +0x1e0
    private readonly VmCallBackSlot _serverCallBackSlot = new();        // 原厂 +0x198(函数) / +0x1a0(上下文)
    private readonly VmCallBackSlot _sdkCallBackSlot = new();           // 原厂 +0x1a8(函数) / +0x1b0(上下文)

    // ── 生命周期资源（对应原厂 +0x1b8 线程句柄、+0x1c8 停止事件）───────────────
    private Thread? _resourceThread;      // 原厂 StartResourceThread(0x180083700) 创建的线程
    private ManualResetEventSlim? _resourceStopEvent; // 原厂 SetEvent(*(param_1 + 0x1c8))
    private volatile bool _initialized;

    // 原厂 FUN_180082f90.c:92-94：根据 "\log_mode_sync" 设置一个 bool 字段（+0x190 附近）。
    // 字段语义仅有赋值点，无读取点函数体 → 按调用闭包逐步补（保留字段以对齐原厂槽位）。
#pragma warning disable CS0414 // 该字段仅赋值点有证据，读取点按调用闭包逐步补。
    private bool _logModeSync;
#pragma warning restore CS0414

    // ── 命令号 → 回调分发表（对应 R3 动态代理 0x1805DE710 → VM_PROXY_RecvServerCommand）──
    // 原厂以 IAT 按命令号/模块句柄动态解析并在单例内路由到 Server/SDK 回调；
    // 本仓用委托 + 路由表对应，保持「命令号 → 回调」分发形态，不改成直接方法调用。
    // 具体命令号登记属于「按调用闭包逐步补」（原厂命令号权威表不在 ModuleProxy 函数体内）。
    private readonly object _routeLock = new();
    private readonly Dictionary<int, VmCallBackSlot> _commandRoutes = new();

    // ── 命令串解析 seam（对应原厂 FUN_180085ea0，反编译失败 decompile failed）────
    // 原厂 FUN_180085370.c:40：local_54 = FUN_180085ea0(uVar2, param_2, local_30, param_6)
    // 命令号 → 字符串的构建体未拿到；本仓以可注入委托作唯一 seam，默认返回失败，不静默降级。
    private CommandStringResolver? _commandStringResolver;

    private CModuProxySingleManager()
    {
        // 对应原厂 FUN_180082d50（构造：vftable 写入 + 字段置初值）。
        // 除双回调槽/锁外的 0x1e8 字段（+0xf8 配置串、+0x118 VmPath 等）按调用闭包逐步补。
    }

    // ── Init / DeInit（原厂 VM_PROXY_Init → FUN_180082f90；VM_PROXY_DeInit → FUN_180084a30）──

    /// <summary>
    /// MP_Init：对应原厂 FUN_180082f90(0x180082f90)。
    /// 证据 local_72 空参 → 0xe0000001；local_160/169 初始化两把回调读写锁；
    /// local_178 起 StartResourceThread(0x180083700)。
    /// </summary>
    public int MP_Init(nint pszConfigPath, int configFlag)
    {
        if (pszConfigPath == 0)
        {
            return VmProxyError.InvalidParam; // 原厂 local_72-74：param_2 == 0 → 0xe0000001
        }

        // 原厂 local_86-94：拼 "vmPath" + "\log_mode_sync" 并写一个 bool。
        // 配置串解析（FUN_180084e40 / MP_SINGLE_ParseInitParam）只取到调用点，按调用闭包逐步补。
        _logModeSync = false;

        // 原厂 local_160-177：pthread_rwlock_init(+0x1d8)、(+0x1e0)。
        // C# 用 ReaderWriterLockSlim，作用与双锁一一对应。

        // 原厂 local_331-352：解析结果/SetDllDirectoryW/FUN_180063000 等 → 按调用闭包逐步补。

        // 原厂 local_178：FUN_180083700 = StartResourceThread，DeInit 以 SetEvent(0x1c8)+等待收尾。
        StartResourceThread();

        _initialized = true;
        return VmProxyError.Ok;
    }

    /// <summary>
    /// MP_DeInit：对应原厂 FUN_180084a30(0x180084a30)。
    /// 证据 local_42-60：SetEvent(+0x1c8) → 等待线程 → CloseHandle；
    /// local_76-83：销毁两把 rwlock；local_84：FUN_180082d30 兜底清理。
    /// </summary>
    public void MP_DeInit()
    {
        if (!_initialized)
        {
            return;
        }

        // 原厂 local_26-40：VM_M_UnInitialize / DestroyGlobalInitToolInstance / Release resource thread
        // 对应函数体未逐段消费 → 按调用闭包逐步补。

        // 原厂 local_42-55：SetEvent(*(param_1 + 0x1c8)) 并等待线程退出。
        _resourceStopEvent?.Set();
        if (_resourceThread is not null && _resourceThread.IsAlive)
        {
            _resourceThread.Join();
        }
        _resourceThread = null;
        _resourceStopEvent?.Dispose();
        _resourceStopEvent = null;

        // 原厂 local_57-60：CloseHandle(+0x1c8) 并置 0。
        // 原厂 local_76-83：FUN_180165d60 销毁 +0x1e0 / +0x1d8 两把 rwlock。
        ClearCallBackSlots();
        lock (_routeLock)
        {
            _commandRoutes.Clear();
        }

        // 原厂 local_84：FUN_180082d30 兜底清理 → 按调用闭包逐步补。
        _initialized = false;
    }

    /// <summary>资源线程启动：对应原厂 FUN_180083700（MP_Init 中的 StartResourceThread）。</summary>
    private void StartResourceThread()
    {
        // 线程主体（收包/心跳/回调触发）无函数体证据 → 按调用闭包逐步补。
        // 此处只保留原厂生命周期形态：建停止事件 + 起线程，DeInit 时 SetEvent + Join。
        _resourceStopEvent = new ManualResetEventSlim(false);
        _resourceThread = new Thread(ResourceThreadLoop)
        {
            IsBackground = true,
            Name = "CModuProxySingleManager.ResourceThread",
        };
        _resourceThread.Start();
    }

    private void ResourceThreadLoop()
    {
        // 原厂资源线程循环体按调用闭包逐步补，当前仅响应停止事件。
        _resourceStopEvent?.Wait();
    }

    private void ClearCallBackSlots()
    {
        _rwlockServerCallBack.EnterWriteLock();
        try
        {
            _serverCallBackSlot.Func = null;
            _serverCallBackSlot.Context = 0;
        }
        finally
        {
            _rwlockServerCallBack.ExitWriteLock();
        }

        _rwlockSdkCallBack.EnterWriteLock();
        try
        {
            _sdkCallBackSlot.Func = null;
            _sdkCallBackSlot.Context = 0;
        }
        finally
        {
            _rwlockSdkCallBack.ExitWriteLock();
        }
    }

    // ── 双回调注册（原厂 VM_PROXY_SetServerCallBack → FUN_180084d00；SetSDKCallBack → FUN_180084da0）──

    /// <summary>
    /// 注册 Server 回调：对应原厂 FUN_180084d00(0x180084d00)。
    /// 证据 local_14：对 +0x1e0（m_rwlockServerCallBack）加写锁；
    /// local_15/16：param_2 → +0x198，param_3 → +0x1a0；local_18 解锁。
    /// </summary>
    public int SetServerCallBack(VmCallBackFunc func, nint context)
    {
        _rwlockServerCallBack.EnterWriteLock();
        try
        {
            _serverCallBackSlot.Func = func;
            _serverCallBackSlot.Context = context; // 原厂 *(param_1 + 0x1a0) = param_3
        }
        finally
        {
            _rwlockServerCallBack.ExitWriteLock();
        }
        return VmProxyError.Ok; // 原厂 local_17 = 0
    }

    /// <summary>
    /// 注册 SDK 回调：对应原厂 FUN_180084da0(0x180084da0)。
    /// 证据 local_14：对 +0x1d8（m_rwlockSDKCallBack）加写锁；
    /// local_15/16：param_2 → +0x1a8，param_3 → +0x1b0；local_18 解锁。
    /// </summary>
    public int SetSDKCallBack(VmCallBackFunc func, nint context)
    {
        _rwlockSdkCallBack.EnterWriteLock();
        try
        {
            _sdkCallBackSlot.Func = func;
            _sdkCallBackSlot.Context = context; // 原厂 *(param_1 + 0x1b0) = param_3
        }
        finally
        {
            _rwlockSdkCallBack.ExitWriteLock();
        }
        return VmProxyError.Ok; // 原厂 local_17 = 0
    }

    // ── 双回调触发点（原厂 0x180085550 / 0x180085650）────────────────────────

    /// <summary>
    /// 结果回传服务端：对应原厂 FUN_180085550(0x180085550) MP_SINGLE_ReportResult2Server。
    /// 证据 local_20：读锁 +0x1e0；local_21 空槽 → 0xe000001b；
    /// local_33-34：(*+0x198)(data, (longlong)size, *(context=+0x1a0))。
    /// </summary>
    public int MP_SINGLE_ReportResult2Server(nint data, long size)
    {
        _rwlockServerCallBack.EnterReadLock();
        try
        {
            var slot = _serverCallBackSlot;
            if (!slot.IsSet)
            {
                return VmProxyError.CallBackNotSet; // 原厂 local_29 = 0xe000001b
            }
            return slot.Func!(data, size, slot.Context); // 原厂 local_28
        }
        finally
        {
            _rwlockServerCallBack.ExitReadLock();
        }
    }

    /// <summary>
    /// 结果回传 SDK：对应原厂 FUN_180085650(0x180085650) MP_SINGLE_ReportResult2SDK。
    /// 证据 local_20：读锁 +0x1d8；local_21 空槽 → 0xe000001b；
    /// local_33-34：(*+0x1a8)(data, (longlong)size, *(context=+0x1b0))。
    /// </summary>
    public int MP_SINGLE_ReportResult2SDK(nint data, long size)
    {
        _rwlockSdkCallBack.EnterReadLock();
        try
        {
            var slot = _sdkCallBackSlot;
            if (!slot.IsSet)
            {
                return VmProxyError.CallBackNotSet; // 原厂 local_29 = 0xe000001b
            }
            return slot.Func!(data, size, slot.Context); // 原厂 local_28
        }
        finally
        {
            _rwlockSdkCallBack.ExitReadLock();
        }
    }

    // ── 命令号分发（原厂 VM_PROXY_RecvServerCommand → FUN_180085370）──────────────

    /// <summary>
    /// 命令号 → 目标回调槽的路由登记。对应 R3（0x1805DE710）按命令号/模块句柄
    /// 动态解析 VM_PROXY_RecvServerCommand 后命中的 Server/SDK 回调目标。
    /// 具体命令号清单按调用闭包逐步补（不在 ModuleProxy 5 个导出函数体内）。
    /// </summary>
    public void RegisterCommandRoute(int commandNo, VmCallBackSlot slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        lock (_routeLock)
        {
            _commandRoutes[commandNo] = slot;
        }
    }

    /// <summary>注入命令串解析器 seam（原厂 FUN_180085ea0，decompile failed）。</summary>
    public void SetCommandStringResolver(CommandStringResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        _commandStringResolver = resolver;
    }

    /// <summary>
    /// MP_SINGLE_RecvServerCommand：对应原厂 FUN_180085370(0x180085370)。
    /// 证据 local_26：param_2/param_3 空 → 0xe0000001；
    /// local_40：FUN_180085ea0 按命令号取串；local_42-59：容量校验 + memcpy_s + '\0'；
    /// local_48：容量不足 → 0xe0000012 且回填 strlen+3。
    ///
    /// 分发形态：取到命令串后，按命令号经 _commandRoutes（委托表）命中对应回调槽并调用，
    /// 保持「命令号 → 回调」的动态代理语义；不改成某个具体方法的直接调用。
    /// </summary>
    public int MP_SINGLE_RecvServerCommand(nint commandHandle, int commandNo, nint outBuffer,
        ref nuint bufferLength, nint resolveContext)
    {
        if (commandHandle == 0 || commandNo == 0)
        {
            return VmProxyError.InvalidParam; // 原厂 local_34
        }

        // 原厂 local_38-40：basic_string local_30 = FUN_180085ea0(uVar2, param_2, local_30, param_6)
        // FUN_180085ea0 反编译失败 → 本仓唯一 seam；未注入则失败，不静默降级。
        var resolver = _commandStringResolver;
        if (resolver is null)
        {
            return VmProxyError.Fail;
        }

        int resolveRet = resolver(commandHandle, resolveContext, out byte[] commandString);
        int length = commandString.Length; // 原厂 local_58 = FUN_18000eaf0(local_30)

        if (length > 0)
        {
            if (outBuffer == 0)
            {
                return VmProxyError.InvalidParam; // 原厂 local_44
            }
            if (bufferLength < (nuint)(length + 1))
            {
                bufferLength = (nuint)(length + 3); // 原厂 local_49：*param_5 = strlen + 3
                return VmProxyError.BufferTooSmall; // 原厂 local_50 = 0xe0000012
            }

            // 原厂 local_54-57：memcpy_s(param_4, *param_5, src, strlen)；末尾补 '\0'
            Marshal.Copy(commandString, 0, outBuffer, length);
            Marshal.WriteByte(outBuffer, length, 0);
        }

        bufferLength = (nuint)length; // 原厂 local_59：*param_5 = strlen

        // ── 命令号 → 回调分发（保持原厂动态代理的请求-响应形态）────────────────
        // 未登记路由的命令：原厂 FUN_180085370 仅取串回填，不触发回调 → 直接返回解析码。
        VmCallBackSlot? target;
        lock (_routeLock)
        {
            _commandRoutes.TryGetValue(commandNo, out target);
        }

        if (target is null || !target.IsSet)
        {
            return resolveRet; // 原厂 local_60/62：return local_54（解析返回码）
        }

        // 按命令号命中的回调槽分发（原厂在资源线程中按回调指针 + 上下文调用，
        // 本仓用同一委托表分发，调用点为 MP_SINGLE_ReportResult2*）。
        return ReferenceEquals(target, _serverCallBackSlot)
            ? MP_SINGLE_ReportResult2Server(outBuffer, length)
            : MP_SINGLE_ReportResult2SDK(outBuffer, length);
    }
}

/// <summary>
/// 命令串解析委托 seam：对应原厂 FUN_180085ea0（0x180085ea0，decompile failed）。
/// 入参：命令句柄（原厂 param_2）、解析上下文（原厂 param_6）、输出命令串字节（原厂 local_30 basic_string）。
/// 返回：原厂 local_54 解析返回码。
/// </summary>
public delegate int CommandStringResolver(nint commandHandle, nint resolveContext, out byte[] commandString);
