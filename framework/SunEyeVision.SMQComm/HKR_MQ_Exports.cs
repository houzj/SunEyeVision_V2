namespace SunEyeVision.SMQComm;

/// <summary>
/// SMQComm.dll 的 18 个 HKR_MQ_* 扁平 C 导出（C 风格薄封装）。
/// 全部按原厂：取 CCommFactory 单例 → vtable 间接调用；句柄空返回码逐个照抄函数体。
/// Ghidra 丢失的参数签名按 scommunication 调用点（R4 §1.2）定性，标停手补证。
/// </summary>
public static class HKR_MQ_Exports
{
    /// <summary>原厂 0x18002af00 HKR_MQ_Init。</summary>
    public static int HKR_MQ_Init(string logPath, int logLevel)
    {
        var factory = CCommFactory.FUN_18002b010();              // 原厂 FUN_18002b010()
        int ret = factory.InitLog(logPath, logLevel);             // 原厂 FUN_180019e80(单例,param_1,param_2)
        if (ret != 0) return ret;
        // 原厂 FUN_180005e30() → FUN_180028980(uVar1)：定时器代理前置初始化（函数体细节停手补证）
        factory.StartTimer();                                    // 原厂 FUN_18002a170 CTimerProxy::StartRun
        ret = factory.InitRes();                                 // 原厂 FUN_18001a0a0 CCommFactory::InitRes
        // 原厂 FUN_180005ca0() → FUN_18002c900(uVar1)：末步初始化（函数体细节停手补证）
        return ret;
    }

    /// <summary>原厂 0x18002ad40 HKR_MQ_Create（单例 → FUN_18001a320 CreateMQWorker）。</summary>
    public static int HKR_MQ_Create(MqWorkerMode mode, out CMQCommBase? worker)
    {
        var factory = CCommFactory.FUN_18002b010();              // 原厂 FUN_18002b010()
        return factory.CreateMQWorker(mode, out worker);          // 原厂 FUN_18001a320
    }

    /// <summary>
    /// 原厂 0x18002ad70 HKR_MQ_Close：
    /// 空→2；模式 1/2/4（((mode-1)&amp;~3)==0 &amp;&amp; mode!=3）先 Unbind 再 Disconnect(0)；
    /// 其余只 Disconnect(0)；最后 vtable[0] 析构，返回 0。
    /// </summary>
    public static int HKR_MQ_Close(CMQCommBase? handle)
    {
        if (handle is null) return 2;
        int mode = handle.WorkMode;
        if (((mode - 1) & ~3) == 0 && mode != 3)
        {
            handle.Unbind(null);                                 // 原厂 vtable+0x10(param_1,puVar1)
            handle.Disconnect(0);                                // 原厂 vtable+0x48(param_1,0)
        }
        else
        {
            handle.Disconnect(0);                                // 原厂 vtable+0x48(param_1,0)
        }
        handle.Dispose(1);                                       // 原厂 (*(code**)*param_1)(param_1,1)
        return 0;
    }

    /// <summary>原厂 0x18002ae00 HKR_MQ_Bind（空或 param2==0 → 2；否则 vtable+8）。</summary>
    public static int HKR_MQ_Bind(CMQCommBase? handle, long param2)
    {
        if (handle is null || param2 == 0) return 2;
        return handle.Bind();
    }

    /// <summary>原厂 0x18002ae20 HKR_MQ_Unbind（空或 param2==0 → 2；否则 vtable+0x10）。</summary>
    public static int HKR_MQ_Unbind(CMQCommBase? handle, long param2)
    {
        if (handle is null || param2 == 0) return 2;
        return handle.Unbind(null);
    }

    /// <summary>原厂 0x18002ae40 HKR_MQ_SetSocketOpt（空 → 2；否则 vtable+0x18）。</summary>
    public static int HKR_MQ_SetSocketOpt(CMQCommBase? handle)
        => handle is null ? 2 : handle.SetSocketOpt();

    /// <summary>原厂 0x18002ae50 HKR_MQ_GetSocketOpt（空 → 2；否则 vtable+0x20）。</summary>
    public static int HKR_MQ_GetSocketOpt(CMQCommBase? handle)
        => handle is null ? 2 : handle.GetSocketOpt();

    /// <summary>原厂 0x18002ae60 HKR_MQ_Connect（空 → 4；否则 vtable+0x40(handle,addr,1,port)）。</summary>
    public static int HKR_MQ_Connect(CMQCommBase? handle, string addr, int port)
        => handle is null ? 4 : handle.Connect(addr, 1, port); // 原厂第三参固定 1

    /// <summary>原厂 0x18002ae80 HKR_MQ_ConnectEx（空 → 4；vtable+0x40(handle,+0串,+1类型,+0xc端口)）。</summary>
    public static int HKR_MQ_ConnectEx(CMQCommBase? handle, HkrMqConnectInfo info)
        => handle is null ? 4 : handle.Connect(info.Address, info.Family, info.Port);

    /// <summary>原厂 0x18002aea0 HKR_MQ_Disconnect（空 → 4；否则 vtable+0x48）。</summary>
    public static int HKR_MQ_Disconnect(CMQCommBase? handle)
        => handle is null ? 4 : handle.Disconnect(0);

    /// <summary>
    /// 原厂 0x18002aeb0 HKR_MQ_Send（空 → 4；否则 vtable+0x28）。
    /// 签名按 scommunication 调用点 (*DAT_18001d7e0)(句柄,data,len,0) 定性 —— 停手补证。
    /// </summary>
    public static int HKR_MQ_Send(CMQCommBase? handle, byte[] data, int len, int flag)
        => handle is null ? 4 : handle.Send(data, len, flag);

    /// <summary>原厂 0x18002aec0 HKR_MQ_Recv（空 → 4；否则 vtable+0x30）。签名停手补证。</summary>
    public static int HKR_MQ_Recv(CMQCommBase? handle)
        => handle is null ? 4 : handle.Recv();

    /// <summary>原厂 0x18002aed0 HKR_MQ_RecvEx（空 → 4；否则 vtable+0x38）。签名停手补证。</summary>
    public static int HKR_MQ_RecvEx(CMQCommBase? handle)
        => handle is null ? 4 : handle.RecvEx();

    /// <summary>原厂 0x18002aee0 HKR_MQ_ReleaseMem（空 → 4；否则 vtable+0x68）。</summary>
    public static int HKR_MQ_ReleaseMem(CMQCommBase? handle)
        => handle is null ? 4 : handle.ReleaseMem();

    /// <summary>原厂 0x18002aef0 HKR_MQ_GetStrError：固定返回 "error"。</summary>
    public static string HKR_MQ_GetStrError() => "error";

    /// <summary>
    /// 原厂 0x18002af70 HKR_MQ_Fini：
    /// PrintCallFini → FUN_180028b50 / FUN_18002a360 / FUN_18002cab0 逆序清理 → FUN_18001a220。
    /// 前三步函数体细节停手补证，保留逆序清理调用链。
    /// </summary>
    public static void HKR_MQ_Fini()
    {
        var factory = CCommFactory.FUN_18002b010();
        factory.PrintCallFini();
        factory.FUN_18001a220();
    }

    /// <summary>原厂 0x180010850 HKR_MQ_GetLastError：固定返回 0。</summary>
    public static int HKR_MQ_GetLastError() => 0;

    /// <summary>原厂 0x18002aff0 HKR_MQ_UpdateLogLevel（单例 → FUN_18001a9d0 SetLogLevel）。</summary>
    public static void HKR_MQ_UpdateLogLevel(int level)
        => CCommFactory.FUN_18002b010().SetLogLevel(level);
}
