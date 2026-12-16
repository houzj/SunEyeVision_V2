namespace SunEyeVision.Communication;

/// <summary>
/// 原厂传输类型码：HKR_COMM_CreateHandleEx 的 param_2[1]（@0x180002b50 switch）。
/// 每类值对应一个 CHKR_FactoryCommunication* 工厂；本项目实现 Hkrmq 分支（MQType=1 默认）。
/// </summary>
public enum HkrTransportType
{
    /// <summary>@0x180002b50 case 1 → CHKR_FactoryCommunicationUdp（缺口，未迁移）</summary>
    Udp = 0x01,

    /// <summary>@0x180002b50 case 8~0xc → CHKR_FactoryCommunicationZeromq（缺口，未迁移）</summary>
    ZeromqMin = 0x08,
    ZeromqMax = 0x0c,

    /// <summary>@0x180002b50 case 0x14~0x1b → CHKR_FactoryCommunicationNanomsg（缺口，未迁移）</summary>
    NanomsgMin = 0x14,
    NanomsgMax = 0x1b,

    /// <summary>@0x180002b50 case 0x1e~0x23 → CHKR_FactoryCommunicationHkrmq（本项目实现）</summary>
    HkrmqMin = 0x1e,
    HkrmqMax = 0x23,

    /// <summary>@0x180002b50 case 0x24~0x29 → CHKR_FactoryCommunicationPCIEMq（缺口，未迁移）</summary>
    PCIEMqMin = 0x24,
    PCIEMqMax = 0x29,
}

/// <summary>
/// 原厂 Hkrmq 模式码：CHKR_FactoryCommunicationHkrmq::HKR_CreateCommunicaton(int) @0x1800090c0 switch。
/// </summary>
public enum HkrmqMode
{
    /// <summary>@0x1800090c0 case 0x1e → CHKR_CommunicationHkrmqPairS（worker mode 1 = PairServer）</summary>
    PairS = 0x1e,

    /// <summary>@0x1800090c0 case 0x1f → CHKR_CommunicationHkrmqPairC（worker mode 0 = PairClient）</summary>
    PairC = 0x1f,

    /// <summary>@0x1800090c0 case 0x20 → CHKR_CommunicationHkrmqRep（worker mode 4 = Response）</summary>
    Rep = 0x20,

    /// <summary>@0x1800090c0 case 0x21 → CHKR_CommunicationHkrmqReq（worker mode 5 = Require）</summary>
    Req = 0x21,

    /// <summary>@0x1800090c0 case 0x22 → CHKR_CommunicationHkrmqPub（worker mode 2 = Publish）</summary>
    Pub = 0x22,

    /// <summary>@0x1800090c0 case 0x23 → CHKR_CommunicationHkrmqSub（worker mode 3 = Subject）</summary>
    Sub = 0x23,
}

/// <summary>
/// 原厂 SMQComm worker 模式码：HKR_MQ_Create 第二参，
/// CCommFactory::CreateMQWorker switch @SMQComm 0x18001a320。
/// 6 个模式子类 ctor（scommunication 0x180009210~0x1800093a0）分别传入这些值。
/// 与兄弟工程 SunEyeVision.SMQComm 的 MqWorkerMode 同值（照原厂）。
/// </summary>
public enum MqWorkerMode
{
    /// <summary>CHKR_CommunicationHkrmqPairC ctor @0x180009260</summary>
    PairClient = 0,

    /// <summary>CHKR_CommunicationHkrmqPairS ctor @0x180009210</summary>
    PairServer = 1,

    /// <summary>CHKR_CommunicationHkrmqPub ctor @0x180009350</summary>
    Publish = 2,

    /// <summary>CHKR_CommunicationHkrmqSub ctor @0x1800093a0</summary>
    Subject = 3,

    /// <summary>CHKR_CommunicationHkrmqRep ctor @0x1800092b0</summary>
    Response = 4,

    /// <summary>CHKR_CommunicationHkrmqReq ctor @0x180009300</summary>
    Require = 5,
}

/// <summary>
/// 原厂返回码（逐值来自顶层导出/链路函数体；原厂多为无符号字面量，负数处以 int 字面量保留）。
/// </summary>
public static class HkrCommErrorCode
{
    /// <summary>成功；顶层 wrapper 与 FUN_180008580 case 0。</summary>
    public const int Success = 0;

    /// <summary>0xe0000001：句柄空（HKR_COMM_Init/Write/Read @0x180002f10/2f30/2f50），等价于 -0x1fffffff 非法参数。</summary>
    public const int InvalidHandle = unchecked((int)0xe0000001);

    /// <summary>-0x1fffffff：HKR_Init/Write/Read 参数空（@0x180008940/8980/89f0）。</summary>
    public const int InvalidArgument = unchecked((int)0xe0000001);

    /// <summary>-0x1ffffff1：内部 MQ 句柄空（this+0x18==0）。</summary>
    public const int NoMqHandle = unchecked((int)0xe000000f);

    /// <summary>0xe000000a：HKR_COMM_CreateHandleEx 工厂/Init 失败 @0x180002b50。</summary>
    public const int CreateFailed = unchecked((int)0xe000000a);

    /// <summary>-0x1ffffff9：HKR_GetAvailablePort @0x180005040，Hkrmq 不支持动态端口。</summary>
    public const int NotSupported = unchecked((int)0xe0000007);

    /// <summary>-0x1ffffffe：HKR_COMM_GlobalInit @0x180003050，Hkrmq/PCIEMq 任一 LoadLibrary 失败。</summary>
    public const int GlobalInitFailed = unchecked((int)0xe0000002);

    /// <summary>0xe0000010：CHKR_HkrmqLoadLibrary::LoadLibrary @0x180009520，LoadLibraryExW 失败。</summary>
    public const int LoadLibraryFailed = unchecked((int)0xe0000010);
}

/// <summary>
/// 原厂 HKR_COMM_WRITE_INFO（@0x180008980 HKR_Write 使用点定性）。
/// 字段符号名未还原（PDB scommunication.pdb GUID 841ccbd4）——停手补证，按使用点偏移定性。
/// </summary>
public readonly struct HkrCommWriteInfo
{
    /// <summary>+0x00 数据指针。</summary>
    public nint Data { get; init; }

    /// <summary>+0x08 数据长度（Ghidra 按 int 读取）。</summary>
    public int Length { get; init; }
}

/// <summary>
/// 原厂 HKR_COMM_READ_INFO（@0x1800089f0 HKR_Read 使用点定性）。
/// 字段符号名未还原——停手补证，按使用点偏移定性。
/// </summary>
public struct HkrCommReadInfo
{
    /// <summary>
    /// +0x00：==1 为「只取数据指针」模式（调 HKR_MQ_RecvEx），
    /// 否则用 +0x08 缓冲 / +0x10 长度 / +0x20 超时（调 HKR_MQ_Recv）。
    /// </summary>
    public int Mode;

    /// <summary>+0x08：接收缓冲 / 只取指针模式下回填得到的数据指针。</summary>
    public nint Buffer;

    /// <summary>+0x10：缓冲长度（调用方给）/ 只取指针模式下回填长度（local_20[0]）。</summary>
    public int Length;

    /// <summary>+0x18：只取指针模式下回填的类型字段（local_20[0]）。</summary>
    public nint TypeOut;

    /// <summary>+0x20：接收超时（毫秒）。</summary>
    public int Timeout;
}

/// <summary>
/// 原厂 HKR_COMM_OPTION_INFO（@0x180008b00 HKR_SetOption 使用点定性）。
/// +0x00 option 类型（case 1=Bind/2=Unbind/3=Connect/4=Disconnect/0x10=ReleaseMem/
/// 0x11=ConnectEx/default=SetSocketOpt），+0x08 值指针；后续字段停手补证。
/// </summary>
public readonly struct HkrCommOptionInfo
{
    /// <summary>+0x00 option 类型。</summary>
    public int Option { get; init; }

    /// <summary>+0x08 值指针（字符串/结构，随 Option 而定）。</summary>
    public nint Value { get; init; }

    /// <summary>+0x18 SetSocketOpt 的 optlen（default 分支使用）。</summary>
    public int ValueLength { get; init; }
}
