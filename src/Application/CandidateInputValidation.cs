using SunEyeVision.Domain.Solutions;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Execution;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Runtime;

namespace SunEyeVision.Application;

/// <summary>Validates participant references against a frozen candidate, not stale published results.</summary>
internal static class CandidateInputValidation
{
    internal static void Validate(string solutionId, string workflowId, Guid ownerId, long revision,
        GraphState graph, IReadOnlyList<GlobalVariable> variables, IReadOnlySet<string> participants,
        bool validateAll, Func<NodeDefinition, ToolConfiguration, AdmittedToolConfiguration> admit, bool requireExecutionInputs = true)
    {
        var configs = graph.Nodes.ToDictionary(item => item.Node.Id, item => admit(item.Node, item.Configuration), StringComparer.Ordinal);
        var sources = configs.Select(pair => new BindingSource(new(workflowId, pair.Key), Guid.Empty, pair.Value.Schema, 0)).ToArray();
        var variablePorts = new Dictionary<string, Port>(StringComparer.Ordinal);
        var variableSources = new List<BindingVariableSource>();
        foreach (var variable in variables)
        {
            if (!VariableValueDeclarations.TryGetConsumerPort(variable.Type, out var port)) continue;
            variablePorts.Add(variable.Id, port);
            var producer = variable.ProducerBinding?.SourceReference;
            variableSources.Add(new BindingVariableSource(new VariableReference(solutionId, variable.Id, port.Type, storage: port.Storage),
                producer is not null && !string.IsNullOrWhiteSpace(producer.ScopeId)
                    ? new BindingNodeId(producer.ScopeId, producer.NodeId) : null));
        }
        foreach (var item in graph.Nodes)
        {
            if (!validateAll && !participants.Contains(item.Node.Id)) continue;
            var configuration = configs[item.Node.Id];
            var diagnostic = (requireExecutionInputs ? configuration.ValidateForExecution() : configuration.ValidateForEditing()).FirstOrDefault();
            if (diagnostic is not null) throw new InvalidOperationException(diagnostic.Message);
            var scope = new BindingScopeSnapshot(new(workflowId, item.Node.Id), ownerId, revision,
                sources, sources.Select(source => source.Node),
                Array.Empty<KeyValuePair<BindingNodeId, IReadOnlyList<BindingNodeId>>>(), variableSources);
            var qualification = new ManualReferenceQualification(workflowId, graph, item.Node.Id, admit);
            foreach (var (fieldId, setting) in configuration.Configuration.Fields.Capture())
            {
                // 同一个参数 id 会同时出现在执行契约（参数的可选副本，ManifestCompiler.ExecutionSchema:207-214）
                // 与设置契约里，因此不能按 id 取 Single；按“最具体的声明”取：
                // 设置契约（参数行实际编辑的那份）→ 显示契约 → 执行契约（输入端口）。
                var target = configuration.SettingsSchema.Inputs.FirstOrDefault(port => port.Id == fieldId)
                    ?? configuration.DisplaySchema.Inputs.FirstOrDefault(port => port.Id == fieldId)
                    ?? configuration.Schema.Inputs.FirstOrDefault(port => port.Id == fieldId)
                    ?? throw new InvalidOperationException("字段未出现在任何声明中：" + fieldId);
                var behavior = configuration.ReferenceBehaviors.GetValueOrDefault(fieldId, ParameterReferenceBehavior.StrictExactlyOne);
                var numericParameter = configuration.SettingsSchema.Inputs.Any(port => port.Id == fieldId &&
                    port.Type.Shape == ValueShape.Scalar && port.Type.Scalar is ScalarKind.Int64 or ScalarKind.Float64);
                var qualified = numericParameter ? scope.WithReferenceQualification(qualification.Validate) : scope;
                if (setting is VariableSetting variable)
                {
                    _ = VariableBindingCompiler.Compile(variable, target, solutionId, variablePorts, qualified, behavior);
                }
                else if (setting is ReferenceSetting reference &&
                    (configuration.IsExecutionFieldActive(fieldId) || BindingRelationCatalog.IndexVariables(reference.Reference.Selection).Any()))
                {
                    if (ReferenceOwnershipError(reference) is { } error)
                        throw new InvalidOperationException(error);
                    var compiled = new ParameterBindingService().CompileBinding(reference.Reference, target, qualified, reference.Conversion, behavior);
                    if (compiled.Compatibility is BindingCompatibility.Incompatible or BindingCompatibility.Unresolved)
                        throw new InvalidOperationException(compiled.Diagnostic?.Message ?? "字段引用未就绪。");
                }
            }
        }
    }

    /// <summary>
    /// 引用只按"来源节点 + 端口"成立：原厂没有"连线 id"这种绑定真值（删除连线走 IO 退订，
    /// VmProcedure.cs:846-856 的 Subscribe(...,IfDelete:true)），因此不再校验连线归属。
    /// RebindingReason 暂保留：它目前仍由全局变量生产端变化写入（变量线延后）。
    /// </summary>
    private static string? ReferenceOwnershipError(ReferenceSetting setting)
        => string.IsNullOrEmpty(setting.RebindingReason) ? null : setting.RebindingReason;
}
