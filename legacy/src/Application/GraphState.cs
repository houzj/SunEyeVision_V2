using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Application;

/// <summary>An editing snapshot containing actual graph identities, never execution-owned resources.</summary>
internal sealed class GraphState
{
    internal sealed record NodeState(NodeDefinition Node, string Name, string DisplayName, bool Enabled,
        CanvasPoint Position, ToolConfiguration Configuration);
    internal sealed record EdgeState(ConnectionDefinition Edge, string SourceNodeId, string TargetNodeId, string SourcePort, string TargetPort,
        IReadOnlyList<CanvasPoint>? ManualPath);
    /// <summary>画布批注快照。Comment 为原件身份（撤销重放时可能已被替换，Apply 按 Name 重建）。</summary>
    internal sealed record CommentState(WorkflowComment? Comment, string Name, string Text,
        double X, double Y, double Width, double Height, int ZIndex);
    internal IReadOnlyList<NodeState> Nodes { get; }
    internal IReadOnlyList<EdgeState> Edges { get; }
    internal IReadOnlyList<CommentState> Comments { get; }
    private GraphState(IEnumerable<NodeState> nodes, IEnumerable<EdgeState> edges, IEnumerable<CommentState> comments)
    {
        Nodes = Array.AsReadOnly(nodes.ToArray());
        Edges = Array.AsReadOnly(edges.ToArray());
        Comments = Array.AsReadOnly(comments.ToArray());
    }
    internal static GraphState Empty { get; } = new(Array.Empty<NodeState>(), Array.Empty<EdgeState>(), Array.Empty<CommentState>());
    internal static GraphState Capture(WorkflowDefinition workflow) => new(
        workflow.Nodes.Select(node => new NodeState(node, node.Name, node.DispName, node.IsEnabled, node.Position, node.Configuration)),
        workflow.Connections.Select(edge => new EdgeState(edge, edge.SourceNodeId, edge.TargetNodeId, edge.SourcePort, edge.TargetPort,
            edge.ManualPathPoints is null ? null : Array.AsReadOnly(edge.ManualPathPoints.ToArray()))),
        workflow.Comments.Select(comment => new CommentState(comment, comment.Name, comment.Text,
            comment.X, comment.Y, comment.Width, comment.Height, comment.ZIndex)));

    /// <summary>批注只做字段比对：快照里的 <c>Comment</c> 实例会被 <c>Apply</c> 就地复用，不能按引用判等。</summary>
    internal static bool SameComments(IReadOnlyList<CommentState> first, IReadOnlyList<CommentState> second)
    {
        if (first.Count != second.Count) return false;
        for (var index = 0; index < first.Count; index++)
        {
            var left = first[index]; var right = second[index];
            if (left.Name != right.Name || left.Text != right.Text || left.X != right.X || left.Y != right.Y ||
                left.Width != right.Width || left.Height != right.Height || left.ZIndex != right.ZIndex) return false;
        }
        return true;
    }

    internal static GraphState FromDraft(GraphEditDraft draft, IReadOnlyDictionary<NodeDefinition, ToolConfiguration> replacements)
    {
        var paths = draft.ManualPaths;
        return new GraphState(draft.Nodes.Select(node =>
        {
            var display = draft.DisplayNames.GetValueOrDefault(node) ?? node.DispName;
            var name = draft.DisplayNames.ContainsKey(node) ? $"{node.GlobalIndex} {display}" : node.Name;
            return new NodeState(node, name, display, draft.EnabledStates.GetValueOrDefault(node, node.IsEnabled),
                draft.Positions.GetValueOrDefault(node, node.Position), replacements.GetValueOrDefault(node) ?? node.Configuration);
        }), draft.Edges.Select(item => new EdgeState(item.Edge, item.Edge.SourceNodeId, item.Edge.TargetNodeId, item.SourcePort, item.TargetPort,
            paths.TryGetValue(item.Edge, out var path) ? path : item.Edge.ManualPathPoints)), draft.Comments);
    }

    internal GraphState WithConfigurations(IReadOnlyDictionary<NodeDefinition, ToolConfiguration> replacements)
        => new(Nodes.Select(state => replacements.TryGetValue(state.Node, out var replacement)
            ? state with { Configuration = replacement } : state), Edges, Comments);

    internal GraphState WithoutCurrentValues() => new(
        Nodes.Select(state => state with { Configuration = state.Configuration.WithoutCurrentValues() }), Edges, Comments);

    // Compare edit structure rather than object identity of a configuration version:
    // a run may legitimately install new CurrentValues while the proposal is prepared.
    internal bool MatchesCurrent(WorkflowDefinition workflow)
    {
        if (Nodes.Count != workflow.Nodes.Count || Edges.Count != workflow.Connections.Count ||
            Comments.Count != workflow.Comments.Count) return false;
        for (var index = 0; index < Nodes.Count; index++)
        {
            var saved = Nodes[index]; var node = workflow.Nodes[index];
            if (!ReferenceEquals(saved.Node, node) || saved.Name != node.Name || saved.DisplayName != node.DispName ||
                saved.Enabled != node.IsEnabled || saved.Position != node.Position ||
                !SameConfiguration(saved.Configuration, node.Configuration)) return false;
        }
        for (var index = 0; index < Edges.Count; index++)
        {
            var saved = Edges[index]; var edge = workflow.Connections[index];
            if (!ReferenceEquals(saved.Edge, edge) || saved.SourceNodeId != edge.SourceNodeId ||
                saved.TargetNodeId != edge.TargetNodeId || saved.SourcePort != edge.SourcePort ||
                saved.TargetPort != edge.TargetPort || (saved.ManualPath is null) != (edge.ManualPathPoints is null) ||
                (saved.ManualPath is not null && edge.ManualPathPoints is not null &&
                 !saved.ManualPath.SequenceEqual(edge.ManualPathPoints))) return false;
        }
        for (var index = 0; index < Comments.Count; index++)
        {
            var saved = Comments[index]; var comment = workflow.Comments[index];
            // 批注按 Name 比较身份：新增时快照还没有实例，撤销重放也可能重建实例。
            if (saved.Name != comment.Name || saved.Text != comment.Text ||
                saved.X != comment.X || saved.Y != comment.Y || saved.Width != comment.Width ||
                saved.Height != comment.Height || saved.ZIndex != comment.ZIndex) return false;
        }
        return true;
    }

    internal static bool SameConfiguration(ToolConfiguration first, ToolConfiguration second)
    {
        if (ReferenceEquals(first, second)) return true;
        if (first.ToolId != second.ToolId || !first.ParameterBindingOrder.SequenceEqual(second.ParameterBindingOrder)) return false;
        static byte[] Fields(ToolConfiguration value)
        {
            using var stream = new MemoryStream();
            using (var writer = new System.Text.Json.Utf8JsonWriter(stream))
                ParameterSettingCanonical.Write(writer, value.Fields.Capture());
            return stream.ToArray();
        }
        return Fields(first).AsSpan().SequenceEqual(Fields(second));
    }

    /// <summary>Called under the session gate after full binding reconciliation. The supplied resolver
    /// retains live parameter values for history replay; editing must never replay old runtime values.</summary>
    internal void Apply(WorkflowDefinition workflow, Func<NodeDefinition, ToolConfiguration, ToolConfiguration> resolveConfiguration)
    {
        ArgumentNullException.ThrowIfNull(workflow); ArgumentNullException.ThrowIfNull(resolveConfiguration);
        var configurations = Nodes.Select(state => resolveConfiguration(state.Node, state.Configuration)).ToArray();
        for (var i = 0; i < Nodes.Count; i++)
        {
            var state = Nodes[i]; var node = state.Node;
            node.Name = state.Name; node.DispName = state.DisplayName; node.IsEnabled = state.Enabled;
            node.PositionX = state.Position.X; node.PositionY = state.Position.Y; node.Configuration = configurations[i];
        }
        foreach (var state in Edges)
        {
            state.Edge.SourceNodeId = state.SourceNodeId; state.Edge.TargetNodeId = state.TargetNodeId;
            state.Edge.SourcePort = state.SourcePort; state.Edge.TargetPort = state.TargetPort;
            state.Edge.ManualPathPoints = state.ManualPath;
        }
        workflow.MutableNodes.Clear(); workflow.MutableNodes.AddRange(Nodes.Select(state => state.Node));
        workflow.MutableConnections.Clear(); workflow.MutableConnections.AddRange(Edges.Select(state => state.Edge));
        // 批注按 Name 复用实例：历史比对依赖实例身份，每次新建会让"当前图"与快照不匹配，撤销被拒。
        // 只有新出现的批注才创建新实例（例如撤销一次删除）。
        var existingComments = workflow.Comments.ToDictionary(comment => comment.Name, StringComparer.Ordinal);
        workflow.MutableComments.Clear();
        foreach (var state in Comments)
        {
            if (existingComments.TryGetValue(state.Name, out var comment))
            {
                comment.Text = state.Text; comment.X = state.X; comment.Y = state.Y;
                comment.Width = state.Width; comment.Height = state.Height; comment.ZIndex = state.ZIndex;
            }
            else comment = new WorkflowComment(state.Name, state.Text, state.X, state.Y, state.Width, state.Height, state.ZIndex);
            workflow.MutableComments.Add(comment);
        }
    }
}
