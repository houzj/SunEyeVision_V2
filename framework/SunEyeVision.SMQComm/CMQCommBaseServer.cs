using System.Net;
using System.Net.Sockets;

namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CMQCommBaseServer（构造 FUN_180031ad0 @0x180031ad0：写 CMQCommBaseServer::vftable、
/// 建 conn 链表、3 个 semaphore、+0x1e4 计数）。服务端模式 1/2/4 的公共基类。
/// </summary>
public class CMQCommBaseServer : CMQCommBase
{
    private Socket? m_listenSocket;                       // 原厂 FUN_18002c080 返回的监听 socket
    private readonly object m_connListLock = new();
    private readonly Dictionary<long, Socket> m_connClients = new(); // 原厂 conn client info 链表

    /// <summary>原厂 CMQCommBaseServer 构造：FUN_18002e690 → vftable → 3 semaphore。</summary>
    public CMQCommBaseServer()
    {
        m_pIocp = new CIocpTcpTransmitter(this, isServer: true); // 原厂 ctor FUN_18002b080(param_2=true)
    }

    /// <summary>
    /// 原厂 0x180032010 CMQCommBaseServer::StartListen：
    /// addr 空 → 2；内部缓冲空 → 10；解析地址 → FUN_18002c080(建 socket) →
    /// FUN_180039200(FUN_180031a70, this, 0x40000) 起 accept 线程。
    /// </summary>
    public virtual int StartListen(string addr)
    {
        if (string.IsNullOrEmpty(addr)) return 2;                 // 原厂 "bind socket input addr is null" → 2
        if (m_pInterRecvBuf.Length == 0 || m_nInterRecvBufLen == 0) return 10; // 原厂 "inter send buffer" → 10

        string host = addr;
        int port = 0;
        int colon = addr.LastIndexOf(':');
        if (colon > 0)
        {
            host = addr[..colon];
            int.TryParse(addr[(colon + 1)..], out port);          // 原厂 FUN_180031260 解析 addr:port（细节停手补证）
        }

        try
        {
            var ep = new IPEndPoint(IPAddress.Parse(host), port);
            m_listenSocket = new Socket(ep.AddressFamily, SocketType.Stream, ProtocolType.Tcp); // FUN_18002c080
            m_listenSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            m_listenSocket.Bind(ep);
            m_listenSocket.Listen(0x40000);                        // 原厂 FUN_180039200 backlog 0x40000
        }
        catch (SocketException)
        {
            return 5; // 原厂 "bind socket addr err" → 5
        }

        _ = Task.Run(AcceptLoop);                                 // 原厂 FUN_180031a70 accept 线程
        return 0;
    }

    /// <summary>原厂 FUN_180031a70 accept 线程（循环体细节停手补证，仅保留接收/登记调用链）。</summary>
    private async Task AcceptLoop()
    {
        while (m_listenSocket is not null)
        {
            try
            {
                Socket client = await m_listenSocket.AcceptAsync().ConfigureAwait(false);
                AddConnClientInfo(client.Handle.ToInt64(), client); // 原厂 CMQCommBaseServer::AddConnClientInfo
            }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) { break; }
        }
    }

    /// <summary>原厂 CMQCommBaseServer::StopListen。</summary>
    public virtual int StopListen()
    {
        m_listenSocket?.Dispose(); // 原厂 +0x1d8 thread + FUN_180039380
        m_listenSocket = null;
        return 0;
    }

    /// <summary>原厂 CMQCommBaseServer::AddConnClientInfo / RemoveFromAllConnClientInfo / UpdateConnRegitserInfo。</summary>
    public virtual int AddConnClientInfo(long socketId, Socket socket)
    {
        lock (m_connListLock) m_connClients[socketId] = socket;
        return 0;
    }
    public virtual int RemoveFromAllConnClientInfo(long socketId)
    {
        lock (m_connListLock) m_connClients.Remove(socketId);
        return 0;
    }
    public virtual int UpdateConnRegitserInfo(long socketId) => 0;
    public virtual int CheckInvalidSocketInfo(long socketId) => 0;

    /// <summary>
    /// 原厂 CMQCommBaseServer::SendDataToClient / DoSendData / DoAsynSendDataToClientTask
    /// （发送链函数体在册，逐段消费停手补证；保留方法名与分发层级）。
    /// </summary>
    public virtual int SendDataToClient(long socketId, byte[] data, int len)
    {
        lock (m_connListLock)
        {
            if (!m_connClients.TryGetValue(socketId, out Socket? client)) return HkrMqConstants.InvalidHandle;
            return DoSendData(client, data, len);
        }
    }
    public virtual int DoSendData(Socket client, byte[] data, int len)
    {
        try { client.Send(data, 0, len, SocketFlags.None); return 0; }
        catch (SocketException) { return HkrMqConstants.SendFailed; }
    }
    public virtual int DoAsynSendDataToClientTask(long socketId, byte[] data, int len) => SendDataToClient(socketId, data, len);

    /// <summary>原厂 CMQCommBaseServer::RecvClientData / ProcessEvent（接收分发，细节停手补证）。</summary>
    public virtual int RecvClientData(long socketId, byte[] data) => ProcessRecvData(data, null);
    public virtual int ProcessEvent(object? e) => 0;

    public override int Send(byte[] data, int len, int flag) => HkrMqConstants.InvalidHandle;
}
