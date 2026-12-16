namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CCommFactory 单例。实例处 DAT_18005f290；构造分配 operator_new(0x100)。
/// 导出函数全部经 FUN_18002b010() 取单例再 vtable 间接调用（R4 §1.1）。
/// </summary>
public sealed class CCommFactory
{
    private static CCommFactory? _instance;                 // DAT_18005f290
    private static readonly object s_criticalSection = new();// DAT_180874198（CRITICAL_SECTION）
    private readonly CTimerProxy _timerProxy = new();

    private int _logPathLen;      // +0x20 (std::string ::size)
    private string _logPath = string.Empty; // +0x10
    private int _logLevel;        // +0x30
    private int _logLevelCopy;    // +0x34
    private int _timerId;         // +8

    /// <summary>
    /// 原厂 0x18002b010 FUN_18002b010（单例取法，符号名未还原）：
    /// DAT_18005f290 == 0 → EnterCriticalSection → 二次判空 → operator_new(0x100) → FUN_180019b60 构造。
    /// </summary>
    public static CCommFactory FUN_18002b010()
    {
        if (_instance is null)
        {
            lock (s_criticalSection)
            {
                if (_instance is null)
                {
                    // 原厂 operator_new(0x100)；C# 托管对象即分配单元，尺寸语义见 HkrMqConstants.FactoryInstanceSize
                    _instance = new CCommFactory(); // 原厂 0x180019b60 FUN_180019b60：CCommFactory 构造
                }
            }
        }
        return _instance;
    }

    /// <summary>
    /// 原厂 0x180019b60 FUN_180019b60：写 CCommFactory::vftable，默认日志级别 2（+0x18/+0x34）。
    /// </summary>
    private CCommFactory()
    {
        _logLevel = 2;
        _logLevelCopy = 2;
    }

    /// <summary>
    /// 原厂 0x180019e80 CCommFactory::InitLog：
    /// logPath 空 → 2；已初始化(+0x20!=0) → 0；否则拼 "\hkrmq.log"、FUN_180019910 初始化日志、
    /// 级别存 +0x30 并同步 FUN_180019aa0，再回填 +0x34。
    /// </summary>
    public int InitLog(string? logPath, int defaultLogLevel)
    {
        if (string.IsNullOrEmpty(logPath)) return HkrMqConstants.InvalidArgument; // 原厂 return 2
        if (_logPathLen != 0) return 0;                                            // 原厂 return 0

        _logPath = logPath;
        _logPathLen = logPath.Length;
        string logFile = logPath + "\\hkrmq.log"; // 原厂 FUN_180006430 + "\\hkrmq.log"
        // 原厂 FUN_180019910 初始化 spdlog，成功返回 0；停手补证：日志后端函数体不在本任务范围
        _logLevel = defaultLogLevel;
        _logLevelCopy = defaultLogLevel;
        return 0;
    }

    /// <summary>
    /// 原厂 0x18001a0a0 CCommFactory::InitRes：
    /// 注册定时器事件（FUN_180029e20，回调 FUN_180019b00，间隔 500）、失败返回 10；
    /// 建 IOCP 队列 DAT_18005f2b0，线程数 min(CPU, 4)；日志 "HPR Version[0x%x]" = 0x101000c。
    /// </summary>
    public int InitRes()
    {
        _timerId = _timerProxy.Regitser(_ => { }); // 原厂 FUN_180029e20 注册定时器，回调 FUN_180019b00
        if (_timerId < 0) return 10;               // 原厂 "register timer event failed" → return 10

        CIocpTcpTransmitter.EnsureAsyncIoQueue();  // 原厂 DAT_18005f2b0 = FUN_18003a000(min(CPU,4))
        return 0;
    }

    /// <summary>
    /// 原厂 0x18001a320 CCommFactory::CreateMQWorker：
    /// switch(mode) 分配 0x210/0x238/0x280/0x200/0x240/0x230 并写 vftable + mode(+0x7c)。
    /// </summary>
    public int CreateMQWorker(MqWorkerMode mode, out CMQCommBase? worker)
    {
        worker = null;
        switch (mode)
        {
            case MqWorkerMode.PairClient: worker = new CMQCommPairClient(); break; // 0x18000d290, size 0x210
            case MqWorkerMode.PairServer: worker = new CMQCommPairServer(); break; // 0x1800346f0, size 0x238
            case MqWorkerMode.Publish:    worker = new CMQCommPublish();    break; // 0x180034df0, size 0x280
            case MqWorkerMode.Subject:    worker = new CMQCommSubject();    break; // 内联构造, size 0x200
            case MqWorkerMode.Response:   worker = new CMQCommResponse();   break; // 0x180036bb0, size 0x240
            case MqWorkerMode.Require:    worker = new CMQCommRequire();    break; // 内联构造, size 0x230
            default:
                // 原厂日志 "[%s@%d] not support worker mode[%d]" "CCommFactory::CreateMQWorker"
                return HkrMqConstants.InvalidArgument;
        }
        if (worker is null) return HkrMqConstants.OutOfMemory; // 原厂 puVar3 == 0 → 0x3
        return 0;
    }

    /// <summary>原厂 0x18001a9d0 CCommFactory::SetLogLevel（导出 HKR_MQ_UpdateLogLevel 调用）。</summary>
    public void SetLogLevel(int level)
    {
        if (_logLevel != level)
        {
            _logLevel = level;
            _logLevelCopy = _logLevel; // 原厂 +0x34 = +0x30
        }
    }

    /// <summary>原厂 0x18002af70 CCommFactory::PrintCallFini（HKR_MQ_Fini 中的日志入口）。</summary>
    public void PrintCallFini()
    {
        // 原厂只打日志 "[%s@%d] ------call PrintCallFini" "CCommFactory::PrintCallFini"
    }

    /// <summary>原厂 0x18002a170 CTimerProxy::StartRun 的工厂侧调用（HKR_MQ_Init 步骤）。</summary>
    public void StartTimer() => _timerProxy.StartRun();

    /// <summary>原厂 0x18001a220 FUN_18001a220（HKR_MQ_Fini 末步清理）。</summary>
    public void FUN_18001a220()
    {
        _timerProxy.StopRun();
    }
}
