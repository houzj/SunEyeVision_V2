using System.Collections.ObjectModel;
using SunEyeVision.Application.Editing;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Application;

/// <summary>
/// 节点算法参数快照（原厂 <c>Clipboard.CopyParamInfo</c> 的等价物）。
/// 只保存来源身份与字段值，不持有拓扑、执行结果或可变集合。
/// </summary>
public sealed class NodeParameterSnapshot
{
    internal NodeParameterSnapshot(string toolType, string sourceNodeId, string displayName,
        IReadOnlyDictionary<string, ParameterSetting> fields)
    {
        ToolType = toolType; SourceNodeId = sourceNodeId; DisplayName = displayName; Fields = fields;
    }
    public string ToolType { get; }
    public string SourceNodeId { get; }
    public string DisplayName { get; }
    internal IReadOnlyDictionary<string, ParameterSetting> Fields { get; }
}

public sealed partial class DocumentSession
{
    private static Port? PortOf(AdmittedToolConfiguration configuration, string fieldId)
        => configuration.Schema.Inputs.FirstOrDefault(port => port.Id == fieldId)
           ?? configuration.SettingsSchema.Inputs.FirstOrDefault(port => port.Id == fieldId);
    /// <summary>
    /// 复制节点参数。原厂 <c>VmModule.PasteParam</c> 只在粘贴时按全名回读源模块，
    /// 这里取不可变快照，避免复制后源被改或删除导致粘贴内容漂移。
    /// </summary>
    public NodeParameterSnapshot CaptureNodeParameters(string workflowId, NodeDefinition node)
    {
        ArgumentNullException.ThrowIfNull(node);
        EnsureOwnerCanEdit();
        lock (_gate)
        {
            var scope = OpenScope(workflowId); ValidateScopeCore(scope);
            if (!scope.Flow.Nodes.Any(candidate => ReferenceEquals(candidate, node)))
                throw new InvalidOperationException("参数来源不是当前流程的实际节点。");
            // 只取"执行参数"（原厂 CopyModuleAlgParam 复制的是算法参数，不含显示配置）。
            var configuration = node.Configuration;
            var admitted = AdmitConfiguration(node, configuration);
            var fields = configuration.Fields.Capture()
                .Where(pair => admitted.IsExecutionFieldActive(pair.Key))
                .ToDictionary(
                    pair => pair.Key,
                    pair => PortOf(admitted, pair.Key) is { } port ? FieldSettings.Freeze(port, pair.Value) : pair.Value,
                    StringComparer.Ordinal);
            return new(node.ToolType, node.Id, node.DispName,
                new ReadOnlyDictionary<string, ParameterSetting>(fields));
        }
    }

    public sealed record NodeParameterPasteReceipt(int AppliedFields, int SkippedReferenceFields, DocumentChangeSet? Change);

    /// <summary>
    /// 粘贴节点参数。原厂约束见 <c>VM.Core.dll VmModule.PasteParam</c>：
    /// 源与目标必须同一模块类型（<c>StrModuleName</c> 相等）、不能粘贴给自身；
    /// 一次粘贴是一个参数历史步骤，空变更不产生历史。
    /// 差异（已入台账）：原件由服务端 <c>IMVS_CopyModuleAlgParam</c> 复制整份算法参数，
    /// 我方当前只写常量值，引用/全局变量绑定保持目标原值，避免跨节点引用失效。
    /// </summary>
    public NodeParameterPasteReceipt PasteNodeParameters(string workflowId, NodeDefinition target, NodeParameterSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(target); ArgumentNullException.ThrowIfNull(snapshot);
        EnsureOwnerCanEdit();
        lock (_gate)
        {
            var scope = OpenScope(workflowId); ValidateScopeCore(scope);
            if (!scope.Flow.Nodes.Any(candidate => ReferenceEquals(candidate, target)))
                throw new InvalidOperationException("参数目标不是当前流程的实际节点。");
            if (!string.Equals(snapshot.ToolType, target.ToolType, StringComparison.Ordinal))
                throw new InvalidOperationException("参数只能粘贴给同一工具类型的节点。");
            if (string.Equals(snapshot.SourceNodeId, target.Id, StringComparison.Ordinal))
                throw new InvalidOperationException("不能把参数粘贴给来源节点自身。");
        }
        var declared = target.Configuration.Fields.Declarations;
        var targetAdmitted = AdmitConfiguration(target, target.Configuration);
        var changes = new Dictionary<string, ParameterSetting>(StringComparer.Ordinal);
        var skipped = 0;
        foreach (var (fieldId, setting) in snapshot.Fields)
        {
            if (!declared.ContainsKey(fieldId) || !targetAdmitted.IsExecutionFieldActive(fieldId)) continue;
            switch (setting)
            {
                case ConstantSetting:
                    changes[fieldId] = setting;
                    break;
                case ReferenceSetting or VariableSetting:
                    skipped++;
                    break;
            }
        }
        if (changes.Count == 0) return new(0, skipped, null);
        var draft = Editing.Host.BeginEdit(workflowId, target.Id);
        draft.ApplyFields(changes);
        var receipt = CommitEdit(DocumentEditProposal.Prepare(Editing.Host, nodes: new[] { draft }));
        return new(changes.Count, skipped, receipt.Change);
    }
}
