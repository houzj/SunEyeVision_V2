using SunEyeVision.Domain.Solutions;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Runtime;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Application.Editing;
using SunEyeVision.Execution;

namespace SunEyeVision.Application;

/// <summary>One actual solution document and its editing and execution lifetime.</summary>
public sealed partial class DocumentSession : IDisposable
{
    private readonly object _gate = new();
    private readonly string _documentId;
    private readonly int _ownerThread = Environment.CurrentManagedThreadId;
    private readonly RuntimeDirectorySnapshot _directory;
    private readonly ToolExecutionOwner _owner = new();
    private readonly WorkflowExecutionEngine _executionEngine = new();
    private readonly ExecutionServer _executionServer = new();
    private readonly SolutionRuntime _solutionRuntime;
    private readonly ResultStore<DeclaredOutputSnapshot> _resultStore = new();
    private readonly Dictionary<ScopedNodeIdentity, Guid> _resultVersions = new();
    private readonly CancellationTokenRegistration _directoryRetirement;
    private readonly Dictionary<string, Func<ToolConfiguration, AdmittedToolConfiguration>> _definitions = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ExecutionNodeSnapshot> _executionSnapshotCache = new(StringComparer.Ordinal);
    private ExecutionPlan? _executionPlan;
    private long _executionPlanGeneration;
    private bool _closed, _closing, _admitting;
    public Guid EditSessionId { get; } = Guid.NewGuid();
    public Guid ResultOwnerId => _owner.Id;
    public SolutionDefinition Document { get; }
    public DocumentEditSession Editing { get; }
    internal DocumentHistoryCoordinator History { get; }
    internal RuntimeDirectorySnapshot Directory => _directory;
    internal ToolExecutionOwner ExecutionOwner => _owner;

    internal DocumentSession(SolutionDefinition document, RuntimeDirectorySnapshot directory)
    {
        Document = document ?? throw new ArgumentNullException(nameof(document));
        _directory = directory ?? throw new ArgumentNullException(nameof(directory));
        if (!directory.IsActive) throw new InvalidOperationException("方案运行目录已退役。");
        if (!document.Workflows.Any(flow => !flow.IsSubroutine))
            throw new InvalidOperationException("活动方案必须至少包含一个根流程。");
        _documentId = document.Id;
        _solutionRuntime = new SolutionRuntime(document.Id, EditSessionId);
        History = new DocumentHistoryCoordinator(EditSessionId);
        History.SetMutationLeaseProvider(_owner.BeginDocumentMutation);
        Editing = new DocumentEditSession(this);
        _directoryRetirement = directory.RetirementToken.Register(() => { lock (_gate) { _definitions.Clear(); _executionSnapshotCache.Clear(); _executionPlan = null; _resultVersions.Clear(); _executionServer.InvalidateResidentPlan(); } });
    }

    internal WorkflowScope OpenScope(string workflowId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflowId);
        lock (_gate)
        {
            EnsureOpen();
            var matches = Document.Workflows.Where(flow => flow.Id == workflowId).ToArray();
            if (matches.Length != 1) throw new InvalidOperationException("流程不属于当前方案或身份不唯一。");
            return new WorkflowScope(this, matches[0], workflowId, GetFlowGeneration(matches[0]));
        }
    }

    /// <summary>Read the actual workflow identities owned by the live document session.</summary>
    public IReadOnlyList<WorkflowDefinition> GetWorkflows()
    {
        lock (_gate)
        {
            EnsureOpen();
            if (Document.Id != _documentId || Document.Workflows.Select(flow => flow.Id).Distinct(StringComparer.Ordinal).Count() != Document.Workflows.Count)
                throw new InvalidOperationException("方案或流程身份已变化，或流程身份不唯一。");
            return Array.AsReadOnly(Document.Workflows.ToArray());
        }
    }

    /// <summary>Read the actual nodes of one live workflow; returned identities remain owned by this session.</summary>
    public IReadOnlyList<NodeDefinition> GetNodes(string workflowId)
    {
        lock (_gate)
        {
            var scope = OpenScope(workflowId);
            ValidateScopeCore(scope);
            return Array.AsReadOnly(scope.Flow.Nodes.ToArray());
        }
    }

    public IReadOnlyList<ConnectionDefinition> GetConnections(string workflowId)
    {
        lock (_gate)
        {
            var scope = OpenScope(workflowId);
            ValidateScopeCore(scope);
            return Array.AsReadOnly(scope.Flow.Connections.ToArray());
        }
    }

    /// <summary>Resolve through this session's directory and owner; null means the scoped node is absent.</summary>
    public NodeDefinition? FindNode(string workflowId, string nodeId)
    {
        lock (_gate) return FindNode(OpenScope(workflowId), nodeId)?.Node;
    }

    /// <summary>Null means the node is absent; an invalid or retired declaration is rejected.</summary>
    public ToolSchema? GetNodeSchema(string workflowId, string nodeId)
    {
        lock (_gate) return FindNode(OpenScope(workflowId), nodeId)?.Configuration.Schema;
    }

    /// <summary>Prepare a private proposal. It does not mutate the session or commit history.</summary>
    public GraphEditDraft PrepareGraphEdit(string workflowId)
    {
        lock (_gate) return CreateGraphDraft(OpenScope(workflowId));
    }

    internal GraphEditDraft CreateGraphDraft(WorkflowScope scope)
    {
        lock (_gate)
        {
            EnsureOwnerCanEdit();
            ValidateScopeCore(scope);
            return new GraphEditDraft(scope.Flow, History.Revision);
        }
    }
    internal (string[] Nodes, (string Source, string Target)[] Edges) CaptureGraphQuery(WorkflowScope scope)
    {
        lock (_gate)
        {
            ValidateScopeCore(scope);
            var nodes = scope.Flow.Nodes.Select(node => node.Id).ToArray();
            if (nodes.Distinct(StringComparer.Ordinal).Count() != nodes.Length)
                throw new InvalidOperationException("流程节点身份不唯一。");
            var edges = scope.Flow.Connections.Select(edge => (edge.SourceNodeId, edge.TargetNodeId)).ToArray();
            return (nodes, edges);
        }
    }
    internal AdmittedNodeView? FindNode(WorkflowScope scope, string nodeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
        lock (_gate)
        {
            ValidateScope(scope);
            var nodes = scope.Flow.Nodes.Where(node => node.Id == nodeId).ToArray();
            if (nodes.Length > 1) throw new InvalidOperationException("节点身份不唯一。");
            if (nodes.Length == 0) return null;
            var node = nodes[0];
            if (node.Configuration.ToolId != node.ToolType)
                throw new InvalidOperationException("节点与配置工具身份不一致。");
            var capturedConfiguration = node.Configuration;
            var capturedToolId = node.ToolType;
            var admitted = AdmitConfiguration(node, capturedConfiguration);
            ValidateScopeCore(scope);
            var current = scope.Flow.Nodes.Where(candidate => candidate.Id == nodeId).ToArray();
            if (current.Length != 1 || !ReferenceEquals(current[0], node) ||
                node.ToolType != capturedToolId || !ReferenceEquals(node.Configuration, capturedConfiguration))
                throw new InvalidOperationException("准入期间节点身份、成员或配置已变化。");
            return new AdmittedNodeView(scope, node, admitted);
        }
    }

    private AdmittedToolConfiguration AdmitConfiguration(NodeDefinition node, ToolConfiguration configuration)
    {
        EnsureOpen();
        if (!string.IsNullOrEmpty(node.SubroutineId))
            throw new InvalidOperationException("子流程拥有关系迁移暂停，不能作为普通工具静默执行。");
        if (_admitting) throw new InvalidOperationException("工具声明准入期间不能重入。");
        if (configuration.ToolId != node.ToolType) throw new InvalidOperationException("节点与配置工具身份不一致。");
        _admitting = true;
        try
        {
            if (!_definitions.TryGetValue(node.ToolType, out var factory))
            {
                factory = AdmittedToolConfiguration.CreateFactory(_directory, node.ToolType);
                _definitions.Add(node.ToolType, factory);
            }
            return factory(configuration);
        }
        finally { _admitting = false; }
    }

    // Candidate-only preflight: detaches bindings owned by removed/retargeted graph edges.
    // The authoritative node is not changed here; full reconciliation and one atomic commit follow.
    private IReadOnlyDictionary<NodeDefinition, ToolConfiguration> PrepareRemovedConnectionBindings(GraphEditDraft draft)
    {
        var replacements = new Dictionary<NodeDefinition, ToolConfiguration>(ReferenceEqualityComparer.Instance);
        foreach (var edge in draft.Workflow.Connections)
        {
            var retained = draft.Edges.Any(item => item.Edge.Id == edge.Id &&
                item.Edge.SourceNodeId == edge.SourceNodeId && item.Edge.TargetNodeId == edge.TargetNodeId &&
                item.SourcePort == edge.SourcePort && item.TargetPort == edge.TargetPort);
            if (retained) continue;
            var target = draft.Nodes.SingleOrDefault(node => node.Id == edge.TargetNodeId);
            if (target is null) continue;
            var current = replacements.GetValueOrDefault(target) ?? target.Configuration;
            var admitted = AdmitConfiguration(target, current);
            if (_admitting) throw new InvalidOperationException("工具声明准入期间不能重入。");
            ToolConfiguration? detached;
            _admitting = true;
            try { detached = ConnectionBindingPolicy.RemoveAutomaticImageBinding(admitted, edge.SourceNodeId); }
            finally { _admitting = false; }
            if (detached is not null) replacements[target] = detached;
        }
        return new System.Collections.ObjectModel.ReadOnlyDictionary<NodeDefinition, ToolConfiguration>(replacements);
    }

    // Work only on a private candidate. A new connection may supply an automatic image
    // reference; a present setting (including a broken one) must never be overwritten.
    private IReadOnlyDictionary<NodeDefinition, ToolConfiguration> PrepareConnectionBindings(GraphEditDraft draft)
    {
        var replacements = new Dictionary<NodeDefinition, ToolConfiguration>(
            PrepareRemovedConnectionBindings(draft), ReferenceEqualityComparer.Instance);
        foreach (var item in draft.Edges)
        {
            var edge = item.Edge;
            if (draft.Workflow.Connections.Any(existing => existing.Id == edge.Id)) continue;
            var source = draft.Nodes.Single(node => node.Id == edge.SourceNodeId);
            var target = draft.Nodes.Single(node => node.Id == edge.TargetNodeId);
            var sourceConfiguration = replacements.GetValueOrDefault(source) ?? source.Configuration;
            var targetConfiguration = replacements.GetValueOrDefault(target) ?? target.Configuration;
            var admittedSource = AdmitConfiguration(source, sourceConfiguration);
            var admittedTarget = AdmitConfiguration(target, targetConfiguration);
            if (_admitting) throw new InvalidOperationException("工具声明准入期间不能重入。");
            ToolConfiguration? bound;
            _admitting = true;
            try
            {
                bound = ConnectionBindingPolicy.AddAutomaticImageBinding(admittedTarget, admittedSource,
                    draft.Workflow.Id, source.Id, edge.Id);
            }
            finally { _admitting = false; }
            if (bound is not null) replacements[target] = bound;
        }
        return new System.Collections.ObjectModel.ReadOnlyDictionary<NodeDefinition, ToolConfiguration>(replacements);
    }
    internal AdmittedNodeView RequireNode(WorkflowScope scope, string nodeId) =>
        FindNode(scope, nodeId) ?? throw new InvalidOperationException("节点不存在于当前流程。");

    internal AdmittedNodeView RequireCurrent(AdmittedNodeView captured, bool executionOnly = false)
    {
        ArgumentNullException.ThrowIfNull(captured);
        lock (_gate)
        {
            ValidateScopeCore(captured.Scope);
            var current = RequireNode(captured.Scope, captured.Node.Id);
            if (!ReferenceEquals(current.Node, captured.Node) ||
                (executionOnly ? current.Configuration.ExecutionConfigurationIdentity != captured.Configuration.ExecutionConfigurationIdentity
                               : current.Configuration.ConfigurationIdentity != captured.Configuration.ConfigurationIdentity))
                throw new InvalidOperationException("节点实例或声明配置已变化，不能使用过期视图。");
            return current;
        }
    }
    internal void ValidateScope(WorkflowScope scope)
    {
        lock (_gate) ValidateScopeCore(scope);
    }

    private void ValidateScopeCore(WorkflowScope scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        EnsureOpen();
        if (!ReferenceEquals(scope.Session, this) || Document.Id != _documentId || scope.Flow.Id != scope.WorkflowId ||
            Document.Workflows.Count(flow => ReferenceEquals(flow, scope.Flow)) != 1 ||
            Document.Workflows.Count(flow => flow.Id == scope.WorkflowId) != 1 ||
            !_flowGenerations.TryGetValue(scope.Flow, out var generation) || generation != scope.Generation)
            throw new InvalidOperationException("方案或流程身份已变化，或流程已退出方案。");
    }

    private void EnsureOpen()
    {
        if (_closed || _closing || _owner.IsRetired || !_directory.IsActive)
            throw new InvalidOperationException("方案会话或运行目录已退役。");
    }

    public void Dispose()
    {
        if (Environment.CurrentManagedThreadId != _ownerThread) throw new InvalidOperationException("方案会话必须在所属线程关闭。");
        lock (_gate)
        {
            if (_closed) return;
            if (_closing || _notifying || _admitting || _preparing) throw new InvalidOperationException("方案正在关闭、通知、准入或准备事务，不能重入关闭。");
            if (_activities.Count != 0) throw new InvalidOperationException("方案后台活动尚未排空，请先停止并释放：" + string.Join("、", _activities.Values));
            _closing = true;
        }
        Exception? retireFailure = null;
        try { _owner.Retire(); }
        catch (Exception error) { retireFailure = error; }
        if (!_owner.IsRetired)
        {
            lock (_gate) _closing = false;
            throw retireFailure ?? new InvalidOperationException("运行未排空，方案保持打开。");
        }
        lock (_gate)
        {
            _closed = true;
            _closing = false;
            _definitions.Clear();
            _executionSnapshotCache.Clear();
            _executionPlan = null;
            _resultVersions.Clear();
            _executionServer.InvalidateResidentPlan();
        }
        _directoryRetirement.Dispose();
        Exception? presentationFailure = null;
        try { RetireNodeLifetimes(); } catch (Exception error) { presentationFailure = error; }
        Exception? editingFailure = null;
        try { Editing.Dispose(); editingFailure = Editing.LastReleaseError; } catch (Exception error) { editingFailure = error; }
        Exception? historyFailure = null;
        try { History.Dispose(); } catch (Exception error) { historyFailure = error; }
        Exception? runtimePublicationFailure = null;
        try { ReleaseRuntimePublications(); } catch (Exception error) { runtimePublicationFailure = error; }
        Exception? decodedResourceFailure = null;
        try { ReleaseDecodedResources(); } catch (Exception error) { decodedResourceFailure = error; }
        Exception? executionServerFailure = null;
        try { _executionServer.RetireAsync().AsTask().GetAwaiter().GetResult(); } catch (Exception error) { executionServerFailure = error; }
        try { _resultStore.Clear(); _solutionRuntime.DisposeAsync().AsTask().GetAwaiter().GetResult(); } catch (Exception error) { executionServerFailure = executionServerFailure is null ? error : new AggregateException(executionServerFailure, error); }
        var failures = new[] { retireFailure, presentationFailure, editingFailure, historyFailure, runtimePublicationFailure, decodedResourceFailure, executionServerFailure }.OfType<Exception>().ToArray();
        if (failures.Length == 1) throw failures[0];
        if (failures.Length > 1) throw new AggregateException("方案关闭时部分清理失败。", failures);
    }
}

internal sealed record WorkflowScope(DocumentSession Session, WorkflowDefinition Flow, string WorkflowId, Guid Generation);
internal sealed record AdmittedNodeView(WorkflowScope Scope, NodeDefinition Node, AdmittedToolConfiguration Configuration);












