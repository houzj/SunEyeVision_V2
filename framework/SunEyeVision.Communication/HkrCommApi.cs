using System.Collections.Concurrent;

namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 scommunication.dll 顶层 C 风格 API（HKR_COMM_*）——逐函数薄封装，
/// 函数名/语义/错误码照原厂 vtable 分派。所有句柄空统一返回 0xe0000001。
///
/// 原厂全局：
///   DAT_18001d85c 引用计数；DAT_18001d650 CHKR_HkrmqLoadLibrary 单例；
///   DAT_18001d648 CPCIEMqLoadLibrary 单例；DAT_18001d860/70/80 全局句柄表（std::list+mutex）。
/// 本迁移用静态字段 + ConcurrentDictionary 承载等价生命周期（非逐字节同构——停手补证 C++ 容器布局）。
/// </summary>
public static class HkrCommApi
{
    private static readonly object Sync = new();
    private static int _refCount;                         // DAT_18001d85c
    private static CHKR_HkrmqLoadLibrary? _hkrmqLoader;   // DAT_18001d650
    private static int _nextHandle = 1;
    private static readonly ConcurrentDictionary<nint, CHKR_CommunicationBase> Handles = new(); // DAT_18001d860/70/80

    // ── 全局生命周期 ─────────────────────────────────────────────────────────

    /// <summary>
    /// 原厂 HKR_COMM_GlobalInit @0x180003050：
    /// 引用计数非 0 则 ++ 返回 0；否则构造 CHKR_HkrmqLoadLibrary(FUN_180009520) 与
    /// CPCIEMqLoadLibrary(FUN_180007b50) 单例，任一 LoadLibrary 失败 -0x1ffffffe。
    /// 【停手补证】PCIEMq（PCIEMQComm.dll）非 Hkrmq 链路（MQType=1 不走），本项目只加载 Hkrmq；
    /// 原厂「两者都构造」的双库语义在此保留为单一 Hkrmq 库加载，PCIEMq 缺口标注。
    /// </summary>
    public static int HKR_COMM_GlobalInit(string? hkrmqDllPath = null)
    {
        lock (Sync)
        {
            if (_refCount != 0)
            {
                _refCount++;
                return 0;
            }

            var loader = new CHKR_HkrmqLoadLibrary();
            try
            {
                // 原厂 FUN_180009520 取拼好的 "SMQComm.dll" 路径（支持外部指定以适配部署目录）。
                if (hkrmqDllPath is null)
                {
                    loader.LoadLibrary();
                }
                else
                {
                    loader.LoadLibraryFromPath(hkrmqDllPath);
                }
            }
            catch (HkrLoadLibraryException ex)
            {
                _ = ex;
                loader.Dispose();
                return HkrCommErrorCode.GlobalInitFailed; // -0x1ffffffe
            }
            _hkrmqLoader = loader;
            _refCount++;
            return 0;
        }
    }

    /// <summary>
    /// 原厂 HKR_COMM_Fini @0x180003230：
    /// 引用计数 &gt;1 则 -- 返回 0；减到 0 则遍历全局句柄表逐个调 vtable+0x58(HKR_DestroyRes)，
    /// 再卸载 Hkrmq/PCIEMq 库（FUN_180009460 / FUN_180007a70）。
    /// </summary>
    public static int HKR_COMM_Fini()
    {
        lock (Sync)
        {
            if (_refCount == 0)
            {
                return 0;
            }
            _refCount--;
            if (_refCount > 0)
            {
                return 0;
            }

            foreach (var obj in Handles.Values)
            {
                obj.HKR_DestroyRes();
            }
            Handles.Clear();

            _hkrmqLoader?.FreeLibrary(); // 原厂 FUN_180009460
            _hkrmqLoader = null;
            return 0;
        }
    }

    // ── 句柄创建 / 工厂分派 ───────────────────────────────────────────────────

    /// <summary>
    /// 原厂 HKR_COMM_CreateHandle @0x180002db0：
    /// 句柄出参空 → 0xe0000001；memset 0x100 info，local_104=typeCode，转 CreateHandleEx。
    /// </summary>
    public static int HKR_COMM_CreateHandle(out nint handle, int typeCode)
    {
        handle = 0;
        // 原厂 param_1==NULL 校验：out 参数由托管保证非 null，等价语义以返回对象为准。
        var info = new HkrCreateHandleInfo { TypeCode = typeCode };
        var obj = HKR_COMM_CreateHandleExCore(info, out int ret);
        if (ret != 0 || obj is null)
        {
            return ret != 0 ? ret : HkrCommErrorCode.CreateFailed;
        }
        int id = _nextHandle++;
        Handles[id] = obj;
        handle = id;
        return 0;
    }

    /// <summary>
    /// 原厂 HKR_COMM_CreateHandleEx @0x180002b50：
    /// switch(param_2[1]) 传输类型码 → 建对应 factory → HKR_CreateCommunicaton() → vtable+0x50 Init，
    /// 成功登记入全局句柄表，失败 0xe000000a。
    /// 【停手补证】仅 Hkrmq(0x1e~0x23) 分支实现；Udp/Zeromq/Nanomsg/PCIEMq 工厂缺口返回 0xe000000a。
    /// </summary>
    public static int HKR_COMM_CreateHandleEx(out nint handle, int typeCode)
    {
        handle = 0;
        var obj = HKR_COMM_CreateHandleExCore(new HkrCreateHandleInfo { TypeCode = typeCode }, out int ret);
        if (ret != 0 || obj is null)
        {
            return ret != 0 ? ret : HkrCommErrorCode.CreateFailed;
        }
        int id = _nextHandle++;
        Handles[id] = obj;
        handle = id;
        return 0;
    }

    /// <summary>
    /// CreateHandleEx 核心分派（对应 @0x180002b50 switch）：
    /// 类型码 &lt;1 或 &gt;0x29 → 0xe000000a；Hkrmq 造工厂 → 对象 → vtable+0x50(GetSocketStatus) 校验。
    /// </summary>
    private static CHKR_CommunicationBase? HKR_COMM_CreateHandleExCore(HkrCreateHandleInfo info, out int ret)
    {
        ret = 0;
        int code = info.TypeCode;
        if (code < 1 || code > 0x29)
        {
            ret = HkrCommErrorCode.CreateFailed;
            return null;
        }

        var loader = _hkrmqLoader;
        if (loader is null)
        {
            // 原厂要求先 HKR_COMM_GlobalInit；未初始化视同工厂不可用 → 0xe000000a。
            ret = HkrCommErrorCode.CreateFailed;
            return null;
        }

        CHKR_FactoryCommunicationBase? factory;
        if (code >= (int)HkrTransportType.HkrmqMin && code <= (int)HkrTransportType.HkrmqMax)
        {
            factory = new CHKR_FactoryCommunicationHkrmq(code, loader);
        }
        else
        {
            // Udp/Zeromq/Nanomsg/PCIEMq：非本项目范围 —— 停手补证，不自研。
            factory = null;
        }

        if (factory is null)
        {
            ret = HkrCommErrorCode.CreateFailed;
            return null;
        }

        var obj = factory.HKR_CreateCommunicaton();
        if (obj is null)
        {
            ret = HkrCommErrorCode.CreateFailed;
            return null;
        }

        // 原厂 CreateHandleEx：factory 析构后 vtable+0x50 校验新建对象，非 0 直接返回。
        int initRet = obj.HKR_GetSocketStatus();
        if (initRet != 0)
        {
            ret = initRet;
            return null;
        }
        return obj;
    }

    /// <summary>原厂 HKR_COMM_DestroyHandle @0x180002e20：从表中移除并调 vtable+0x58 销毁。</summary>
    public static int HKR_COMM_DestroyHandle(nint handle)
    {
        if (!Handles.TryRemove(handle, out var obj))
        {
            return HkrCommErrorCode.InvalidHandle;
        }
        obj.HKR_DestroyRes();
        return 0;
    }

    // ── 薄封装：vtable 分派（原厂 0x180002f10~0x180003010）─────────────────────

    /// <summary>原厂 HKR_COMM_Init @0x180002f10：句柄空 0xe0000001；vtable+8 → HKR_Init。</summary>
    public static int HKR_COMM_Init(nint handle, HkrCommInitInfo info)
        => Resolve(handle)?.HKR_Init(info) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_Write @0x180002f30：vtable+0x10 → HKR_Write。</summary>
    public static int HKR_COMM_Write(nint handle, in HkrCommWriteInfo info)
        => Resolve(handle)?.HKR_Write(in info) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_Read @0x180002f50：vtable+0x18 → HKR_Read。</summary>
    public static int HKR_COMM_Read(nint handle, ref HkrCommReadInfo info)
        => Resolve(handle)?.HKR_Read(ref info) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_SetOption @0x180002f70：vtable+0x20。</summary>
    public static int HKR_COMM_SetOption(nint handle, in HkrCommOptionInfo info)
        => Resolve(handle)?.HKR_SetOption(in info) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_GetOption @0x180002f90：vtable+0x28。</summary>
    public static int HKR_COMM_GetOption(nint handle, ref HkrCommOptionInfo info)
        => Resolve(handle)?.HKR_GetOption(ref info) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_SetOptionList @0x180002fb0：vtable+0x30。</summary>
    public static int HKR_COMM_SetOptionList(nint handle, nint infoList)
        => Resolve(handle)?.HKR_SetOptionList(infoList) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_GetOptionList @0x180002fd0：vtable+0x38。</summary>
    public static int HKR_COMM_GetOptionList(nint handle, nint infoList)
        => Resolve(handle)?.HKR_GetOptionList(infoList) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_GetAvailablePort @0x180002ff0：vtable+0x40。</summary>
    public static int HKR_COMM_GetAvailablePort(nint handle, ref ushort port)
        => Resolve(handle)?.HKR_GetAvailablePort(ref port) ?? HkrCommErrorCode.InvalidHandle;

    /// <summary>原厂 HKR_COMM_GetLastErrorMsg @0x180003010：vtable+0x48。</summary>
    public static string? HKR_COMM_GetLastErrorMsg(nint handle, int error)
        => Resolve(handle)?.HKR_GetLastErrorMsg(error);

    private static CHKR_CommunicationBase? Resolve(nint handle)
        => handle != 0 && Handles.TryGetValue(handle, out var obj) ? obj : null;

    /// <summary>
    /// 原厂 HKR_COMM_UpdateLogLevel @0x1800027f0：DAT_18001d760(HKR_MQ_UpdateLogLevel) 非空则调。
    /// </summary>
    public static void HKR_COMM_UpdateLogLevel(int level)
    {
        _hkrmqLoader?.HKR_MQ_UpdateLogLevel?.Invoke(level);
    }

    // ── 其它导出（缺口标注）──────────────────────────────────────────────────

    /// <summary>原厂 HKR_COMM_EnumDevs @0x180002840 / GetDevInfo @0x180002890 / SetDevAlias @0x180002af0 / SetLogInfo @0x180002790：同类 vtable 封装，函数体在册但依赖尚未还原的设备结构 → 停手补证，不自定结构。</summary>
    public static int HKR_COMM_EnumDevs(nint handle, nint buffer) => HkrCommErrorCode.NotSupported;
}

/// <summary>
/// 原厂 HKR_COMM_CreateHandleEx 的 param_2 结构（@0x180002b50 只用 [0]/[1]）：
/// param_2[1]=传输类型码，PCIEMq 分支读 param_2[0]。
/// 结构其余字段未还原——停手补证，只保留使用点字段。
/// </summary>
internal struct HkrCreateHandleInfo
{
    public int Reserved;   // param_2[0]
    public int TypeCode;   // param_2[1]
}
