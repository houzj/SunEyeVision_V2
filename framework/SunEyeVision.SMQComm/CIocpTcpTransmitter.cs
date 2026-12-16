using System.Net.Sockets;

namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CIocpTcpTransmitter（IOCP 异步 TCP 传输器），构造函数 FUN_18002b080 @0x18002b080。
/// .NET 侧用 Socket + SocketAsyncEventArgs 承载原厂 CreateIoCompletionPort / OVERLAPPED 数据，
/// 保留类名、方法名（Open/Close/SendData/RecvData）、双缓冲与锁/refcount 状态机 —— 不压平成 TcpClient。
/// </summary>
public sealed class CIocpTcpTransmitter
{
    // 原厂 DAT_18005f2b0：全局 IOCP 完成端口句柄；由 CCommFactory::InitRes 以 min(CPU,4) 建立。
    private static readonly object s_asyncIoQueue = new();
    private static bool s_queueReady;

    private object? m_hAsyncIocpQueue = null;          // 原厂 +0x38，指向全局完成端口
    private Socket? m_iConnSocketFd;                   // 原厂 +0x40，m_iConnSocketFd（SOCKET）
    private SocketAsyncEventArgs? m_pSendIocpData;     // 原厂 +0x48，send OVERLAPPED 数据块（0x60 字节）
    private SocketAsyncEventArgs? m_pRevcIocpData;     // 原厂 +0x78，recv OVERLAPPED 数据块（0x60 字节）
    private int m_bOpen;                               // 原厂 +0xac，Open 后置 1，Close 清 0
    private int m_nSendRefCount;                       // 原厂 m_pSendIocpData+0x28（LOCK/UNLOCK 保护）
    private int m_nRecvRefCount;                       // 原厂 m_pRevcIocpData+0x28
    private readonly object m_sendLock = new();        // 原厂 +0x80 CRITICAL_SECTION
    private readonly object m_recvLock = new();        // 原厂 +0x50 CRITICAL_SECTION
    private readonly CMQCommBase m_owner;              // 原厂 ctor param_2 存 +0xec（owner/模式）
    private readonly bool m_isServer;                  // 原厂 ctor param_2（FUN_18002b080）

    /// <summary>原厂 0x18002b080 FUN_18002b080（CIocpTcpTransmitter 构造）。</summary>
    public CIocpTcpTransmitter(CMQCommBase owner, bool isServer)
    {
        m_owner = owner;
        m_isServer = isServer;
        // 原厂构造函数：+0x80 缓冲 0x80、+0xc0 short 0x100、+0x1d 时间戳。
    }

    /// <summary>原厂 CCommFactory::InitRes 中 DAT_18005f2b0 = FUN_18003a000(min(CPU,4))。</summary>
    public static void EnsureAsyncIoQueue()
    {
        // .NET 的 SocketAsyncEventArgs 完成端口由运行时管理，这里仅保留全局队列的建立状态。
        s_queueReady = true;
    }

    /// <summary>
    /// 原厂 0x18002b540 CIocpTcpTransmitter::Open：
    /// 校验全局队列/socket → SetBuffSize → SO_REUSEADDR → ioctlsocket 非阻塞 →
    /// CreateIoCompletionPort 绑定 → 建 m_pSendIocpData/m_pRevcIocpData（refcount=1）→ m_bOpen=1。
    /// </summary>
    public int Open(Socket socket, bool reuseAddress)
    {
        m_hAsyncIocpQueue = s_asyncIoQueue;
        if (!s_queueReady || socket is null) return -4; // 原厂 "Open fail" → iVar3 = -4

        m_iConnSocketFd = socket;
        try
        {
            socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, reuseAddress); // HPR_SetReuseAddr
            socket.Blocking = false;                                                                       // ioctlsocket 非阻塞
        }
        catch (SocketException)
        {
            return -1; // 原厂 HPR_AsyncIO_BindIOHandleToQueueEx fail → iVar3 = -1
        }

        // 原厂 CreateIoCompletionPort(socket, m_hAsyncIocpQueue, socket, 0)：.NET 由 SocketAsyncEventArgs 完成端口实现
        m_pSendIocpData = new SocketAsyncEventArgs();
        m_pSendIocpData.Completed += (_, e) => m_owner.ProcessSendDataCB(e.UserToken); // 原厂 ProcessSendDataCB
        m_pSendIocpData.UserToken = new object();
        m_nSendRefCount = 1; // 原厂 LOCK: *(u32*)(m_pSendIocpData+0x28) = 1
        m_pSendIocpData.SetBuffer(new byte[0x80], 0, 0x80); // 原厂 ctor +0x80 默认发送缓冲

        m_pRevcIocpData = new SocketAsyncEventArgs();
        m_pRevcIocpData.Completed += (_, e) => m_owner.ProcessRecvData(e.Buffer!, e.UserToken); // 原厂 ProcessRecvData
        m_pRevcIocpData.UserToken = new object();
        m_nRecvRefCount = 1; // 原厂 LOCK: *(u32*)(m_pRevcIocpData+0x28) = 1

        m_bOpen = 1; // 原厂 *(undefined4 *)(param_1 + 0xac) = 1
        return 0;
    }

    /// <summary>
    /// 原厂 0x18002ba70 CIocpTcpTransmitter::Close：
    /// m_bOpen 清零 → 解绑 socket(+0x40=-1) → 两个 IOCP data refcount-- 删除 → 清完成端口。
    /// </summary>
    public int Close()
    {
        if (m_bOpen == 0) return 0;
        m_bOpen = 0;

        if (m_iConnSocketFd is not null)
        {
            m_iConnSocketFd.Dispose(); // 原厂 HPR_AsyncIO_UnBindIOHandleEx
            m_iConnSocketFd = null;    // 原厂 +0x40 = HPR_INVALID_SOCKET(-1)
        }

        lock (m_sendLock)
        {
            if (--m_nSendRefCount == 1) m_pSendIocpData?.Dispose(); // 原厂 refcount 归零 delete m_pSendIocpData
            m_pSendIocpData = null;
        }
        lock (m_recvLock)
        {
            if (--m_nRecvRefCount == 1) m_pRevcIocpData?.Dispose(); // 原厂 refcount 归零 delete m_pRevcIocpData
            m_pRevcIocpData = null;
        }
        m_hAsyncIocpQueue = null;
        return 0;
    }

    /// <summary>
    /// 原厂 0x18002bd90 CIocpTcpTransmitter::SendData：
    /// 锁 +0x80 → 填 IOCP data(+8 userdata, +0x18 callback, +0x10 socket, +0x58 len) →
    /// refcount++ → HPR_AsyncIO_SendToEx → refcount--。
    /// </summary>
    public int SendData(byte[] buffer, int length, object? userData, object? callback, int timeoutMs)
    {
        lock (m_sendLock)
        {
            if (m_pSendIocpData is null || m_iConnSocketFd is null) return -1;
            m_pSendIocpData.UserToken = userData;   // 原厂 +8 = param_4
            m_pSendIocpData.SetBuffer(buffer, 0, length);
            if (timeoutMs <= 0) return -1;          // 原厂 0 < param_6*1000 才发
            lock (s_asyncIoQueue) m_nSendRefCount++; // 原厂 LOCK refcount++
            try
            {
                bool pending = m_iConnSocketFd.SendAsync(m_pSendIocpData); // 原厂 HPR_AsyncIO_SendToEx
                if (!pending) m_owner.ProcessSendDataCB(userData);         // 同步完成直接走回调
                return 0;
            }
            catch (SocketException)
            {
                lock (s_asyncIoQueue) m_nSendRefCount--;                   // 原厂失败 refcount--
                return -1;
            }
        }
    }

    /// <summary>
    /// 原厂 0x18002bf60 CIocpTcpTransmitter::RecvData：
    /// 锁 +0x50 → 填 IOCP data(+8 userdata, +0x18 callback, +0x20 this) → refcount++ →
    /// HPR_AsyncIO_RecvEx → 失败 refcount--。
    /// </summary>
    public int RecvData(byte[] buffer, int length, object? userData, object? callback)
    {
        lock (m_recvLock)
        {
            if (m_pRevcIocpData is null || m_iConnSocketFd is null) return -1;
            m_pRevcIocpData.UserToken = userData;   // 原厂 +8 = param_4
            m_pRevcIocpData.SetBuffer(buffer, 0, length);
            lock (s_asyncIoQueue) m_nRecvRefCount++; // 原厂 LOCK refcount++
            try
            {
                bool pending = m_iConnSocketFd.ReceiveAsync(m_pRevcIocpData); // 原厂 HPR_AsyncIO_RecvEx
                if (!pending) m_owner.ProcessRecvData(buffer, userData);      // 同步完成直接走回调
                return 0; // 原厂成功 uVar5 = 0
            }
            catch (SocketException)
            {
                lock (s_asyncIoQueue) m_nRecvRefCount--;
                return -1; // 原厂失败 uVar5 = 0xffffffff
            }
        }
    }

    public bool IsOpen => m_bOpen != 0;
    public Socket? SocketFd => m_iConnSocketFd;
    public bool IsServer => m_isServer;
}
