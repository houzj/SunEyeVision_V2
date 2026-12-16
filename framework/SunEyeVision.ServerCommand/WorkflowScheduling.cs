using System;
using System.Collections.Generic;
using System.Threading;

namespace SunEyeVision.ServerCommand;

/// <summary>
/// 原厂工作流调度三件套（形态照搬，非等价重写）。原厂位置：服务端 native ModuleFrame.dll。
///
/// 证据（R1 反编译，SHA 7e3d66eb...58ccb）：
/// - CControlDelegate::RunProcedureOnceEx (0x180043920)：
///   :102 uVar9 = *(int*)(local_68 + 0xe0) + 1 — 预取过程当前执行号+1
///   :107-109 *param_4 = uVar9 — 经出参回传
///   :148 uVar9 = FUN_1801285e0() — 进入 CUserModuleDelegate::RunProcedureById 调度
/// - CUserModuleDelegate::RunProcedureById (0x1801285e0)：
///   :197-381 遍历 procedure 链表；:243-244 跳过特殊ID 10999/100000；
///   :256 排除标志 +0xe8；:258 前置节点 FUN_1800e4370；
///   :263/:273 CProcedure::StartRun (FUN_1800dd010)；:270 静默命令字 "##RunProcedureSilently##"
/// - CProcedure::StartRun (0x1800dd010)：:87/:108 绑定 worker FUN_1800dd6c0 并启动线程
/// - worker (0x1800dd6c0)：:172-177 LOCK 内 +0xe4 自增 → 写回过程 +0xe0；:275 上报结果缓存
///
/// 本文件保留原厂类名/方法名/字段语义/调用链。模块级拓扑遍历细粒度 R1 标停手补证，
/// 未取得更深函数体前不实现，禁止自己设计调度规则。
/// </summary>

/// <summary>对应原厂 CProcedure：过程运行态对象，持有 +0xe0 当前执行号与 +0xe8 排除标志。</summary>
public sealed class CProcedure
{
    // 原厂过程对象 +0x50 = procedure ID（CUserModuleDelegate :243 读它判特殊ID）
    public int ProcedureId { get; internal set; }

    // 原厂过程对象 +0xe0 = 当前执行号（worker :177 写回）
    internal int ExecuteCountField;

    // 原厂过程对象 +0xe8 = 排除标志（RunProcedureById :256 检查，非 0 则跳过）
    internal bool Excluded;

    // 原厂全局过程对象 +0xe4 = 递增计数器（worker :172-177 LOCK 内自增，所有过程共享）
    private static int _globalCounter;
    private static readonly object CounterLock = new object();

    /// <summary>原厂 CProcedure::StartRun (0x1800dd010)：绑定并启动 worker。</summary>
    public void StartRun()
    {
        // 原厂 :87/:108 把 FUN_1800dd6c0 绑定为 CProcedure 成员回调并 _beginthreadex 启动。
        // 本仓以 Thread 对应（保留 StartRun → worker 的形态，不压平成直接调用）。
        var worker = new Thread(WorkerThread);
        worker.IsBackground = true;
        worker.Start();
    }

    /// <summary>原厂 worker FUN_1800dd6c0(:172-177)：LOCK 内 +0xe4 自增，写回本过程 +0xe0。</summary>
    private void WorkerThread()
    {
        int newValue;
        lock (CounterLock)
        {
            _globalCounter = _globalCounter + 1;
            newValue = _globalCounter;
        }
        ExecuteCountField = newValue; // 原厂 *(this+0xe0) = iVar14+1

        // 原厂 :275 FUN_1800cead0(procId, +0xe0) 上报结果缓存写共享内存；
        // 依赖阶段B，未就绪停手补证。
        // 原厂 :279 触发 "ProcessWorkFinish" 通知。
        OnProcessWorkFinish?.Invoke(this, ProcedureId, ExecuteCountField);
    }

    /// <summary>对应原厂 "ProcessWorkFinish" 通知（:279）。</summary>
    internal event Action<CProcedure, int, int> OnProcessWorkFinish;
}

/// <summary>对应原厂 CUserModuleDelegate：工作流调度（过程集合遍历/前置节点/排除）。</summary>
public sealed class CUserModuleDelegate
{
    private readonly Func<int, CProcedure> _findProcedureById;
    private readonly Func<int, int, bool> _checkPreNode; // 对应原厂 FUN_1800e4370

    public CUserModuleDelegate(Func<int, CProcedure> findProcedureById, Func<int, int, bool> checkPreNode)
    {
        _findProcedureById = findProcedureById ?? throw new ArgumentNullException(nameof(findProcedureById));
        _checkPreNode = checkPreNode ?? throw new ArgumentNullException(nameof(checkPreNode));
    }

    /// <summary>
    /// 原厂 CUserModuleDelegate::RunProcedureById (0x1801285e0)：
    /// 遍历过程集合，跳过特殊ID、排除标志、前置节点不满足者，对其余过程 StartRun。
    /// 返回成功启动的过程数（对应原厂 local_163 至少一个成功 / iVar15 成功计数）。
    /// </summary>
    public int RunProcedureById(IEnumerable<int> procedureIds, bool silent)
    {
        int successCount = 0;
        foreach (int procId in procedureIds)
        {
            // 原厂 :243-244 特殊ID跳过
            if (procId == 10999 || procId == 100000)
            {
                continue;
            }
            CProcedure proc = _findProcedureById(procId);
            if (proc == null)
            {
                continue; // 原厂 :213-219 "Procedure is null" 日志路径
            }
            // 原厂 :256 排除标志 +0xe8
            if (proc.Excluded)
            {
                continue;
            }
            // 原厂 :258 前置节点判断 FUN_1800e4370
            if (!_checkPreNode(proc.ProcedureId, procId))
            {
                continue;
            }

            // 原厂 :260-274 静默模式传 "##RunProcedureSilently##" 命令字
            string triggerCommand = silent ? "##RunProcedureSilently##" : null;
            _ = triggerCommand; // 命令字透传待模块级调度补证（R1 §四）

            proc.StartRun(); // 原厂 :263/:273 CProcedure::StartRun
            successCount++;
        }
        return successCount;
    }

    /// <summary>
    /// 供 CControlDelegate 预取执行号：按 ID 取过程对象（对应原厂 local_68 指向的过程）。
    /// 精确对象来源（:102 读的是哪一个过程对象）待补证，这里取调用方给定的 ID。
    /// </summary>
    internal bool TryGetProcedure(int procId, out CProcedure procedure)
    {
        procedure = _findProcedureById(procId);
        return procedure != null;
    }
}

/// <summary>对应原厂 CControlDelegate：流程级控制入口（执行号预取 + 调度）。</summary>
public sealed class CControlDelegate
{
    private readonly CUserModuleDelegate _userModuleDelegate;
    // 执行号预取的外部执行入口（Func<流程ID,真实执行号>）；原厂无此 seam，属本仓接入点。
    private readonly Func<uint, int> _executeCountProvider;

    public CControlDelegate(CUserModuleDelegate userModuleDelegate)
        : this(userModuleDelegate, null)
    {
    }

    /// <summary>构造期注入执行后端（本仓执行引擎 seam）。原厂无此参，属本仓接入点。</summary>
    public CControlDelegate(CUserModuleDelegate userModuleDelegate, Func<uint, int> executeCountProvider)
    {
        _userModuleDelegate = userModuleDelegate ?? throw new ArgumentNullException(nameof(userModuleDelegate));
        _executeCountProvider = executeCountProvider; // 允许为 null：无入口时按 +0xe0 语义 peek（见 RunProcedureOnceEx）
    }

    /// <summary>
    /// 原厂 CControlDelegate::RunProcedureOnceEx (0x180043920)：
    /// :102 预取 +0xe0+1 → :107-109 出参回传 → :148 进入 RunProcedureById 调度。
    /// </summary>
    public int RunProcedureOnceEx(IEnumerable<int> procedureIds, bool silent, out int nextExecuteCount)
    {
        // 原厂 :102 uVar9 = *(int*)(local_68 + 0xe0) + 1；:107-109 经出参回传；:148 再进 RunProcedureById。
        // 预取对象 = 首个非特殊 ID（原厂 :243-244 跳过 10999/100000）；精确对象来源待补证。
        int targetProcId = -1;
        if (procedureIds != null)
        {
            foreach (int id in procedureIds)
            {
                if (id == 10999 || id == 100000)
                {
                    continue;
                }
                targetProcId = id;
                break;
            }
        }

        if (_executeCountProvider != null && targetProcId >= 0)
        {
            // 真实执行号来自本仓执行引擎：SevExecutionEngine.cs:68-69
            //   executeCount = set.ExecuteCount + 1 —— 即原厂 +0xe0 当前号 +1 的预取值。
            // 同时该调用即"执行一次流程"（本方法语义 RunProcedureOnceEx）。
            int realCount = _executeCountProvider((uint)targetProcId);
            nextExecuteCount = realCount > 0 ? realCount : 0; // <=0 = 执行失败，无执行号（不伪造）
        }
        else if (targetProcId >= 0 && _userModuleDelegate.TryGetProcedure(targetProcId, out CProcedure proc))
        {
            // 回退：按原厂 +0xe0 语义从过程对象 peek（worker :177 写回 +0xe0）。精确对象来源待补证。
            nextExecuteCount = proc.ExecuteCountField + 1;
        }
        else
        {
            // 待补证：无执行后端且无过程对象，无法给出真实执行号；不伪造常量 1。
            nextExecuteCount = 0;
        }

        int started = _userModuleDelegate.RunProcedureById(procedureIds, silent); // 原厂 :148
        return started == 0 ? unchecked((int)0xE0000316) : 0; // 原厂 :98 无过程返回 0xe0000316
    }
}
