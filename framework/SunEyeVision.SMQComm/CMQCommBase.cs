namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CMQCommBase（构造 FUN_18002e690 @0x18002e690，写 CMQCommBase::vftable）。
/// 持有 0x2800 内部缓冲、socket 句柄、收包状态机；导出函数经 vtable 槽位调到这里。
/// </summary>
public abstract class CMQCommBase
{
    protected long m_hSocketHandle = -1;         // 原厂 +0x10（SOCKET，-1 = invalid）
    protected long m_hMiscHandle = -1;           // 原厂 +0x18
    protected long m_hListenHandle = -1;         // 原厂 +0x08
    protected int m_nRecvBufLen;                 // 原厂 +0x20
    protected int m_nWorkMode;                   // 原厂 +0x7c（CreateMQWorker 写入）
    protected byte[] m_pInterRecvBuf = new byte[0x2800]; // 原厂 FUN_18002cc70(heap, 0x2800, +0xf)
    protected int m_nInterRecvBufLen;
    protected CIocpTcpTransmitter? m_pIocp;      // 原厂 +0xe0（client 构造 FUN_180003070 写入）

    /// <summary>原厂 +0x7c：CreateMQWorker 写入的 worker 模式（HKR_MQ_Close 分路读取）。</summary>
    public int WorkMode => m_nWorkMode;
    protected readonly List<byte[]> m_recvList = new(); // 原厂收包列表（slice/total 两模式）

    // ---- vtable 槽位（偏移由 18 导出的间接调用实证，README §3）----

    /// <summary>原厂 vtable +0x00（析构/Close 内调用），HKR_MQ_Close 末尾 (*param_1)(param_1,1)。</summary>
    public virtual int Dispose(int flag) => 0;

    /// <summary>原厂 vtable +0x08（HKR_MQ_Bind @0x18002ae00）。</summary>
    public virtual int Bind() => HkrMqConstants.InvalidArgument;

    /// <summary>原厂 vtable +0x10（HKR_MQ_Unbind @0x18002ae20 / HKR_MQ_Close 分路）。</summary>
    public virtual int Unbind(object? buffer) => HkrMqConstants.InvalidArgument;

    /// <summary>原厂 vtable +0x18（HKR_MQ_SetSocketOpt @0x18002ae40）。</summary>
    public virtual int SetSocketOpt() => HkrMqConstants.InvalidArgument;

    /// <summary>原厂 vtable +0x20（HKR_MQ_GetSocketOpt @0x18002ae50）。</summary>
    public virtual int GetSocketOpt() => HkrMqConstants.InvalidArgument;

    /// <summary>原厂 vtable +0x28（HKR_MQ_Send @0x18002aeb0）。</summary>
    public virtual int Send(byte[] data, int len, int flag) => HkrMqConstants.InvalidHandle;

    /// <summary>原厂 vtable +0x30（HKR_MQ_Recv @0x18002aec0）。</summary>
    public virtual int Recv() => HkrMqConstants.InvalidHandle;

    /// <summary>原厂 vtable +0x38（HKR_MQ_RecvEx @0x18002aed0）。</summary>
    public virtual int RecvEx() => HkrMqConstants.InvalidHandle;

    /// <summary>原厂 vtable +0x40（HKR_MQ_Connect/ConnectEx @0x18002ae60/ae80）。</summary>
    public virtual int Connect(string addr, byte family, int port) => HkrMqConstants.InvalidHandle;

    /// <summary>原厂 vtable +0x48（HKR_MQ_Disconnect @0x18002aea0）。</summary>
    public virtual int Disconnect(int flag) => HkrMqConstants.InvalidHandle;

    /// <summary>原厂 vtable +0x68（HKR_MQ_ReleaseMem @0x18002aee0）。</summary>
    public virtual int ReleaseMem() => HkrMqConstants.InvalidHandle;

    // ---- 基类名下方法（日志字符串/FUN_18002f210 实证）----

    /// <summary>
    /// 原厂 0x18002f210 CMQCommBase::ProcessRecvData：
    /// pIocp 空 → 0xffffffff；解头(+4/+8 时间戳、+0xc 长度、+0x12 序号)→
    /// FUN_18002f3d0 → m_nRecvBufLen(+0x20)==0 时 FUN_18002f570，否则 FUN_18002f7c0。
    /// </summary>
    public virtual int ProcessRecvData(byte[] data, object? ioData)
    {
        if (m_pIocp is null || data.Length < HkrMsgHeader.Size) return -1; // 原厂 return 0xffffffff
        HkrMsgHeader header = HkrMsgHeader.Parse(data);
        m_nRecvBufLen = 0;                       // 原厂 FUN_18002f3d0（清收包计数，细节停手补证）
        if (m_nRecvBufLen == 0)
        {
            return InterRecvDataEx(data, header); // 原厂 FUN_18002f570
        }
        return PushTotalPackageModeBufToList(data, header); // 原厂 FUN_18002f7c0
    }

    /// <summary>原厂 CMQCommBase::InterRecvDataEx（FUN_18002f570 调用点，函数体细节停手补证）。</summary>
    public virtual int InterRecvDataEx(byte[] data, HkrMsgHeader header)
    {
        int payloadLen = (int)header.TotalLength - HkrMsgHeader.Size;
        if (payloadLen < 0 || data.Length < HkrMsgHeader.Size + payloadLen) return -1;
        m_recvList.Add(data[HkrMsgHeader.Size..(HkrMsgHeader.Size + payloadLen)]);
        return 0;
    }

    /// <summary>原厂 CMQCommBase::PushTotalPackageModeBufToList（FUN_18002f7c0）。</summary>
    public virtual int PushTotalPackageModeBufToList(byte[] data, HkrMsgHeader header)
    {
        return InterRecvDataEx(data, header);
    }

    /// <summary>原厂 CMQCommBase::PushSliceModeBufToList。</summary>
    public virtual int PushSliceModeBufToList(byte[] data, int len)
    {
        m_recvList.Add(data[..len]);
        return 0;
    }

    /// <summary>原厂 CMQCommBase::RecvDataSliceMode / RecvDataNotInputBufMode：方法名保留，函数体停手补证。</summary>
    public virtual int RecvDataSliceMode() => Recv();
    public virtual int RecvDataNotInputBufMode() => Recv();

    /// <summary>原厂 CMQCommBase::CheckMaxCacheRecvData / ClearRecvedData / ReleaseRecvMem。</summary>
    public virtual int CheckMaxCacheRecvData() => 0;
    public virtual int ClearRecvedData() { m_recvList.Clear(); return 0; }
    public virtual int ReleaseRecvMem() { m_recvList.Clear(); return 0; }

    /// <summary>原厂 CMQCommBase::ProcessSendDataCB（IOCP 发送完成回调）。</summary>
    public virtual void ProcessSendDataCB(object? userData) { }

    /// <summary>原厂 CMQCommBase::Subject / Unsubject（订阅链，主题串停手补证）。</summary>
    public virtual int Subject(string topic) => HkrMqConstants.InvalidHandle;
    public virtual int Unsubject(string topic) => HkrMqConstants.InvalidHandle;

    /// <summary>原厂全局序号 DAT_180874024（PackageMsgAndSendData 的 +0x14 short）。</summary>
    protected static ushort NextSequence()
    {
        ushort seq = s_sequence;
        bool wrap = s_sequence == 0xfffe; // 原厂 bVar13 = DAT_180874024 == 0xfffe
        s_sequence++;
        if (wrap) s_sequence = 1;         // 原厂 LOCK: DAT_180874024 = 1
        return seq;
    }
    private static ushort s_sequence;
}
