using System;
using System.Collections.Generic;
using System.Threading;

namespace SunEyeVision.Plugin.Runtime;

/// <summary>方案/节点的运行准入Owner；退役与受控发布共享同一临界区。</summary>
public sealed class ToolExecutionOwner
{
    private bool _hasEverStarted;
    public bool HasEverStarted { get { lock(_gate)return _hasEverStarted; } }
    /// <summary>Read-only document lifetime state; querying does not create execution admission.</summary>
    public bool IsRetired => Volatile.Read(ref _retired);
    private readonly object _gate = new();
    private readonly Dictionary<string, Guid> _domains = new(StringComparer.Ordinal);
    private sealed class ScopeAdmissions(Guid root)
    {
        internal Guid Root = root;
        internal readonly Dictionary<Guid, Guid> Requests = new();
    }
    private readonly Dictionary<string, ScopeAdmissions> _latest = new(StringComparer.Ordinal);
    private Guid _activeRoot;
    private bool _retired;
    private long _executeCount;
    private int _activeRuns;
    private bool _documentMutation;
    private int _documentMutationThread, _documentMutationDepth;
    public int ActiveRuns { get { lock (_gate) return _activeRuns; } }
    public Guid Id { get; } = Guid.NewGuid();
    public event Action<string>? DomainRetired;

    /// <summary>Called only by the host's active root session, never by a late node admission.</summary>
    public void ActivateRoot(Guid rootRunId)
    {
        if(rootRunId==Guid.Empty)throw new ArgumentException("A root session identity is required.",nameof(rootRunId));
        lock(_gate)
        {
            if(_retired)throw new InvalidOperationException("运行Owner已退役。");
            if (_documentMutation) throw new InvalidOperationException("方案正在提交编辑，不能开始根运行。");
            if(_activeRoot!=Guid.Empty)throw new InvalidOperationException("A root session is already active.");
            if(_activeRuns!=0)throw new InvalidOperationException("Existing executions must drain before activating a root session.");
            _activeRoot=rootRunId;
            _latest.Clear();
        }
    }
    public void CompleteRoot(Guid rootRunId)
    {
        lock(_gate)
        {
            if(_activeRoot!=rootRunId)return;
            if(_activeRuns!=0)throw new InvalidOperationException("Root execution has not drained.");
            _activeRoot=Guid.Empty;
        }
    }

    /// <summary>原厂以流程执行计数作为结果/历史/渲染的时间线；每次执行前由宿主分配一次。</summary>
    public long NextExecuteCount() { lock (_gate) return ++_executeCount; }

    public ToolExecutionIdentity Begin(string nodeId, Guid runId, string contractIdentity,
        CancellationToken cancellationToken = default, Func<bool>? admission = null, Guid rootRunId = default,
        long executeCount = 0)
    {
        lock (_gate)
        {
            if (_retired) throw new InvalidOperationException("运行Owner已退役。");
            if (_documentMutation) throw new InvalidOperationException("方案正在提交编辑，不能开始运行。");
            var root=rootRunId==Guid.Empty?runId:rootRunId;
            if((rootRunId!=Guid.Empty && _activeRoot!=root) || (rootRunId==Guid.Empty && _activeRoot!=Guid.Empty))
                throw new InvalidOperationException("Node admission does not belong to the host's active root session.");
            _hasEverStarted=true;
            if (!_domains.TryGetValue(nodeId, out var generation)) _domains[nodeId] = generation = Guid.NewGuid();
            var requestId = Guid.NewGuid();
            if(!_latest.TryGetValue(nodeId,out var admitted) || admitted.Root!=root)
                _latest[nodeId]=admitted=new ScopeAdmissions(root);
            admitted.Requests[runId]=requestId;
            return new ToolExecutionIdentity(this, nodeId, generation, runId, requestId, contractIdentity, cancellationToken, admission, rootRunId, executeCount);
        }
    }

    internal bool Publish(ToolExecutionIdentity identity, Action? publish, bool callback = false)
    {
        lock (_gate)
        {
            bool Current() => !_retired && !_documentMutation && (!callback || identity.CallbacksOpen) && !identity.CancellationToken.IsCancellationRequested &&
                _domains.TryGetValue(identity.NodeId, out var generation) && generation == identity.NodeGeneration &&
                _latest.TryGetValue(identity.NodeId, out var admitted) && admitted.Root == identity.RootRunId &&
                admitted.Requests.TryGetValue(identity.RunId, out var request) && request == identity.RequestId;
            // Admission can synchronously reenter and retire, replace or cancel this identity.
            // Never publish under a verdict obtained before that callback completed.
            if (!Current() || identity.Admission?.Invoke() == false || !Current()) return false;
            publish?.Invoke();
            return true;
        }
    }
    internal bool IsDomainCurrent(ToolExecutionIdentity identity)
    {
        lock (_gate)
            return !_retired && _domains.TryGetValue(identity.NodeId, out var generation)
                && generation == identity.NodeGeneration;
    }
    internal void CompleteCallbacks(ToolExecutionIdentity identity)
    {
        lock (_gate) identity.CloseCallbacks();
    }
    internal void RefineContract(ToolExecutionIdentity identity, string contractIdentity)
    {
        lock (_gate)
        {
            if (!Publish(identity, null)) throw new InvalidOperationException("运行身份已失效，不能修改合同元数据。");
            identity.SetContractIdentity(contractIdentity);
        }
    }

    public IDisposable EnterRun(ToolExecutionIdentity identity)
    {
        lock (_gate)
        {
            if (_documentMutation || !identity.CallbacksOpen || !Publish(identity, null) || _documentMutation || !identity.TryStartExecution())
                throw new InvalidOperationException("运行身份已失效、已执行或回调已关闭。");
            _activeRuns++;
            return new RunLease(this);
        }
    }
    private sealed class RunLease(ToolExecutionOwner owner) : IDisposable
    {
        private ToolExecutionOwner? _owner = owner;
        public void Dispose()
        {
            var current = Interlocked.Exchange(ref _owner, null);
            if (current != null) lock (current._gate) current._activeRuns--;
        }
    }

    /// <summary>Excludes real root/node admission for one application-owned edit transaction.</summary>
    internal IDisposable BeginDocumentMutation()
    {
        lock (_gate)
        {
            var thread = Environment.CurrentManagedThreadId;
            if (_retired || (_documentMutation && _documentMutationThread != thread) || _activeRoot != Guid.Empty || _activeRuns != 0)
                throw new InvalidOperationException("方案运行、退役或其他编辑尚未结束，不能修改方案。");
            _documentMutation = true;
            _documentMutationThread = thread;
            _documentMutationDepth++;
            return new DocumentMutationLease(this, thread);
        }
    }
    private sealed class DocumentMutationLease(ToolExecutionOwner owner, int thread) : IDisposable
    {
        private ToolExecutionOwner? _owner = owner;
        public void Dispose()
        {
            if (Environment.CurrentManagedThreadId != thread)
                throw new InvalidOperationException("方案编辑租约必须由取得它的线程释放。");
            var current = Interlocked.Exchange(ref _owner, null);
            if (current is not null) lock (current._gate)
                if (--current._documentMutationDepth == 0)
                { current._documentMutation = false; current._documentMutationThread = 0; }
        }
    }

    public void RetireNode(string nodeId)
    {
        string? domain = null;
        lock (_gate)
            if (_domains.Remove(nodeId, out var generation))
            { _latest.Remove(nodeId); domain = Domain(nodeId, generation); }
        if (domain != null)
        {
            var errors=new List<Exception>();NotifyRetired(domain,errors);
            if(errors.Count>0)throw new AggregateException("节点域退役通知失败，所有订阅者均已尝试清理。",errors);
        }
    }

    public void Retire()
    {
        List<string> domains = new();
        lock (_gate)
        {
            if (_retired) return;
            if (_documentMutation) throw new InvalidOperationException("方案正在提交编辑，不能退役。");
            if (_activeRuns != 0 || _activeRoot != Guid.Empty) throw new InvalidOperationException("流程或脚本仍在运行或清理，方案保持打开；请停止并等待排空。");
            _retired = true;
            foreach (var domain in _domains) domains.Add(Domain(domain.Key, domain.Value));
            _domains.Clear(); _latest.Clear();
        }
        var errors=new List<Exception>();
        foreach (var domain in domains)NotifyRetired(domain,errors);
        if(errors.Count>0)throw new AggregateException("运行域退役通知失败，所有域均已尝试清理。",errors);
    }
    private void NotifyRetired(string domain,List<Exception> errors)
    {
        foreach(var callback in DomainRetired?.GetInvocationList()??Array.Empty<Delegate>())
            try{((Action<string>)callback)(domain);}catch(Exception error){errors.Add(error);}
    }
    internal string Domain(string nodeId, Guid generation) => $"{Id:N}/{nodeId}/{generation:N}";
}

public sealed class ToolExecutionIdentity
{
    private sealed class AttemptState(string contractIdentity, long executeCount)
    {
        internal string ContractIdentity = contractIdentity;
        internal readonly long ExecuteCount = executeCount;
        internal bool CallbacksOpen = true;
        internal bool ExecutionStarted;
        internal int ResultCaptured;
    }
    private readonly AttemptState _attempt;
    internal ToolExecutionIdentity(ToolExecutionOwner owner, string nodeId, Guid generation, Guid runId, Guid requestId,
        string contractIdentity, CancellationToken cancellationToken, Func<bool>? admission, Guid rootRunId = default,
        long executeCount = 0)
        : this(owner,nodeId,generation,runId,requestId,cancellationToken,admission,rootRunId,new AttemptState(contractIdentity, executeCount)) { }
    private ToolExecutionIdentity(ToolExecutionOwner owner, string nodeId, Guid generation, Guid runId, Guid requestId,
        CancellationToken cancellationToken, Func<bool>? admission, Guid rootRunId, AttemptState attempt)
    { Owner = owner; NodeId = nodeId; NodeGeneration = generation; RunId = runId; RootRunId = rootRunId == Guid.Empty ? runId : rootRunId; RequestId = requestId; CancellationToken = cancellationToken; Admission = admission; _attempt=attempt; }
    public ToolExecutionOwner Owner { get; }
    public string NodeId { get; }
    public Guid NodeGeneration { get; }
    public Guid RunId { get; }
    public Guid RootRunId { get; }
    public Guid RequestId { get; }
    /// <summary>原厂 ExecuteCount：同一方案内单调递增，结果/历史/渲染共用这条时间线。</summary>
    public long ExecuteCount => _attempt.ExecuteCount;
    public string ContractIdentity => Volatile.Read(ref _attempt.ContractIdentity);
    public CancellationToken CancellationToken { get; }
    internal Func<bool>? Admission { get; }
    internal bool CallbacksOpen => _attempt.CallbacksOpen;
    public bool HasStartedExecution => _attempt.ExecutionStarted;
    internal bool TryStartExecution()
    { if(_attempt.ExecutionStarted)return false;_attempt.ExecutionStarted=true;return true; }
    internal void CloseCallbacks() => _attempt.CallbacksOpen=false;
    internal void SetContractIdentity(string value) => Volatile.Write(ref _attempt.ContractIdentity,value);
    public string Domain => Owner.Domain(NodeId, NodeGeneration);
    public bool IsCurrent => Owner.Publish(this, null);
    /// <summary>Whether the captured node generation still exists, independent of later runs.</summary>
    public bool IsDomainCurrent => Owner.IsDomainCurrent(this);
    internal bool TryCaptureResult()
    {
        var captured=false;
        return Owner.Publish(this,()=>captured=Interlocked.CompareExchange(ref _attempt.ResultCaptured,1,0)==0)&&captured;
    }
    public bool TryPublish(Action publish) => Owner.Publish(this, publish);
    public bool TryInvokeCallback(Action callback) => Owner.Publish(this, callback, callback: true);
    public void CompleteCallbacks() => Owner.CompleteCallbacks(this);
    public ToolExecutionIdentity WithContractIdentity(string contractIdentity)
    {
        Owner.RefineContract(this,contractIdentity);
        return new(Owner, NodeId, NodeGeneration, RunId, RequestId, CancellationToken, Admission, RootRunId, _attempt);
    }
    /// <summary>Project the existing admission identity without parsing the composite SDK node key or minting another request.</summary>
    public SunEyeVision.Plugin.Contracts.RunIdentity ToInvocationIdentity(string localNodeId)
    {
        if (string.IsNullOrWhiteSpace(localNodeId)) throw new ArgumentException("A scope-local node identity is required.", nameof(localNodeId));
        return new(Owner.Id, RootRunId, RunId, localNodeId, RequestId, ExecuteCount);
    }
}
