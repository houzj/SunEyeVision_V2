using SunEyeVision.Domain.Solutions;
using SunEyeVision.Domain.Workflows;

namespace SunEyeVision.Application;

public sealed record ExecutionReadinessIssue(ScopedNodeIdentity Node, string Message);

public sealed partial class DocumentSession
{
    /// <summary>Checks declarations and bindings without starting a run or taking input ownership.</summary>
    public IReadOnlyList<ExecutionReadinessIssue> CheckWorkflowReadiness(string workflowId)
    {
        EnsureOwnerCanEdit();
        using var mutation = _owner.BeginDocumentMutation();
        lock (_gate)
        {
            EnsureOwnerCanEdit(); _preparing = true;
            try
            {
                var scope = OpenScope(workflowId);
                if (scope.Flow.IsSubroutine) throw new InvalidOperationException("暂停的子流程不能从根运行入口执行。 ");
                var graph = GraphState.Capture(scope.Flow);
                var actualVariables = Document.GlobalVariables.ToArray();
                GlobalVariable[] definitions;
                lock (GlobalVariable.ValueGate) definitions = GlobalVariable.CaptureDefinitions(actualVariables).ToArray();
                var errors = new List<ExecutionReadinessIssue>();
                foreach (var item in graph.Nodes.Where(item => item.Enabled))
                {
                    try
                    {
                        CandidateInputValidation.Validate(_documentId, workflowId, _owner.Id, ChangeRevision, graph,
                            definitions, new HashSet<string>(StringComparer.Ordinal) { item.Node.Id }, false, AdmitConfiguration);
                        var admitted = AdmitConfiguration(item.Node, item.Configuration);
                        foreach (var (_, reference) in BindingRelationCatalog.VariableReferences(admitted, executionOnly: true))
                        {
                            var variable = definitions.SingleOrDefault(value => value.Id == reference.VariableId);
                            var reason = variable?.RebindingReason ?? variable?.BindingValidationPending;
                            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
                        }
                    }
                    catch (Exception error) when (error is ArgumentException or InvalidOperationException or FormatException or OverflowException or System.Text.Json.JsonException)
                    { errors.Add(new(new(workflowId, item.Node.Id), error.Message)); }
                }
                ValidateScopeCore(scope);
                if (!graph.MatchesCurrent(scope.Flow) || actualVariables.Length != Document.GlobalVariables.Count ||
                    actualVariables.Where((variable, index) => !ReferenceEquals(variable, Document.GlobalVariables[index])).Any())
                    throw new InvalidOperationException("运行检查期间正式方案已改变。 ");
                lock (GlobalVariable.ValueGate)
                    if (!GlobalVariable.CaptureDefinitions(actualVariables).Select(VariableConfigurationSignature)
                        .SequenceEqual(definitions.Select(VariableConfigurationSignature)))
                        throw new InvalidOperationException("运行检查期间变量声明已改变。 ");
                return errors.AsReadOnly();
            }
            finally { _preparing = false; }
        }
    }

    /// <summary>
    /// 根流程"能不能运行"的唯一判定：结构问题 + 逐节点就绪问题，每条都定位到"流程:序号 节点名 原因"。
    /// 各运行入口（工具栏 / 页签 / 概览 / 连续运行）只渲染本方法的结果，不再各自写判断。
    /// </summary>
    public WorkflowRunAvailability GetWorkflowRunAvailability(string workflowId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workflowId);
        EnsureOwnerCanEdit();
        WorkflowDefinition flow;
        lock (_gate)
            flow = Document.Workflows.SingleOrDefault(item => item.Id == workflowId)
                ?? throw new InvalidOperationException("流程不存在：" + workflowId);
        var blockers = new List<WorkflowRunBlocker>();
        if (flow.IsSubroutine)
            blockers.Add(new(workflowId, flow.Name, string.Empty, -1, string.Empty, "子流程不能从根运行入口执行。"));
        else if (flow.Nodes.Count == 0)
            blockers.Add(new(workflowId, flow.Name, string.Empty, -1, string.Empty, "流程没有可执行节点。"));
        if (blockers.Count != 0) return new(workflowId, blockers.AsReadOnly());
        foreach (var issue in CheckWorkflowReadiness(workflowId))
        {
            var node = FindNode(workflowId, issue.Node.NodeId);
            blockers.Add(new(workflowId, flow.Name, issue.Node.NodeId,
                node?.GlobalIndex ?? -1, node?.DispName ?? issue.Node.NodeId, issue.Message));
        }
        return new(workflowId, blockers.AsReadOnly());
    }
}
