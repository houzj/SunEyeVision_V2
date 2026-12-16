using System.Buffers.Binary;

namespace SunEyeVision.SMQComm;

/// <summary>原厂 worker 模式码（CCommFactory::CreateMQWorker switch，0x18001a320）。</summary>
public enum MqWorkerMode
{
    PairClient = 0,
    PairServer = 1,
    Publish = 2,
    Subject = 3,
    Response = 4,
    Require = 5,
}

/// <summary>
/// 原厂返回码 / 常量（逐个来自导出与链路函数体；原厂符号名未还原，按反编译语义命名）。
/// </summary>
public static class HkrMqConstants
{
    public const int Success = 0;                 // 原厂 0x18002af00 等：成功返回 0
    public const int InvalidHandle = 4;           // 原厂 0x18002ae60/eb0/ec0：句柄空返回 4
    public const int InvalidArgument = 2;         // 原厂 0x18002ae00/ae20：参数空返回 2
    public const int OutOfMemory = 3;             // 原厂 0x18001a320：operator_new 失败返回 3
    public const int ConnectFailed = 7;           // 原厂 0x1800052a0 ConnectToServer 各失败分支
    public const int PackageFailed = 10;          // 原厂 0x180004230 PackageMsgAndSendData 打包失败
    public const int SendFailed = 6;              // 原厂 0x180004230 SendData 失败

    /// <summary>原厂 0x180030d40/0x180004230：固定魔数 0x686b726d（内存字节 "hkrm"）。</summary>
    public const uint Magic = 0x686b726d;

    /// <summary>原厂 0x18001a0a0 CCommFactory::InitRes 日志："HPR Version[0x%x]" = 0x101000c。</summary>
    public const int HprVersion = 0x101000c;

    /// <summary>原厂 0x180004230：发送超时初值 3000，按实际耗时累加。</summary>
    public const int SendTimeoutInitMs = 3000;

    /// <summary>原厂 0x18002b010：CCommFactory 单例 operator_new(0x100)。</summary>
    public const int FactoryInstanceSize = 0x100;
}

/// <summary>
/// 原厂 24 字节网络序报文头。
/// 字段布局逐字节来自 FUN_180030d40（0x180030d40）；原厂字段名未还原（PDB GUID 18c07ab4），
/// 仅按函数体定性命名，禁止当作权威符号名 —— 见 README §4 / §6.1。
/// </summary>
public struct HkrMsgHeader
{
    public const int Size = 0x18; // 24 字节固定头（0x180004230: uVar11 = param_3 + 0x18）

    public uint Magic;        // +0x00 htonl(0x686b726d)
    public uint TimeHigh;     // +0x04 htonl(微秒时间戳高 32 位)
    public uint TimeLow;      // +0x08 htonl(微秒时间戳低 32 位)
    public uint TotalLength;  // +0x0c htonl(整包长度 = 载荷长度 + 0x18)
    public ushort Short1;     // +0x10 htons(消息类型 param_4)
    public ushort Short2;     // +0x12 htons(全局序号 DAT_180874024)
    public uint Reserved;     // +0x14 原样 0（模板 local_50 = 0）

    /// <summary>
    /// 原厂 0x180030d40 FUN_180030d40（报文头工厂）：
    /// htonl 魔数 / 微秒时间戳 / htonl(param_1[3]) / htons 两个 short / memcpy 追加载荷。
    /// </summary>
    public static int PackageMsgHead(
        ReadOnlySpan<uint> template, ReadOnlySpan<byte> payload, short type, ushort seq, Span<byte> dst)
    {
        // 原厂 0x180030d40：local_58 = 0x686b726d；时间戳 = GetSystemTimeAsFileTime()/10 + (-0x295e9648864000)
        long fileTime = DateTime.UtcNow.ToFileTimeUtc();
        long micros = fileTime / 10 - 0x295e9648864000L;
        uint timeHigh = (uint)((ulong)micros >> 0x20);
        uint timeLow = (uint)micros;

        // 原厂 0x180030d40：uVar7 = htonl(param_1[3]) —— 整包长 = 载荷 + 0x18
        uint totalLength = (uint)(payload.Length + Size);

        BinaryPrimitives.WriteUInt32BigEndian(dst[0x00..], HkrMqConstants.Magic); // htonl(*param_1)
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x04..], timeHigh);   // htonl(hi(micros))
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x08..], timeLow);    // htonl(lo(micros))
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x0c..], totalLength);// htonl(param_1[3])
        BinaryPrimitives.WriteUInt16BigEndian(dst[0x10..], (ushort)type); // htons((u_short)param_1[4])
        BinaryPrimitives.WriteUInt16BigEndian(dst[0x12..], seq);        // htons(*(u_short*)(param_1+0x12))
        // 原厂 0x180030d40：local_28._4_4_ = (u32)(*(undefined8*)(param_1+4) >> 0x20) —— 模板 u32 @+8（local_50 = 0）
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x14..], template.Length > 2 ? template[2] : 0u);

        // 原厂 0x180030d40：memcpy(param_4 + 3, param_2, param_3)
        payload.CopyTo(dst[Size..]);
        return 1; // 原厂 return 1
    }

    /// <summary>按网络序从 24B 头解出字段（对应 CMQCommBase::ProcessRecvData 0x18002f210 的读取偏移）。</summary>
    public static HkrMsgHeader Parse(ReadOnlySpan<byte> src)
    {
        if (src.Length < Size) throw new ArgumentException("24B 报文头缓冲不足", nameof(src));
        return new HkrMsgHeader
        {
            Magic = BinaryPrimitives.ReadUInt32BigEndian(src[0x00..]),
            TimeHigh = BinaryPrimitives.ReadUInt32BigEndian(src[0x04..]),
            TimeLow = BinaryPrimitives.ReadUInt32BigEndian(src[0x08..]),
            TotalLength = BinaryPrimitives.ReadUInt32BigEndian(src[0x0c..]),
            Short1 = BinaryPrimitives.ReadUInt16BigEndian(src[0x10..]),
            Short2 = BinaryPrimitives.ReadUInt16BigEndian(src[0x12..]),
            Reserved = BinaryPrimitives.ReadUInt32BigEndian(src[0x14..]),
        };
    }

    public Span<byte> WriteTo(Span<byte> dst)
    {
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x00..], Magic);
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x04..], TimeHigh);
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x08..], TimeLow);
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x0c..], TotalLength);
        BinaryPrimitives.WriteUInt16BigEndian(dst[0x10..], Short1);
        BinaryPrimitives.WriteUInt16BigEndian(dst[0x12..], Short2);
        BinaryPrimitives.WriteUInt32BigEndian(dst[0x14..], Reserved);
        return dst[..Size];
    }
}

/// <summary>
/// 原厂 HKR_MQ_ConnectEx 的参数块（0x18002ae80：+0 串指针 / +1 类型字节 / +0xc 端口）。
/// 原厂结构名/字段名未还原，按函数体使用点定性 —— 见 README §6.2。
/// </summary>
public struct HkrMqConnectInfo
{
    public HkrMqConnectInfo() { } // C# struct 字段初始值设定项需显式无参构造

    public string Address = string.Empty;  // *(param_2+0)：HKR_MakeAddrByString 输入串
    public byte Family = 0;                // *(undefined1 *)(param_2 + 1)
    public int Port = 0;                   // *(undefined4 *)((longlong)param_2 + 0xc)
}
