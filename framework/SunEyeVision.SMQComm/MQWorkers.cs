namespace SunEyeVision.SMQComm;

/// <summary>原厂 CMQCommPairClient（mode 0），构造 FUN_18000d290 @0x18000d290，size 0x210。</summary>
public sealed class CMQCommPairClient : CMQCommBaseClient
{
    private readonly SemaphoreSlim m_reconnectSemaphore; // 原厂 ctor CreateSemaphoreA → +0x41

    public CMQCommPairClient()
    {
        m_nWorkMode = (int)MqWorkerMode.PairClient; // 原厂 *(u32*)(+0x7c) = 0
        m_reconnectSemaphore = new SemaphoreSlim(0, 0xffff);
    }

    public override int Connect(string addr, byte family, int port) => ConnectInner(addr, port); // 原厂 CMQCommPairClient::Connect
    public override int Disconnect(int flag) { m_socket?.Dispose(); m_socket = null; m_hSocketHandle = -1; return 0; } // CMQCommPairClient::Disconnect
    public int SendData(byte[] data, int len) => PackageMsgAndSendData(data, len, 0);      // CMQCommPairClient::SendData
    public int DoSendDataInList(byte[] data, int len) => SendData(data, len);            // CMQCommPairClient::DoSendDataInList
    public int ProcessReconnect() => 0; // 原厂 CMQCommPairClient::ProcessReconnect：重连时序停手补证
}

/// <summary>原厂 CMQCommPairServer（mode 1），构造 FUN_1800346f0 @0x1800346f0，size 0x238。</summary>
public sealed class CMQCommPairServer : CMQCommBaseServer
{
    public CMQCommPairServer()
    {
        m_nWorkMode = (int)MqWorkerMode.PairServer; // 原厂 *(u32*)(+0x7c) = 1
    }

    /// <summary>原厂 CMQCommPairServer::ProcessRegisterCmd（注册命令处理，函数体细节停手补证）。</summary>
    public int ProcessRegisterCmd(byte[] data) => 0;
    public override int Send(byte[] data, int len, int flag) => SendData(data, len);
    public int SendData(byte[] data, int len) => DoAsynSendDataToClientTask(0, data, len); // CMQCommPairServer::SendData
    public int ProcessConnException(long socketId) => CheckInvalidSocketInfo(socketId);    // CMQCommPairServer::ProcessConnException
}

/// <summary>原厂 CMQCommPublish（mode 2），构造 FUN_180034df0 @0x180034df0，size 0x280。</summary>
public sealed class CMQCommPublish : CMQCommBaseServer
{
    public CMQCommPublish()
    {
        m_nWorkMode = (int)MqWorkerMode.Publish; // 原厂 *(u32*)(+0x7c) = 2
    }

    /// <summary>原厂 CMQCommPublish::SendToSubAllClient：遍历订阅客户端表逐个发；主题串停手补证。</summary>
    public int SendToSubAllClient(byte[] data, int len)
    {
        int ret = 0;
        foreach (var id in m_connClientIds) ret |= DoAsynSendDataToClientTask(id, data, len);
        return ret;
    }
    private readonly List<long> m_connClientIds = new(); // 原厂 +0x46/+0x4e 两个订阅表
    public override int Send(byte[] data, int len, int flag) => SendToSubAllClient(data, len);
}

/// <summary>原厂 CMQCommSubject（mode 3），内联构造于 0x18001a320，size 0x200。</summary>
public sealed class CMQCommSubject : CMQCommBaseClient
{
    public CMQCommSubject()
    {
        m_nWorkMode = (int)MqWorkerMode.Subject; // 原厂 *(u32*)(+0x7c) = 3
    }

    /// <summary>原厂 CMQCommSubject::Subject：订阅主题串停手补证，仅保留调用链。</summary>
    public override int Subject(string topic) => RegisterToServer();
    public override int Connect(string addr, byte family, int port) => ConnectInner(addr, port); // CMQCommSubject::Connect
    public override int Disconnect(int flag) { m_socket?.Dispose(); m_socket = null; m_hSocketHandle = -1; return 0; }
    public int ProcessReconnect() => 0; // 原厂 CMQCommSubject::ProcessReconnect：时序停手补证
}

/// <summary>原厂 CMQCommResponse（mode 4），构造 FUN_180036bb0 @0x180036bb0，size 0x240。</summary>
public sealed class CMQCommResponse : CMQCommBaseServer
{
    public CMQCommResponse()
    {
        m_nWorkMode = (int)MqWorkerMode.Response; // 原厂 *(u32*)(+0x7c) = 4
    }

    public int StartListenEx(string addr) => StartListen(addr); // 原厂 CMQCommResponse::StartListen
    public int SendData(byte[] data, int len) => DoAsynSendDataToClientTask(0, data, len); // CMQCommResponse::SendData
    public override int Recv() => 0;                                   // CMQCommResponse::RecvData
    public override int RecvEx() => 0;                                 // CMQCommResponse::RecvDataEx
    public override int Send(byte[] data, int len, int flag) => SendData(data, len);
}

/// <summary>原厂 CMQCommRequire（mode 5），内联构造于 0x18001a320，size 0x230。</summary>
public sealed class CMQCommRequire : CMQCommBaseClient
{
    private readonly List<byte[]> m_tempSaveData = new(); // 原厂 +0x41 SendTempSaveData 暂存链

    public CMQCommRequire()
    {
        m_nWorkMode = (int)MqWorkerMode.Require; // 原厂 *(u32*)(+0x7c) = 5
    }

    public override int Connect(string addr, byte family, int port) => ConnectInner(addr, port); // CMQCommRequire::Connect
    public override int Disconnect(int flag) { m_socket?.Dispose(); m_socket = null; m_hSocketHandle = -1; return 0; }
    public int ProcessReconnect() => 0; // CMQCommRequire::ProcessReconnect：时序停手补证
    public int SendData(byte[] data, int len) => PackageMsgAndSendData(data, len, 0); // CMQCommRequire::SendData
    public int SendTempSaveData(byte[] data) { m_tempSaveData.Add(data); return 0; }  // CMQCommRequire::SendTempSaveData
    public override int Recv() => 0;             // CMQCommRequire::RecvData
    public override int RecvEx() => 0;           // CMQCommRequire::RecvDataEx
    public override int ProcessRecvData(byte[] data, object? ioData) => base.ProcessRecvData(data, ioData); // CMQCommRequire::ProcessRecvData
    public override int Send(byte[] data, int len, int flag) => SendData(data, len);
}
