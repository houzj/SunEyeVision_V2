namespace SunEyeVision.SMQComm;

/// <summary>
/// 原厂 CTimerProxy（定时器心跳代理）。
/// 类/方法名照原厂 vftable 与日志字符串（含原厂拼写 "Regitser"）。
/// </summary>
public sealed class CTimerProxy
{
    // 原厂 0x18002a170 StartRun：建 2 个 semaphore + _beginthreadex 心跳线程。
    // 心跳线程入口 FUN_18002a170 未逐段消费（README §6.4 停手补证）；
    // 这里仅把"两个信号量 + 线程"状态机换成 SemaphoreSlim + Task，不自造节拍算法。
    private readonly SemaphoreSlim _startSemaphore = new(0, 0xffff);
    private readonly SemaphoreSlim _stopSemaphore = new(0, 0xffff);
    private Task? _heartbeatThread;
    private volatile bool _running;
    private readonly List<(int id, Action<int> callback)> _timers = new();
    private readonly object _lock = new();
    private int _nextId;

    /// <summary>原厂 0x18002a170 CTimerProxy::StartRun。</summary>
    public int StartRun()
    {
        if (_running) return 0;
        _running = true;
        _startSemaphore.Release();
        // 原厂 _beginthreadex 心跳线程；节拍/超时细节停手补证，不自行设计。
        _heartbeatThread = Task.Run(HeartBeatThread);
        return 0;
    }

    /// <summary>原厂 CTimerProxy::StopRun（符号由 vftable/日志定性，函数体细节停手补证）。</summary>
    public int StopRun()
    {
        if (!_running) return 0;
        _running = false;
        _stopSemaphore.Release();
        return 0;
    }

    /// <summary>原厂 CTimerProxy::Regitser（保留原厂拼写）。返回 timer id。</summary>
    public int Regitser(Action<int> callback)
    {
        lock (_lock)
        {
            int id = ++_nextId;
            _timers.Add((id, callback));
            return id;
        }
    }

    /// <summary>原厂 CTimerProxy::Unregister。</summary>
    public int Unregister(int timerId)
    {
        lock (_lock)
        {
            return _timers.RemoveAll(t => t.id == timerId) == 0 ? -1 : 0;
        }
    }

    private void HeartBeatThread()
    {
        while (_running)
        {
            if (_stopSemaphore.Wait(0)) break;
            // 原厂节拍间隔/优先级未取证，禁止自造 —— 仅驱动已注册定时器的回调链，
            // 保持"注册→回调→注销"调用链形态，不做新调度设计。
            (int id, Action<int> callback)[] snapshot;
            lock (_lock) snapshot = _timers.ToArray();
            foreach (var (id, callback) in snapshot) callback(id);
            Thread.Sleep(1); // 让出时间片；原厂节拍细节停手补证
        }
    }
}
