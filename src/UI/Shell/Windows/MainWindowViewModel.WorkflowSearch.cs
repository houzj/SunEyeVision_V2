namespace SunEyeVision.UI.Shell.Windows;

public partial class MainWindowViewModel
{
    /// <summary>
    /// 画布 Ctrl+F 与空白右键"模块搜索"的宿主入口（VM ItemsPage.cs:444-446、DiagramPage.xaml:113
    /// 均打开模块搜索）。本方案复用已有 WorkflowSearchControl，不新造搜索面。
    /// </summary>
    public event Action? WorkflowSearchRequested;

    internal void RequestWorkflowSearch() => WorkflowSearchRequested?.Invoke();

    private bool _isCommentLayerVisible;
    private bool _isCommentDrawArmed;

    /// <summary>
    /// 注释层显隐。原件 <c>ZoomArea.IsCommentShowModel</c>（<c>ZoomArea.xaml:37</c> 默认 false）
    /// 经 <c>DiagramPage.SetCommentBoxShow</c>（<c>DiagramPage.xaml.cs:250-262</c>）控制全部注释框可见性。
    /// </summary>
    public bool IsCommentLayerVisible
    {
        get => _isCommentLayerVisible;
        set
        {
            if (!SetProperty(ref _isCommentLayerVisible, value, "注释")) return;
            // 注释层关闭时绘制模式无意义，同步收起（原件绘制开关位于注释面板内，面板收起即不可见）。
            if (!value) IsCommentDrawArmed = false;
        }
    }

    /// <summary>
    /// 绘制注释框模式。原件 <c>ZoomArea.IsEditCommentModel</c>（<c>ZoomArea.xaml:39</c> 默认 false）
    /// 传给 <c>ItemsPage.IsEditCommentModel</c>，拖框达到最小尺寸后建框并自动置 false
    /// （<c>ItemsPage.cs:632-641</c>）。
    /// </summary>
    public bool IsCommentDrawArmed
    {
        get => _isCommentDrawArmed;
        set => SetProperty(ref _isCommentDrawArmed, value, "绘制");
    }
}
