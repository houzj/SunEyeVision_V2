using System.Threading;

namespace SunEyeVision.ServerCommand;

/// <summary>
/// 原厂执行号生成形态（R1 取证，ModuleFrame.dll）：
/// - CControlDelegate::RunProcedureOnceEx（0x180043920:102）：预取 过程对象 +0xe0 当前号 +1，经出参返回
/// - CProcedure 工作线程体（0x1800dd6c0:172-177）：
///     LOCK(); piVar18 = globalProc+0xe4; iVar14 = *piVar18; *piVar18 = iVar14+1; UNLOCK();
///     *(this+0xe0) = iVar14+1;
///   → 全局计数器 +0xe4 在锁内自增，新值写回过程当前号 +0xe0（两级字段，非单一计数）
/// 形态照搬：保留"全局自增计数器"与"过程当前执行号"两级字段、锁内自增顺序。
/// </summary>
public sealed class ProcedureExecuteCount
{
    // 对应原厂全局过程对象 +0xe4（所有过程共享的递增计数器）
    private static readonly object GlobalCounterLock = new object();
    private static int _globalCounter; // 原厂 +0xe4

    // 对应原厂过程对象 +0xe0（本过程当前执行号）
    private int _currentExecuteCount; // 原厂 +0xe0

    /// <summary>本过程当前执行号（原厂过程对象 +0xe0）。</summary>
    public int CurrentExecuteCount => _currentExecuteCount;

    /// <summary>
    /// 对应原厂 CControlDelegate::RunProcedureOnceEx 预取（0x180043920:102-109）：
    /// uVar9 = *(int*)(proc + 0xe0) + 1; 经出参返回，此时尚未写回 +0xe0。
    /// </summary>
    public int PrefetchNext(out int nextCount)
    {
        nextCount = _currentExecuteCount + 1; // 原厂 :102 读 +0xe0 加 1
        return nextCount;                     // 原厂 :107-109 经出参回传
    }

    /// <summary>
    /// 对应原厂 CProcedure 工作线程体（0x1800dd6c0:172-177）：
    /// LOCK 内对全局 +0xe4 自增，解锁后把新值写回过程 +0xe0。
    /// </summary>
    public int AdvanceOnWorkerThread()
    {
        int newValue;
        lock (GlobalCounterLock) // 原厂 LOCK() / UNLOCK()
        {
            _globalCounter = _globalCounter + 1;  // 原厂 *piVar18 = *piVar18 + 1 (+0xe4)
            newValue = _globalCounter;            // 原厂 iVar14 + 1
        }
        _currentExecuteCount = newValue;          // 原厂 *(this+0xe0) = iVar14 + 1
        return newValue;
    }

    /// <summary>
    /// 对应原厂 worker :275 FUN_1800cead0(procId, executeCount) 上报结果缓存的入参准备。
    /// 真实写共享内存由 CModuleRstCache::WriteSharedMemCount 承担（阶段B迁移，未就绪前不调用）。
    /// </summary>
    public void ReportToResultCache(int procedureId)
    {
        // 原厂 :275 把 (procedureId, this->+0xe0) 交给 CModuleRstCache::WriteSharedMemCount。
        // 该函数体已取证（0x1800cead0:134 日志 "Procedure %d write execute count %d..."），
        // 但写共享内存依赖阶段B，未就绪 → 停手补证，不伪造写回。
        _ = procedureId;
        _ = _currentExecuteCount;
        throw new System.NotImplementedException(
            "CModuleRstCache::WriteSharedMemCount 待阶段B共享内存迁移后接入（停手补证，禁止伪造写回）");
    }
}
