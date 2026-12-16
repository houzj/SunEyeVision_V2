using System.Runtime.InteropServices;

namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 CHKR_HkrmqLoadLibrary —— 动态加载 SMQComm.dll 并抓取 16 个 HKR_MQ_* 导出。
/// 函数体证据：scommunication/functions/0x180009520.c（FUN_180009520，LoadLibrary）。
/// 原厂行为：
///   LoadLibraryExW("SMQComm.dll", NULL, 8)  // 8 = LOAD_WITH_ALTERED_SEARCH_PATH
///   → 逐个 GetProcAddress 抓 16 个 HKR_MQ_* 存入全局 DAT_18001d7xx；
///   任一失败以 GetLastError() | 0x{64,6d,77,81,8b,95,9f,a9,b3,bd,c7,d1,db,e5,ef,f9}0000 抛异常。
///
/// 本迁移保持「运行时加载」语义：用 NativeLibrary.Load + NativeLibrary.GetExport +
/// Marshal.GetDelegateForFunctionPointer 复刻 LoadLibraryExW + GetProcAddress，
/// 不做静态 DllImport 写死。加载失败码照原厂 HkrCommErrorCode 段。
/// </summary>
public sealed class CHKR_HkrmqLoadLibrary : IDisposable
{
    /// <summary>原厂 0x180009520：LoadLibraryExW("SMQComm.dll", 0, 8) 中的库名。</summary>
    public const string LibraryFileName = "SMQComm.dll";

    /// <summary>原厂 0x180009520：dwFlags=8 = LOAD_WITH_ALTERED_SEARCH_PATH。</summary>
    private const uint LoadWithAlteredSearchPath = 0x00000008;

    private nint _libraryHandle;
    private bool _disposed;

    // ── 16 个 HKR_MQ_* 委托槽（对应原厂 DAT_18001d7xx 全局变量）────────────────
    // GetProcAddress 抓取顺序与 0x180009520.c 逐条 if 完全一致。

    /// <summary>DAT_18001d770 ← GetProcAddress("HKR_MQ_Init") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Init? HKR_MQ_Init { get; private set; }
    /// <summary>DAT_18001d790 ← GetProcAddress("HKR_MQ_Fini") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Fini? HKR_MQ_Fini { get; private set; }
    /// <summary>DAT_18001d780 ← GetProcAddress("HKR_MQ_Create") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Create? HKR_MQ_Create { get; private set; }
    /// <summary>DAT_18001d788 ← GetProcAddress("HKR_MQ_Close") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Close? HKR_MQ_Close { get; private set; }
    /// <summary>DAT_18001d7c8 ← GetProcAddress("HKR_MQ_Bind") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Bind? HKR_MQ_Bind { get; private set; }
    /// <summary>DAT_18001d7a0 ← GetProcAddress("HKR_MQ_Unbind") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Unbind? HKR_MQ_Unbind { get; private set; }
    /// <summary>DAT_18001d7a8 ← GetProcAddress("HKR_MQ_SetSocketOpt") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_SetSocketOpt? HKR_MQ_SetSocketOpt { get; private set; }
    /// <summary>DAT_18001d768 ← GetProcAddress("HKR_MQ_GetSocketOpt") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_GetSocketOpt? HKR_MQ_GetSocketOpt { get; private set; }
    /// <summary>DAT_18001d7c0 ← GetProcAddress("HKR_MQ_Connect") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Connect? HKR_MQ_Connect { get; private set; }
    /// <summary>DAT_18001d7b8 ← GetProcAddress("HKR_MQ_ConnectEx") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_ConnectEx? HKR_MQ_ConnectEx { get; private set; }
    /// <summary>DAT_18001d7b0 ← GetProcAddress("HKR_MQ_Disconnect") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Disconnect? HKR_MQ_Disconnect { get; private set; }
    /// <summary>DAT_18001d7e0 ← GetProcAddress("HKR_MQ_Send") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Send? HKR_MQ_Send { get; private set; }
    /// <summary>DAT_18001d7d8 ← GetProcAddress("HKR_MQ_Recv") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_Recv? HKR_MQ_Recv { get; private set; }
    /// <summary>DAT_18001d7d0 ← GetProcAddress("HKR_MQ_RecvEx") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_RecvEx? HKR_MQ_RecvEx { get; private set; }
    /// <summary>DAT_18001d760 ← GetProcAddress("HKR_MQ_UpdateLogLevel") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_UpdateLogLevel? HKR_MQ_UpdateLogLevel { get; private set; }
    /// <summary>DAT_18001d798 ← GetProcAddress("HKR_MQ_ReleaseMem") @0x180009520。</summary>
    public HkrMqDelegates.HKR_MQ_ReleaseMem? HKR_MQ_ReleaseMem { get; private set; }

    /// <summary>原厂 FUN_180009520 返回 0 成功、异常失败；本迁移以是否取到 HKR_MQ_Init 作已加载标志。</summary>
    public bool IsLoaded => HKR_MQ_Init is not null;

    /// <summary>
    /// 原厂 0x180009520 调的 Win32 API：LoadLibraryExW(lpLibFileName, NULL, 8)。
    /// 此处直接复用 kernel32 声明以精确复刻 dwFlags=8（LOAD_WITH_ALTERED_SEARCH_PATH），
    /// 仍属「运行时加载」，不静态引用 SMQComm.dll 的任何导出。
    /// </summary>
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "LoadLibraryExW")]
    private static extern nint LoadLibraryExW(string lpLibFileName, nint hFile, uint dwFlags);

    /// <summary>
    /// 原厂 FUN_180009520 @0x180009520：CHKR_HkrmqLoadLibrary::LoadLibrary。
    /// LoadLibraryExW("SMQComm.dll", NULL, 8) + 16×GetProcAddress。
    /// </summary>
    public void LoadLibrary() => LoadCore(LibraryFileName);

    /// <summary>
    /// 与 LoadLibrary 同语义，仅库路径由部署目录提供（原厂 0x180009520 用 FUN_18000b0d0/8390/c450
    /// 拼绝对路径后 LoadLibraryExW）——此处允许调用方传入拼好的绝对路径，flag 仍为 8。
    /// </summary>
    public void LoadLibraryFromPath(string fullPath) => LoadCore(fullPath);

    private void LoadCore(string dllPath)
    {
        if (IsLoaded)
        {
            return;
        }

        // 原厂：DAT_18001d778 == NULL 时才 LoadLibraryExW；失败抛 0xe0000010。
        _libraryHandle = LoadLibraryExW(dllPath, 0, LoadWithAlteredSearchPath);
        if (_libraryHandle == 0)
        {
            throw new HkrLoadLibraryException(HkrCommErrorCode.LoadLibraryFailed, dllPath);
        }

        try
        {
            // 抓取顺序严格照 0x180009520.c：Init, Fini, Create, Close, Bind, Unbind,
            // SetSocketOpt, GetSocketOpt, Connect, ConnectEx, Disconnect, Send, Recv,
            // RecvEx, UpdateLogLevel, ReleaseMem。每个失败码 = GetLastError | 段标记。
            HKR_MQ_Init = Get<HkrMqDelegates.HKR_MQ_Init>("HKR_MQ_Init", 0x00640000);
            HKR_MQ_Fini = Get<HkrMqDelegates.HKR_MQ_Fini>("HKR_MQ_Fini", 0x006d0000);
            HKR_MQ_Create = Get<HkrMqDelegates.HKR_MQ_Create>("HKR_MQ_Create", 0x00770000);
            HKR_MQ_Close = Get<HkrMqDelegates.HKR_MQ_Close>("HKR_MQ_Close", 0x00810000);
            HKR_MQ_Bind = Get<HkrMqDelegates.HKR_MQ_Bind>("HKR_MQ_Bind", 0x008b0000);
            HKR_MQ_Unbind = Get<HkrMqDelegates.HKR_MQ_Unbind>("HKR_MQ_Unbind", 0x00950000);
            HKR_MQ_SetSocketOpt = Get<HkrMqDelegates.HKR_MQ_SetSocketOpt>("HKR_MQ_SetSocketOpt", 0x009f0000);
            HKR_MQ_GetSocketOpt = Get<HkrMqDelegates.HKR_MQ_GetSocketOpt>("HKR_MQ_GetSocketOpt", 0x00a90000);
            HKR_MQ_Connect = Get<HkrMqDelegates.HKR_MQ_Connect>("HKR_MQ_Connect", 0x00b30000);
            HKR_MQ_ConnectEx = Get<HkrMqDelegates.HKR_MQ_ConnectEx>("HKR_MQ_ConnectEx", 0x00bd0000);
            HKR_MQ_Disconnect = Get<HkrMqDelegates.HKR_MQ_Disconnect>("HKR_MQ_Disconnect", 0x00c70000);
            HKR_MQ_Send = Get<HkrMqDelegates.HKR_MQ_Send>("HKR_MQ_Send", 0x00d10000);
            HKR_MQ_Recv = Get<HkrMqDelegates.HKR_MQ_Recv>("HKR_MQ_Recv", 0x00db0000);
            HKR_MQ_RecvEx = Get<HkrMqDelegates.HKR_MQ_RecvEx>("HKR_MQ_RecvEx", 0x00e50000);
            HKR_MQ_UpdateLogLevel = Get<HkrMqDelegates.HKR_MQ_UpdateLogLevel>("HKR_MQ_UpdateLogLevel", 0x00ef0000);
            HKR_MQ_ReleaseMem = Get<HkrMqDelegates.HKR_MQ_ReleaseMem>("HKR_MQ_ReleaseMem", 0x00f90000);
        }
        catch
        {
            // 原厂异常路径：析构 loader 并卸载库（见 GlobalInit 的失败清理分支 @0x180003050）。
            UnloadThunks();
            NativeLibrary.Free(_libraryHandle);
            _libraryHandle = 0;
            throw;
        }
    }

    /// <summary>
    /// 原厂 GetProcAddress 的托管等价：NativeLibrary.GetExport + GetDelegateForFunctionPointer。
    /// 缺符号时按原厂 GetLastError() | 段标记构造异常码。
    /// </summary>
    private T Get<T>(string exportName, int segmentMark) where T : Delegate
    {
        nint proc;
        try
        {
            proc = NativeLibrary.GetExport(_libraryHandle, exportName);
        }
        catch (EntryPointNotFoundException) { throw; }
        catch (Exception ex)
        {
            int lastError = Marshal.GetLastPInvokeError();
            throw new HkrLoadLibraryException(unchecked(lastError | segmentMark), exportName, ex);
        }

        if (proc == 0)
        {
            int lastError = Marshal.GetLastPInvokeError();
            throw new HkrLoadLibraryException(unchecked(lastError | segmentMark), exportName);
        }

        return Marshal.GetDelegateForFunctionPointer<T>(proc);
    }

    /// <summary>清空 16 个委托槽（原厂 DAT_18001d7xx 逐个置 0），不改库句柄。</summary>
    private void UnloadThunks()
    {
        HKR_MQ_Init = null;
        HKR_MQ_Fini = null;
        HKR_MQ_Create = null;
        HKR_MQ_Close = null;
        HKR_MQ_Bind = null;
        HKR_MQ_Unbind = null;
        HKR_MQ_SetSocketOpt = null;
        HKR_MQ_GetSocketOpt = null;
        HKR_MQ_Connect = null;
        HKR_MQ_ConnectEx = null;
        HKR_MQ_Disconnect = null;
        HKR_MQ_Send = null;
        HKR_MQ_Recv = null;
        HKR_MQ_RecvEx = null;
        HKR_MQ_UpdateLogLevel = null;
        HKR_MQ_ReleaseMem = null;
    }

    /// <summary>
    /// 原厂 FUN_180009460 @0x180009460：先调 DAT_18001d790(HKR_MQ_Fini)，
    /// 再把 16 个 thunk 置 0，最后 FreeLibrary(DAT_18001d778)。
    /// </summary>
    public void FreeLibrary()
    {
        HKR_MQ_Fini?.Invoke();
        UnloadThunks();
        if (_libraryHandle != 0)
        {
            NativeLibrary.Free(_libraryHandle);
            _libraryHandle = 0;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        FreeLibrary();
        _disposed = true;
    }
}

/// <summary>
/// 原厂 LoadLibrary/GetProcAddress 失败以异常携带 0xe00000xx / GetLastError|段标记 码。
/// 本类型承载该原厂返回码，便于上层与 HkrCommErrorCode 对齐。
/// </summary>
public sealed class HkrLoadLibraryException : Exception
{
    /// <summary>原厂错误码。</summary>
    public int Code { get; }

    /// <summary>失败导出名或库名。</summary>
    public string Symbol { get; }

    public HkrLoadLibraryException(int code, string symbol)
        : base($"scommunication Hkrmq LoadLibrary/GetProcAddress failed: {symbol}, code=0x{code:X8}")
    {
        Code = code;
        Symbol = symbol;
    }

    public HkrLoadLibraryException(int code, string symbol, Exception inner)
        : base($"scommunication Hkrmq LoadLibrary/GetProcAddress failed: {symbol}, code=0x{code:X8}", inner)
    {
        Code = code;
        Symbol = symbol;
    }
}
