using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CMQCommBaseClient（构造 FUN_180003070 @0x180003070：
/// 写 CMQCommBaseClient::vftable、建 CIocpTcpTransmitter 存 +0xe0、UUID、semaphore/event）。
/// </summary>
public class CMQCommBaseClient : CMQCommBase
{
    protected byte[] m_pSendBufTmp = Array.Empty<byte>(); // 原厂 +0x70
    protected int m_nSendBufLen;                         // 原厂 +0x78
    protected string m_localAddr = string.Empty;         // 原厂 +0x140（可选本地 bind）
    protected int m_nLocalPort;                          // 原厂 +0x13e
    protected int m_nLingerTime;                         // 原厂 +0x80（SO_LINGER 时秒数）
    protected Socket? m_socket;                          // +0x10 socket 句柄的托管载体

    /// <summary>原厂 CMQCommBaseClient 构造：FUN_18002b080(lVar4, isServer=false) → +0xe0。</summary>
    public CMQCommBaseClient()
    {
        m_pSendBufTmp = new byte[0x2800];
        m_nSendBufLen = m_pSendBufTmp.Length;
        m_pIocp = new CIocpTcpTransmitter(this, isServer: false); // 原厂 "create CIocpTcpTransmitter failed"
    }

    /// <summary>
    /// 原厂 0x1800052a0 CMQCommBaseClient::ConnectToServer（HKR_MQ_Connect 经 vtable +0x40 调用）：
    /// 参数校验→关旧 socket→socket(2,1,6)→SO_REUSEADDR→可选本地 bind→connect→
    /// getpeername/getsockname→SO_LINGER→SetBuffSize→CIocpTcpTransmitter::Close/Open。
    /// </summary>
    public override int Connect(string addr, byte family, int port)
    {
        if (string.IsNullOrEmpty(addr) || port == 0) return 2; // 原厂 "server addr [...] or server port[...]" → 2

        if (m_hSocketHandle != -1) // 原厂 +0x10 != 0xffffffffffffffff
        {
            m_socket?.Dispose(); // 原厂 closesocket(旧句柄)
            m_socket = null;
            m_hSocketHandle = -1;
        }

        Socket sock;
        try
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); // socket(2,1,6)
        }
        catch (SocketException)
        {
            return 7; // 原厂 "Create Socket fail" → 7
        }
        m_socket = sock;
        m_hSocketHandle = sock.Handle.ToInt64();

        try
        {
            sock.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); // HPR_SetReuseAddr(+4)
        }
        catch (SocketException)
        {
            return 7; // 原厂 "HPR_SetReuseAddr fail" → 7
        }

        if (!string.IsNullOrEmpty(m_localAddr)) // 原厂 +0x150 != 0：可选 bind 本地地址
        {
            try
            {
                sock.Bind(new IPEndPoint(IPAddress.Parse(m_localAddr), m_nLocalPort));
            }
            catch (SocketException)
            {
                return 7; // 原厂 "HPR_Bind local addr fail" → 7
            }
        }

        try
        {
            sock.Connect(addr, port); // 原厂 FUN_180038180（HPR_Connect）
        }
        catch (SocketException)
        {
            return 7; // 原厂 "connect to server [...] failed" → iVar4（HPR_Connect 返回值）
        }

        // 原厂 getpeername / getsockname + FUN_180039100 记录本地/对端地址信息
        sock.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger,
            new LingerOption(true, m_nLingerTime)); // 原厂 _local_108 = CONCAT22(+0x80, 1); setsockopt(SO_LINGER)

        m_pIocp?.Close();                       // 原厂 FUN_18002ba70(m_pIocp)
        int ret = m_pIocp?.Open(sock, true) ?? -4; // 原厂 FUN_18002b540(m_pIocp, socket)
        if (ret == 0) return 0;
        return ret; // 原厂 "Open Fail, m_cIocpTcp Open Fail"
    }

    /// <summary>原厂 vtable +0x40：HKR_MQ_Connect 传 flag=1；ConnectEx 传 info 解出的 family/port。</summary>
    public virtual int ConnectToServer(string addr, int port) => Connect(addr, 0, port);

    /// <summary>
    /// 原厂 0x180004230 CMQCommBaseClient::PackageMsgAndSendData：
    /// m_pIocp 空/句柄 -1 → 4；整包 = 载荷 + 0x18；缓冲不足另分配；
    /// FUN_180030d40 打头 → 分片循环 FUN_18002bd90 发送（超时初值 3000ms，按耗时累加）。
    /// </summary>
    public virtual int PackageMsgAndSendData(byte[] data, int len, short type)
    {
        if (m_pIocp is null || m_pIocp.IsOpen == false || m_hSocketHandle == -1) return 4; // 原厂 return 4

        byte[] sendBuf = m_pSendBufTmp;
        uint bufLen = (uint)m_nSendBufLen;
        uint total = (uint)(len + HkrMsgHeader.Size);       // uVar11 = param_3 + 0x18
        bool tempAllocated = false;
        uint chunk = Math.Min(total, bufLen);               // uVar9 = min(uVar11, +0x78)

        if (total > bufLen)
        {
            sendBuf = new byte[total];                       // 原厂 FUN_18002cc70(heap, uVar11, ...)
            tempAllocated = true;
            chunk = Math.Min(total, bufLen);
        }

        ushort seq = NextSequence();                         // 原厂 DAT_180874024 ++
        if (type == 10) m_nLastType10Seq = seq;              // 原厂 if(param_4 == 10) *(u16*)(+0x13c) = local_46

        uint timeoutMs = HkrMqConstants.SendTimeoutInitMs;   // uVar12 = 3000
        int sentTotal = 0;
        int ret = 0;
        var sw = Stopwatch.StartNew();

        while (total > 0 && timeoutMs > 0)
        {
            int thisChunk = (int)Math.Min(chunk, total);
            bool first = sentTotal == 0;
            if (first)
            {
                // 原厂 FUN_180030d40(&local_58, param_2, iVar10 = uVar9 - 0x18, _Dst)
                uint[] template = { HkrMqConstants.Magic, 0, 0, total, (uint)(ushort)type, seq, 0 };
                int ok = HkrMsgHeader.PackageMsgHead(template, data.AsSpan(0, thisChunk - HkrMsgHeader.Size),
                    type, seq, sendBuf.AsSpan(0, thisChunk));
                if (ok == 0) { ret = 10; break; }             // 原厂 "package msg failed" → iVar5 = 10
            }
            else
            {
                // 原厂 memcpy(_Dst, iVar10 + param_2, uVar9)
                data.AsSpan(sentTotal - HkrMsgHeader.Size, thisChunk).CopyTo(sendBuf);
            }

            // 原厂 FUN_18002bd90(m_pIocp, _Dst, uVar9, 0, 0, uVar12 & 0xffffffff)
            ret = m_pIocp.SendData(sendBuf, thisChunk, null, null, (int)timeoutMs);
            if (ret < 0) { ret = HkrMqConstants.SendFailed; break; } // 原厂 "Send data to server failed" → 6

            long elapsed = sw.ElapsedMilliseconds;           // 原厂 GetSystemTimeAsFileTime 差值 / 1000
            timeoutMs = timeoutMs > elapsed ? timeoutMs - (uint)elapsed : 0;
            sentTotal += thisChunk;
            total -= (uint)thisChunk;
        }

        if (tempAllocated) { /* 原厂 FUN_18002d0b0(heap, _Dst, uVar9)：释放临时发送缓冲 */ }
        return ret;
    }

    private ushort m_nLastType10Seq; // 原厂 +0x13c

    /// <summary>原厂 CMQCommBaseClient::BindPort（函数体细节停手补证）。</summary>
    public virtual int BindPort(string addr, int port)
    {
        m_localAddr = addr;
        m_nLocalPort = port;
        return 0;
    }

    /// <summary>原厂 CMQCommBaseClient::RegisterToServer（模式 3/5 注册链，细节停手补证）。</summary>
    public virtual int RegisterToServer() => 0;

    /// <summary>原厂 CMQCommBaseClient::ConnectInner（内部连接链，细节停手补证）。</summary>
    public virtual int ConnectInner(string addr, int port) => ConnectToServer(addr, port);

    /// <summary>原厂 CMQCommBaseClient::SendHeartBeat（心跳载荷，细节停手补证）。</summary>
    public virtual int SendHeartBeat() => 0;

    public virtual int RegitserHeartBeatTimer() => 0;   // 原厂拼写 Regitser
    public virtual int UnregisterHeartBeatTimer() => 0;
    public virtual int ProcessRspCmd(byte[] data) => 0;
    public virtual int ProcessConnException() => 0;
    public virtual int ProcessSocketExceptionEvent() => 0;
    public virtual int PostReconnToServerEvent() => 0;
    public virtual int UnegisterEvent() => 0;

    public override int Send(byte[] data, int len, int flag) => PackageMsgAndSendData(data, len, 0);
}
