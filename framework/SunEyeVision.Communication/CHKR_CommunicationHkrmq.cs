using System.Runtime.InteropServices;

namespace SunEyeVision.Communication;

/// <summary>
/// 原厂 CHKR_CommunicationHkrmq —— Hkrmq 后端通信对象。
/// 函数体证据（均在册）：
///   ctor    @0x180008650 / 0x180001f70      HKR_Init    @0x180008940
///   HKR_Write @0x180008980                  HKR_Read    @0x1800089f0
///   HKR_SetOption @0x180008b00              HKR_DestroyRes @0x180009050
///   DeInit  @0x180009060                    ResetMember @0x1800075a0
///   HKR_GetSocketStatus @0x180007580        HKR_GetAvailablePort @0x180005040
///   HKR_GetLastErrorMsg / GetOption @0x180007410
///   HKR_SetOptionList @0x180007420          HKR_GetOptionList @0x1800074b0
/// 错误码映射 FUN_180008580 @0x180008580。
///
/// this+0x18 = 从 HKR_MQ_Create 取得的 worker 句柄（由 6 个模式子类 ctor 创建）。
/// 读写/选项走 CHKR_HkrmqLoadLibrary 从 SMQComm.dll 动态抓来的 HKR_MQ_* thunk。
/// </summary>
public class CHKR_CommunicationHkrmq : CHKR_CommunicationBase
{
    /// <summary>原厂 0x180009520 抓来的 HKR_MQ_* 委托宿主（单例，由 GlobalInit 构造）。</summary>
    protected readonly CHKR_HkrmqLoadLibrary Loader;

    /// <summary>
    /// 原厂 ctor @0x180008650 通过 FUN_1800079d0/FUN_1800062e0 注册的错误码映射键。
    /// 映射表内部实现（FUN_1800079d0/FUN_1800062e0）未逐段消费——停手补证，
    /// 此处只按 ctor 函数体原样保留注册键，不自行设计映射算法。
    /// </summary>
    private static readonly long[] ErrorMapKeys =
    {
        0x10000001e, 0x1f, 0x400000020, 0x500000021, 0x200000022, 0x300000023,
        5, 0x100000006, 0x200000007, 0x300000008, 0x400000009,
    };

    /// <summary>原厂 ctor @0x180008650：写 vftable、this+8=0、this+0x10=0、this+0x18=0、注册错误码映射。</summary>
    public CHKR_CommunicationHkrmq(CHKR_HkrmqLoadLibrary loader)
    {
        Loader = loader ?? throw new ArgumentNullException(nameof(loader));
        // 原厂 ctor 注册 ErrorMapKeys（FUN_1800079d0 + FUN_1800062e0）——停手补证内部算法。
        _ = ErrorMapKeys;
        Handle = 0; // this+0x18
    }

    /// <summary>
    /// 原厂 FUN_180008580 @0x180008580：Hkrmq 返回码 → HKR_COMM_* 统一错误码映射。
    /// 逐 case 照抄函数体；case 0xf 落 0xe0000111。
    /// </summary>
    internal static int MapError(int code) => code switch
    {
        0 => 0,
        1 => unchecked((int)0xe0000007),
        2 => unchecked((int)0xe0000001),
        3 or 10 => unchecked((int)0xe0000002),
        4 => unchecked((int)0xe000000f),
        5 => unchecked((int)0xe0000104),
        6 or 8 => unchecked((int)0xe0000106),
        7 => unchecked((int)0xe0000100),
        9 => unchecked((int)0xe0000108),
        0xb => unchecked((int)0xe000010d),
        0xc => unchecked((int)0xe0000012),
        0xd => unchecked((int)0xe000010f),
        0xe => unchecked((int)0xe000010e),
        0xf => unchecked((int)0xe0000111),
        _ => code,
    };

    /// <summary>
    /// 原厂 vtable+0x30 内部虚调用（由 HKR_Init @0x180008940 间接调用，结果交 FUN_180008580 映射）。
    /// 【停手补证】该 vtable 槽与顶层 SetOptionList 同号（0x30），原厂符号名/完整语义未还原；
    /// 此处按调用链保留「Init 中先跑内部初始化 → 再映射错误码」的分派点，不自研算法。
    /// </summary>
    protected virtual int HKR_InitCore() => 0;

    /// <summary>原厂 HKR_Init @0x180008940：info 空→-0x1fffffff；this+0x18 空→-0x1ffffff1；vtable+0x30→MapError。</summary>
    public override int HKR_Init(HkrCommInitInfo info)
    {
        if (info is null)
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        if (Handle == 0)
        {
            return HkrCommErrorCode.NoMqHandle;
        }
        int inner = HKR_InitCore();
        return inner == 0 ? 0 : MapError(inner);
    }

    /// <summary>
    /// 原厂 HKR_Write @0x180008980：
    /// info 空或 data/len 空→-0x1fffffff；this+0x18 或 HKR_MQ_Send thunk 空→-0x1ffffff1；
    /// 否则 (*HKR_MQ_Send)(handle, data, len, 0)，非 0 经 FUN_180008580 映射。
    /// </summary>
    public override unsafe int HKR_Write(in HkrCommWriteInfo info)
    {
        if (info.Data == 0 || info.Length == 0)
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        var send = Loader.HKR_MQ_Send;
        if (Handle == 0 || send is null)
        {
            return HkrCommErrorCode.NoMqHandle;
        }
        int ret = send(Handle, info.Data, info.Length, 0);
        return ret == 0 ? 0 : MapError(ret);
    }

    /// <summary>
    /// 原厂 HKR_Read @0x1800089f0：
    /// info 空或 (mode!=1 且 buf/len 空)→-0x1fffffff；this+0x18 或 HKR_MQ_Recv thunk 空→-0x1ffffff1。
    /// mode==1 → (*HKR_MQ_RecvEx)(handle, &amp;ptr)，回填 ptr/len/type，MapError(0)；
    /// 否则 → (*HKR_MQ_Recv)(handle, buf, &amp;len, timeout)，MapError(ret)。
    /// </summary>
    public override unsafe int HKR_Read(ref HkrCommReadInfo info)
    {
        if (info.Mode != 1 && (info.Buffer == 0 || info.Length == 0))
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        var recv = Loader.HKR_MQ_Recv;
        if (Handle == 0 || recv is null)
        {
            return HkrCommErrorCode.NoMqHandle;
        }

        if (info.Mode == 1)
        {
            var recvEx = Loader.HKR_MQ_RecvEx;
            if (recvEx is null)
            {
                return HkrCommErrorCode.NoMqHandle;
            }
            nint dataPtr = 0;
            int retRecvEx = recvEx(Handle, (nint)(&dataPtr));
            if (retRecvEx == 0)
            {
                info.Buffer = dataPtr;
                info.TypeOut = 0; // local_20[0] = 0（@0x1800089f0）
                return MapError(0);
            }
            return MapError(retRecvEx);
        }

        int len = info.Length;
        int ret = recv(Handle, info.Buffer, (nint)(&len), info.Timeout);
        return MapError(ret);
    }

    /// <summary>
    /// 原厂 HKR_SetOption @0x180008b00 switch(option)：
    /// 1=Bind, 2=Unbind, 3=Connect, 4=Disconnect, 0x10=ReleaseMem, 0x11=ConnectEx, default=SetSocketOpt。
    /// 字符串 option 的解析（FUN_1800056b0/FUN_180006440/FUN_180005630 等）未逐段消费——停手补证，
    /// 此处按调用链保留「取 thunk → 传入 option 值 → MapError」语义，不自研字符串打包算法。
    /// </summary>
    public override unsafe int HKR_SetOption(in HkrCommOptionInfo info)
    {
        if (info.Value == 0)
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        var bind = Loader.HKR_MQ_Bind;
        var unbind = Loader.HKR_MQ_Unbind;
        var connect = Loader.HKR_MQ_Connect;
        var connectEx = Loader.HKR_MQ_ConnectEx;
        var disconnect = Loader.HKR_MQ_Disconnect;
        var setSockOpt = Loader.HKR_MQ_SetSocketOpt;
        var release = Loader.HKR_MQ_ReleaseMem;
        if (Handle == 0 || bind is null || unbind is null || connect is null ||
            connectEx is null || disconnect is null || setSockOpt is null || release is null)
        {
            return HkrCommErrorCode.NoMqHandle;
        }

        int ret = info.Option switch
        {
            1 => bind(Handle, info.Value),
            2 => unbind(Handle, info.Value),
            3 => connect(Handle, info.Value, 0),
            4 => disconnect(Handle, info.Value),
            0x10 => release(Handle, info.Value),
            0x11 => connectEx(Handle, info.Value),
            _ => setSockOpt(Handle, info.Option, info.Value, info.ValueLength),
        };
        return MapError(ret);
    }

    /// <summary>原厂 HKR_GetOption @0x180007410（Hkrmq 版）：固定返回 nullptr（等效不支持）→ 停手补证。</summary>
    public override int HKR_GetOption(ref HkrCommOptionInfo info) => HkrCommErrorCode.NotSupported;

    /// <summary>
    /// 原厂 HKR_SetOptionList @0x180007420：this+0x18 非空时按 count 逐个调 vtable+0x20(HKR_SetOption)，
    /// 每项步长 0x30、数据自 +8 起；任一非 0 立即返回。
    /// 【停手补证】HKR_COMM_OPTION_INFO_LIST 字段定义未还原，按 0x30 步长遍历的语义保留，不自定结构。
    /// </summary>
    public override unsafe int HKR_SetOptionList(nint infoList)
    {
        if (infoList == 0)
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        if (Handle == 0)
        {
            return HkrCommErrorCode.NoMqHandle;
        }
        int count = *(int*)infoList;
        for (uint i = 0; i < (uint)count; i++)
        {
            nint item = infoList + (nint)(i * 0x30) + 8;
            // 原厂经 vtable+0x20 调 HKR_SetOption；此处直接虚调用等价分派。
            var opt = HkrCommOptionInfoFromNative(item);
            int ret = HKR_SetOption(in opt);
            if (ret != 0)
            {
                return ret;
            }
        }
        return 0;
    }

    /// <summary>
    /// 原厂 HKR_GetOptionList @0x1800074b0：同 SetOptionList，步长 0x30、vtable+0x28(HKR_GetOption)。
    /// 【停手补证】列表结构未还原。
    /// </summary>
    public override unsafe int HKR_GetOptionList(nint infoList)
    {
        if (infoList == 0)
        {
            return HkrCommErrorCode.InvalidArgument;
        }
        if (Handle == 0)
        {
            return HkrCommErrorCode.NoMqHandle;
        }
        int count = *(int*)infoList;
        for (uint i = 0; i < (uint)count; i++)
        {
            nint item = infoList + (nint)(i * 0x30) + 8;
            var opt = HkrCommOptionInfoFromNative(item);
            int ret = HKR_GetOption(ref opt);
            if (ret != 0)
            {
                return ret;
            }
        }
        return 0;
    }

    /// <summary>原厂 HKR_GetAvailablePort @0x180005040：固定 -0x1ffffff9（Hkrmq 不支持动态端口）。</summary>
    public override int HKR_GetAvailablePort(ref ushort port) => HkrCommErrorCode.NotSupported;

    /// <summary>原厂 HKR_GetLastErrorMsg @0x180007410（Hkrmq 版）：固定返回 nullptr。</summary>
    public override string? HKR_GetLastErrorMsg(int error) => null;

    /// <summary>原厂 HKR_DestroyRes @0x180009050：DAT_18001d790(HKR_MQ_Fini) 非空则调用。</summary>
    public override void HKR_DestroyRes()
    {
        Loader.HKR_MQ_Fini?.Invoke();
    }

    /// <summary>原厂 DeInit @0x180009060（private）：this+0x18 非空且 HKR_MQ_Close 非空则 Close，再把句柄置 0。</summary>
    protected int DeInit()
    {
        var close = Loader.HKR_MQ_Close;
        if (Handle != 0 && close is not null)
        {
            close(Handle);
        }
        Handle = 0;
        return 0;
    }

    /// <summary>原厂 ResetMember @0x1800075a0（private）：this+0x18 = 0。</summary>
    protected int ResetMember()
    {
        Handle = 0;
        return 0;
    }

    /// <summary>
    /// 复刻 6 个模式子类 ctor 公共尾部（@0x180009210~0x1800093a0）：
    /// if (this+0x18 == 0) (*DAT_18001d780)(this+0x18, workerMode, in_R8, in_R9, uVar1=-2)。
    /// in_R8/in_R9 未解析——停手补证，按 0 占位；uVar1=-2 原样保留。
    /// </summary>
    protected unsafe void CreateMqHandle(int workerMode)
    {
        var create = Loader.HKR_MQ_Create;
        if (Handle != 0 || create is null)
        {
            return;
        }
        nint handle = 0;
        create((nint)(&handle), workerMode, 0, 0, (nint)(-2));
        Handle = handle;
    }

    /// <summary>
    /// 从 HKR_COMM_OPTION_INFO_LIST 单项原生内存读 option/value/len（偏移按 0x180008b00 使用点定性）。
    /// 结构定义缺失——停手补证，仅覆盖使用点可见字段。
    /// </summary>
    private static unsafe HkrCommOptionInfo HkrCommOptionInfoFromNative(nint item) => new()
    {
        Option = *(int*)item,
        Value = *(nint*)(item + 8),
        ValueLength = *(int*)(item + 0x18),
    };
}
