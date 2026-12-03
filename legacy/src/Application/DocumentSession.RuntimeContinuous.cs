using SunEyeVision.Domain.Workflows;
using SunEyeVision.Execution;

namespace SunEyeVision.Application;

public sealed partial class DocumentSession
{
    private DocumentContinuousRun? _continuousRun;

    /// <summary>
    /// 本方案当前的连续运行。原厂把连续开关放在方案对象上
    /// （<c>TitleMenueItemData.cs:1484-1512</c> 的 <c>((IVMRun)VmSolution.Instance).ContinuousRunEnable</c>），
    /// 因此"是否已在连续运行"也由方案回答，而不是由某个宿主窗口各自记录。
    /// </summary>
    public DocumentContinuousRun? CurrentContinuousRun => _continuousRun;

    /// <summary>连续运行完成后归零；只清自己，避免迟到的通知清掉后继实例。</summary>
    internal void ReleaseContinuousRun(DocumentContinuousRun run)
    {
        if (ReferenceEquals(_continuousRun, run)) _continuousRun = null;
    }

    /// <summary>Reserve a root and capture the first round on the real owner thread.</summary>
    public DocumentContinuousRun CaptureContinuousRun(IReadOnlyList<string> workflowIds,
        IHostInputFactory? hostFactory = null, Action<Action>? ownerPost = null)
    {
        EnsureOwnerCanEdit(); ArgumentNullException.ThrowIfNull(workflowIds);
        // 同一方案只允许一份连续运行：原厂全局连续启动时会把流程级开关清掉
        // （VmProcedure.cs:747-760 UpdateGlobalRunStatus），不允许两处并行接管同一方案。
        if (_continuousRun is { } active && active.State.Phase is not ContinuousPhase.Completed)
            throw new InvalidOperationException("同一方案已在连续运行，不能再次启动。");
        var selected = workflowIds.ToArray();
        var context = SynchronizationContext.Current;
        var post = ownerPost ?? (context is not null ? action => context.Post(_ => action(), null) :
            throw new InvalidOperationException("没有所属线程同步上下文；中立宿主必须提供所属线程投递器。"));
        var reservation = new ExecutionRunBatch(_owner,_directory);
        DocumentRunBatch? first = null;
        try
        {
            first = CaptureRunBatchCore(selected,null,null,hostFactory,reservation);
            var flows = GetWorkflows();
            var settings = selected.ToDictionary(id => id,
                id => flows.Single(flow => flow.Id == id && !flow.IsSubroutine).WorkspaceSettings, StringComparer.Ordinal);
            var run = new DocumentContinuousRun(this,reservation,first,settings,hostFactory,post);
            _continuousRun = run;
            return run;
        }
        catch(Exception failure)
        {
            var errors=new List<Exception> {failure};
            if(first is not null)try{first.Dispose();}catch(Exception error){errors.Add(error);}
            try{reservation.Dispose();}catch(Exception error){errors.Add(error);}
            if(errors.Count>1)throw new AggregateException("连续运行准备及释放失败。",errors);
            throw;
        }
    }
    internal DocumentRunBatch CaptureContinuousRound(IReadOnlyList<string> workflowIds,
        IHostInputFactory? hostFactory, ExecutionRunBatch reservation)
        => CaptureRunBatchCore(workflowIds,null,null,hostFactory,reservation);
}
