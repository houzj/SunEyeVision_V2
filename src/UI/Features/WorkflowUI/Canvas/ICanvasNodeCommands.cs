namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 画布节点右键菜单的命令出口。
///
/// 原厂菜单 <c>NormalOperateMenu</c>（<c>diagramitemtemplate.xaml:801-925</c>）把每个菜单项直接绑到节点数据对象的命令上：
/// <c>DeleteItemCommand</c> / <c>CopyItemCommand</c> / <c>CopyAlgoParamItemCommand</c> /
/// <c>PasteAlgoParamItemCommand</c> / <c>RenameCommand</c> / <c>ForbiddenItemCommand</c> /
/// <c>ActivateItemCommand</c>，断开连接子菜单另绑 <c>DeleteConnectionCommand</c>。
/// 本仓不在数据投影里放业务操作，改由画布实现本接口，<see cref="CanvasNodeVisualAdapter"/> 只按原厂成员名转发。
/// </summary>
public interface ICanvasNodeCommands
{
    void DeleteNode(CanvasNodeProjection node);
    void CopyNode(CanvasNodeProjection node);
    void CopyNodeParameters(CanvasNodeProjection node);
    void PasteNodeParameters(CanvasNodeProjection node);
    void RenameNode(CanvasNodeProjection node);
    void SetNodeEnabled(CanvasNodeProjection node, bool enabled);
    void DisconnectLink(CanvasNodeProjection node, CanvasConnectionProjection connection);
}

/// <summary>
/// 「断开连接」子菜单的一项：一条指向上游来源的连线。
/// 对应原厂 <c>DisLinkTo</c>（<c>diagramitemtemplate.xaml:822</c> 的 <c>ItemsSource</c>，
/// 容器模板 <c>MenuItemDisLinkTo</c> 绑 <c>Name</c> 作为标题、<c>DeleteConnectionCommand</c> 加自身作参数）。
/// </summary>
public sealed class CanvasNodeLinkSource
{
    public CanvasNodeLinkSource(CanvasConnectionProjection connection, string name)
    {
        Connection = connection;
        Name = name;
    }

    public CanvasConnectionProjection Connection { get; }

    /// <summary>来源节点显示名，作为子菜单项标题。</summary>
    public string Name { get; }
}
