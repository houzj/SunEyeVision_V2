using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Application;

public sealed partial class DocumentSession
{
    /// <summary>Create and admit one private node into this graph proposal. It becomes
    /// a document member only when the whole proposal commits successfully.</summary>
    public NodeDefinition CreateNode(GraphEditDraft draft, string toolId, CanvasPoint position)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        EnsureOwnerCanEdit();
        using var mutation = _owner.BeginDocumentMutation();
        lock (_gate)
        {
            EnsureOwnerCanEdit();
            var scope = OpenScope(draft.Workflow.Id);
            if (!ReferenceEquals(scope.Flow, draft.Workflow) || draft.OpeningHistoryRevision != History.Revision ||
                !draft.Opening.MatchesCurrent(scope.Flow)) throw new InvalidOperationException("节点创建草稿不属于当前流程或已过期。");
            _preparing = true;
            try
            {
                var definition = _directory.CreateDefinition(toolId);
                var settings = definition as IToolSettingsFields ?? throw new InvalidOperationException("工具没有正式参数声明。");
                var defaults = settings.ReadSettings(definition.CreateSettings()).CopyValues()
                    .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value), StringComparer.Ordinal);
                if (definition is IToolDisplaySettingsProvider display)
                    foreach (var pair in display.CreateDisplaySettings().CopyValues()) defaults.Add(pair.Key, new ConstantSetting(pair.Value));
                // 执行契约与设置契约是同一批字段的两份声明（原厂 Algorithm.xml / AlgorithmTab.xml）：
                // 参数端口在执行契约里以“可选输入”再出现一次，合并成节点字段身份时必须按 id 归并，
                // 显示字段独占身份（默认值按 id 并入参数默认值，重名即冲突）。
                var declarations = ToolFieldSpace.Combine(definition.Describe(), settings.SettingsSchema,
                    ResultDisplayFields.Schema(definition));
                var declaredFields = new FieldSettings(declarations, defaults);
                if (definition is IToolDynamicSettings dynamicSettings)
                {
                    var expanded = dynamicSettings.ExpandSettings(settings.SettingsSchema, declaredFields);
                    if (!string.Equals(expanded.Fingerprint, settings.SettingsSchema.Fingerprint, StringComparison.Ordinal))
                    {
                        declarations = ToolFieldSpace.Combine(definition.Describe(), expanded,
                            ResultDisplayFields.Schema(definition));
                        var dynamicDefaults = dynamicSettings.ExpandDefaults(expanded, declaredFields);
                        var merged = new Dictionary<string, ParameterSetting>(defaults, StringComparer.Ordinal);
                        foreach (var (id, value) in dynamicDefaults) merged.TryAdd(id, value);
                        declaredFields = new FieldSettings(declarations, merged);
                    }
                }
                var configuration = new ToolConfiguration(toolId, declaredFields);
                var node = new NodeDefinition(Guid.NewGuid().ToString("N"), string.Empty, toolId, configuration);
                _ = AdmitConfiguration(node, configuration);
                ValidateScopeCore(scope);
                if (draft.OpeningHistoryRevision != History.Revision || !draft.Opening.MatchesCurrent(scope.Flow))
                    throw new InvalidOperationException("工具准入期间流程已变化。");
                // 原厂节点编号为 0 基（0图像源1、1Blob分析1…）；实例序号仍从 1 开始（图像源1）。
                static int FirstFree(IEnumerable<int> allocated, int start)
                {
                    var occupied = allocated.Where(value => value >= 0).ToHashSet();
                    var candidate = start;
                    while (occupied.Contains(candidate)) candidate = checked(candidate + 1);
                    return candidate;
                }
                var otherNodes = Document.Workflows.Where(flow => !ReferenceEquals(flow, scope.Flow)).SelectMany(flow => flow.Nodes);
                var global = FirstFree(otherNodes.Concat(draft.Nodes).Select(item => item.GlobalIndex), 0);
                var local = FirstFree(draft.Nodes.Where(item => item.ToolType == toolId).Select(item => item.LocalIndex), 1);
                var displayName = (_directory.GetCatalog(toolId)?.DisplayName ?? toolId) + local;
                node.GlobalIndex = global; node.LocalIndex = local; node.DispName = displayName;
                node.Name = $"{global} {displayName}";
                node.PositionX = position.X; node.PositionY = position.Y;
                // AddNode checks the proposal's owner thread and sealed state. No mutable
                // sequence counter or second document is advanced on rejection/cancellation.
                draft.AddNode(node);
                return node;
            }
            finally { _preparing = false; }
        }
    }
}
