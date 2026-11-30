using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 画布节点右键菜单的命令实现。
///
/// 原厂菜单 <c>NormalOperateMenu</c>（<c>diagramitemtemplate.xaml:801-925</c>）把每个菜单项直接绑到
/// 节点数据对象的命令上；本仓不在投影里放业务操作，改由画布实现 <see cref="ICanvasNodeCommands"/>，
/// 节点适配层只按原厂成员名转发。可用性判据沿用画布既有入口（<c>CanEditCanvas</c>、
/// <c>CanPasteNodeParameters</c> 等），不另立一套规则。
/// </summary>
public partial class WorkflowCanvasControl : ICanvasNodeCommands
{
    /// <summary>节点视图加载时把这个实现注入给各自适配对象。</summary>
    internal ICanvasNodeCommands NodeCommands => this;

    public void DeleteNode(CanvasNodeProjection node)
    {
        if (!CanEditCanvas) return;
        var canvas = CurrentWorkflowTab?.DocumentCanvas;
        if (canvas is null || !canvas.Nodes.Contains(node)) return;
        var edges = canvas.Connections
            .Where(edge => edge.SourceNodeId == node.Id || edge.TargetNodeId == node.Id)
            .ToArray();
        canvas.Delete(new[] { node }, edges);
    }

    public void CopyNode(CanvasNodeProjection node)
    {
        if (!CanEditCanvas) return;
        var nodes = CurrentWorkflowTab?.DocumentCanvas?.Nodes;
        if (nodes is not null)
        {
            foreach (var current in nodes) current.IsSelected = ReferenceEquals(current, node);
        }
        _viewModel?.CopyCanvasSelection();
    }

    public void CopyNodeParameters(CanvasNodeProjection node)
    {
        if (!CanEditCanvas) return;
        _viewModel?.CopyCanvasNodeParameters(node);
    }

    public void PasteNodeParameters(CanvasNodeProjection node)
    {
        if (!CanEditCanvas || _viewModel?.CanPasteNodeParameters(node) != true) return;
        _viewModel.PasteCanvasNodeParameters(node);
    }

    public void RenameNode(CanvasNodeProjection node)
    {
        // BeginCanvasNodeRename 内部已判 CanEditCanvas 与节点归属，并置 IsEditingName；
        // 模板里的 HeadReNameTextBox 在 IsReName 变 true 时自行 Focus + SelectAll。
        BeginCanvasNodeRename(node);
    }

    public void SetNodeEnabled(CanvasNodeProjection node, bool enabled)
    {
        if (!CanEditCanvas) return;
        CurrentWorkflowTab?.DocumentCanvas?.SetEnabled(node, enabled);
    }

    public void DisconnectLink(CanvasNodeProjection node, CanvasConnectionProjection connection)
    {
        if (!CanEditCanvas) return;
        var canvas = CurrentWorkflowTab?.DocumentCanvas;
        if (canvas is null) return;
        canvas.Delete(Array.Empty<CanvasNodeProjection>(), new[] { connection });
    }

    /// <summary>
    /// 按当前连线重建「断开连接」子菜单的来源列表（原厂 <c>DisLinkTo</c>）。
    /// 菜单打开前调用，避免把连线状态复制进投影。
    /// </summary>
    internal IReadOnlyList<CanvasNodeLinkSource> BuildLinkSources(CanvasNodeProjection node)
    {
        var canvas = CurrentWorkflowTab?.DocumentCanvas;
        if (canvas is null) return Array.Empty<CanvasNodeLinkSource>();
        return canvas.Connections
            .Where(edge => edge.TargetNodeId == node.Id)
            .Select(edge => new CanvasNodeLinkSource(
                edge,
                canvas.Nodes.FirstOrDefault(candidate => candidate.Id == edge.SourceNodeId)?.DispName ?? edge.SourceNodeId))
            .ToArray();
    }
}
