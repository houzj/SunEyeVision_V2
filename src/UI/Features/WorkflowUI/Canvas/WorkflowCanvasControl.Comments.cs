using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using WpfCanvas = System.Windows.Controls.Canvas;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 画布注释交互。原件：<c>CommentBox</c>（拖动移动、双击编辑、八向缩放、右键置顶/置底/删除、
/// <c>Delete</c> 键删除）+ <c>CommentSetting</c>（绘制/置顶/置底/清空）。字段与默认文案见
/// <c>CommentBox.cs:84-88/368-380</c>、<c>commentboxstyle.xaml:58-95</c>、
/// <c>VmCommentDecorator.cs:96-110</c>。所有修改都提交到方案会话，投影只读。
/// </summary>
public partial class WorkflowCanvasControl
{
    /// <summary>原件 CommentBox.cs:84-85：MinHeight/MinWidth = 20。</summary>
    private const double CommentMinimumSize = 20;

    private CanvasCommentProjection? _commentDrag;
    private Point _commentDragStart;
    private FrameworkElement? _commentDragElement;
    private TranslateTransform? _commentDragOffset;

    private CommentResizeSession? _commentResize;
    private CanvasCommentProjection? _focusedComment;
    private bool _isCommentDrawing;

    /// <summary>原件 ItemsPage.cs:632-641：批注模式下拖框建框，宽高需达 20×20。</summary>
    private void BeginCommentDraw(Point start)
    {
        _isCommentDrawing = true; _boxSelectStart = start;
        SelectionBox?.StartSelection(start);
        SelectionBox?.UpdateSelection(start);
    }

    private void UpdateCommentDraw(Point point) => SelectionBox?.UpdateSelection(point);

    private void FinishCommentDraw()
    {
        var rect = SelectionBox?.GetSelectionRect() ?? Rect.Empty;
        SelectionBox?.EndSelection();
        _isCommentDrawing = false;
        if (rect.Width >= CommentMinimumSize && rect.Height >= CommentMinimumSize) CreateComment(rect);
        // 原件绘制完自动退出绘制模式（ItemsPage.cs:639）。
        if (_viewModel is not null) _viewModel.IsCommentDrawArmed = false;
    }

    private void CreateComment(Rect rect)
    {
        if (!CanEditCanvas) return;
        try
        {
            var created = CurrentWorkflowTab?.DocumentCanvas?.AddComment(rect.X, rect.Y, rect.Width, rect.Height);
            if (created is not null) _viewModel?.AddLog($"已添加注释「{created.Name}」，双击可编辑。");
        }
        catch (Exception error) { _viewModel?.AddLog("添加注释未完成：" + error.Message); }
    }

    /// <summary>原件 DiagramPage.xaml.cs:291-310：工具栏置顶/置底作用于全部注释。</summary>
    internal void RaiseAllComments() => SetAllCommentsLayer(1);
    internal void LowerAllComments() => SetAllCommentsLayer(0);

    private void SetAllCommentsLayer(int layer)
    {
        if (!CanEditCanvas) return;
        try { CurrentWorkflowTab?.DocumentCanvas?.SetAllCommentsLayer(layer); }
        catch (Exception error) { _viewModel?.AddLog("注释层级未保存：" + error.Message); }
    }

    /// <summary>原件 DiagramPage.xaml.cs:282-289：清空注释先确认，再删全部批注。</summary>
    internal void ClearComments()
    {
        if (!CanEditCanvas) return;
        var canvas = CurrentWorkflowTab?.DocumentCanvas;
        if (canvas is null || canvas.Comments.Count == 0) return;
        var owner = Window.GetWindow(this);
        var answer = owner is null
            ? MessageBox.Show("确定清空所有注释信息吗？", "清空注释", MessageBoxButton.YesNo, MessageBoxImage.Question)
            : MessageBox.Show(owner, "确定清空所有注释信息吗？", "清空注释", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        try { canvas.ClearComments(); }
        catch (Exception error) { _viewModel?.AddLog("清空注释未完成：" + error.Message); }
    }

    private void Comment_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: CanvasCommentProjection comment } element) return;
        if (e.ClickCount == 2)
        {
            BeginCommentEdit(element, comment);
            e.Handled = true;
            return;
        }
        if (!CanEditCanvas) return;
        _focusedComment = comment;
        element.Focus();
        _commentDrag = comment; _commentDragElement = element;
        _commentDragStart = e.GetPosition(WorkflowCanvas);
        _commentDragOffset = new TranslateTransform();
        element.RenderTransform = _commentDragOffset;
        element.CaptureMouse();
        e.Handled = true;
    }

    private void Comment_MouseMove(object sender, MouseEventArgs e)
    {
        if (_commentDrag is null || _commentDragElement is null || _commentDragOffset is null ||
            e.LeftButton != MouseButtonState.Pressed) return;
        var point = e.GetPosition(WorkflowCanvas);
        var x = Math.Max(0, _commentDrag.X + (point.X - _commentDragStart.X));
        var y = Math.Max(0, _commentDrag.Y + (point.Y - _commentDragStart.Y));
        // 拖动期间只移动视觉偏移，松手才提交到方案（可撤销）；坐标绑定仍以模型为准。
        _commentDragOffset.X = x - _commentDrag.X;
        _commentDragOffset.Y = y - _commentDrag.Y;
        e.Handled = true;
    }

    private void Comment_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_commentDrag is null) return;
        var comment = _commentDrag; var element = _commentDragElement; var offset = _commentDragOffset;
        _commentDrag = null; _commentDragElement = null; _commentDragOffset = null;
        element?.ReleaseMouseCapture();
        if (element is null || offset is null || CurrentWorkflowTab?.DocumentCanvas is not { } canvas) return;
        if (element.RenderTransform == offset) element.RenderTransform = Transform.Identity;
        var x = Math.Max(0, comment.X + offset.X);
        var y = Math.Max(0, comment.Y + offset.Y);
        if (Math.Abs(x - comment.X) < 0.5 && Math.Abs(y - comment.Y) < 0.5) { RefreshCommentLayout(); e.Handled = true; return; }
        try { canvas.MoveComment(comment, x, y); }
        catch (Exception error) { _viewModel?.AddLog("注释移动未完成：" + error.Message); RefreshCommentLayout(); }
        e.Handled = true;
    }

    /// <summary>原件 commentboxstyle.xaml:61-68：右键为置顶/置底/删除。</summary>
    private void Comment_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: CanvasCommentProjection comment } element) return;
        _focusedComment = comment;
        element.Focus();
        var menu = new ContextMenu();
        void Add(string header, Action action)
        {
            var item = new MenuItem { Header = header, IsEnabled = CanEditCanvas };
            item.Click += (_, _) => { try { action(); } catch (Exception error) { _viewModel?.AddLog($"注释{header}未完成：{error.Message}"); } };
            menu.Items.Add(item);
        }
        Add("置顶", () => CurrentWorkflowTab?.DocumentCanvas?.SetCommentLayer(comment, 1));
        Add("置底", () => CurrentWorkflowTab?.DocumentCanvas?.SetCommentLayer(comment, 0));
        menu.Items.Add(new Separator());
        Add("删除", () => DeleteComment(comment));
        menu.PlacementTarget = element;
        menu.IsOpen = true;
        e.Handled = true;
    }

    private void DeleteComment(CanvasCommentProjection comment)
    {
        _focusedComment = null;
        CurrentWorkflowTab?.DocumentCanvas?.DeleteComment(comment);
    }

    /// <summary>原件 commentboxstyle.xaml:90：注释框获得键盘焦点后 Delete 键删除自身。</summary>
    internal bool TryDeleteFocusedComment()
    {
        if (_focusedComment is null) return false;
        var comment = _focusedComment;
        if (!CanEditCanvas) return false;
        DeleteComment(comment);
        return true;
    }

    /// <summary>点击空白或换选中时清掉注释键盘焦点，避免 Delete 键误删。</summary>
    private void ClearFocusedComment() => _focusedComment = null;

    private void BeginCommentEdit(FrameworkElement element, CanvasCommentProjection comment)
    {
        if (!CanEditCanvas) return;
        _focusedComment = comment;
        // 原件 CommentBox.cs:152-155：进入编辑时默认文案视为空。
        comment.EditBuffer = comment.Text == DocumentCanvasProjection.DefaultCommentText ? string.Empty : comment.Text;
        comment.IsEditing = true;
        element.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            if (FindDescendant<TextBox>(element) is { } box) { box.Focus(); box.SelectAll(); }
        }));
    }

    private void CommentEdit_KeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not TextBox { DataContext: CanvasCommentProjection comment } box) return;
        // 原件文本框 AcceptsReturn=True：Enter 是换行，不是提交。
        if (e.Key != Key.Escape) return;
        comment.EditBuffer = comment.Text;
        comment.IsEditing = false;
        RefreshCommentLayout();
        e.Handled = true;
    }

    private void CommentEdit_LostFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox { DataContext: CanvasCommentProjection comment } && comment.IsEditing) CommitCommentEdit(comment);
    }

    private void CommitCommentEdit(CanvasCommentProjection comment)
    {
        comment.IsEditing = false;
        var text = comment.EditBuffer;
        if (text == comment.Text) { RefreshCommentLayout(); return; }
        try { CurrentWorkflowTab?.DocumentCanvas?.SetCommentText(comment, text); }
        catch (Exception error) { _viewModel?.AddLog("注释文本未保存：" + error.Message); }
        RefreshCommentLayout();
    }

    private void CommentResize_DragStarted(object sender, DragStartedEventArgs e)
    {
        if (sender is not Thumb { Tag: string direction } thumb || !CanEditCanvas) return;
        if (FindAncestor<Border>(thumb) is not { DataContext: CanvasCommentProjection comment } border) return;
        _focusedComment = comment;
        var offset = new TranslateTransform();
        border.RenderTransform = offset;
        _commentResize = new CommentResizeSession(comment, border, direction, offset,
            comment.X, comment.Y, comment.Width, comment.Height);
    }

    private void CommentResize_DragDelta(object sender, DragDeltaEventArgs e)
    {
        if (_commentResize is not { } session) return;
        var border = session.Border;
        if (session.Direction.Contains('W')) { session.X += e.HorizontalChange; session.Width -= e.HorizontalChange; }
        if (session.Direction.Contains('E')) session.Width += e.HorizontalChange;
        if (session.Direction.Contains('N')) { session.Y += e.VerticalChange; session.Height -= e.VerticalChange; }
        if (session.Direction.Contains('S')) session.Height += e.VerticalChange;
        if (session.Width < CommentMinimumSize)
        {
            if (session.Direction.Contains('W')) session.X -= session.Width - CommentMinimumSize;
            session.Width = CommentMinimumSize;
        }
        if (session.Height < CommentMinimumSize)
        {
            if (session.Direction.Contains('N')) session.Y -= session.Height - CommentMinimumSize;
            session.Height = CommentMinimumSize;
        }
        session.X = Math.Max(0, session.X); session.Y = Math.Max(0, session.Y);
        session.Offset.X = session.X - session.StartX; session.Offset.Y = session.Y - session.StartY;
        border.SetCurrentValue(FrameworkElement.WidthProperty, session.Width);
        border.SetCurrentValue(FrameworkElement.HeightProperty, session.Height);
        e.Handled = true;
    }

    private void CommentResize_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        var session = _commentResize; _commentResize = null;
        if (session is null) return;
        session.Border.RenderTransform = Transform.Identity;
        RefreshCommentLayout();
        if (!CanEditCanvas) return;
        if (Math.Abs(session.Width - session.StartWidth) < 0.5 && Math.Abs(session.Height - session.StartHeight) < 0.5 &&
            Math.Abs(session.X - session.StartX) < 0.5 && Math.Abs(session.Y - session.StartY) < 0.5) return;
        try { CurrentWorkflowTab?.DocumentCanvas?.ResizeComment(session.Comment, session.X, session.Y, session.Width, session.Height); }
        catch (Exception error) { _viewModel?.AddLog("注释缩放未完成：" + error.Message); RefreshCommentLayout(); }
    }

    /// <summary>提交失败、拖动或缩放取消时把视觉位置与尺寸退回模型值。</summary>
    private void RefreshCommentLayout()
    {
        if (CurrentWorkflowTab?.DocumentCanvas is not { } canvas) return;
        foreach (var comment in canvas.Comments)
        {
            if (CommentItemsContainer(comment) is not { } container) continue;
            WpfCanvas.SetLeft(container, comment.X);
            WpfCanvas.SetTop(container, comment.Y);
            if (FindDescendant<Border>(container) is not { DataContext: CanvasCommentProjection } border) continue;
            border.RenderTransform = Transform.Identity;
            border.SetCurrentValue(FrameworkElement.WidthProperty, comment.Width);
            border.SetCurrentValue(FrameworkElement.HeightProperty, comment.Height);
        }
    }

    private FrameworkElement? CommentItemsContainer(CanvasCommentProjection comment)
    {
        foreach (var item in CanvasComments().Items)
        {
            if (ReferenceEquals(item, comment) &&
                CanvasComments().ItemContainerGenerator.ContainerFromItem(item) is FrameworkElement element)
                return element;
        }
        return null;
    }

    private ItemsControl CanvasComments() => (ItemsControl)FindName("CanvasCommentItems")!;

    private static T? FindAncestor<T>(DependencyObject start) where T : DependencyObject
    {
        for (var current = VisualTreeHelper.GetParent(start); current is not null; current = VisualTreeHelper.GetParent(current))
            if (current is T match) return match;
        return null;
    }

    private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            if (child is T match) return match;
            if (FindDescendant<T>(child) is { } nested) return nested;
        }
        return null;
    }

    /// <summary>注释框缩放会话（原件 commentboxstyle.xaml:58-90 的八个缩放手柄）。</summary>
    private sealed class CommentResizeSession
    {
        internal CommentResizeSession(CanvasCommentProjection comment, Border border, string direction,
            TranslateTransform offset, double x, double y, double width, double height)
        {
            Comment = comment; Border = border; Direction = direction; Offset = offset;
            StartX = x; StartY = y; StartWidth = width; StartHeight = height;
            X = x; Y = y; Width = width; Height = height;
        }
        internal CanvasCommentProjection Comment { get; }
        internal Border Border { get; }
        internal string Direction { get; }
        internal TranslateTransform Offset { get; }
        internal double StartX { get; }
        internal double StartY { get; }
        internal double StartWidth { get; }
        internal double StartHeight { get; }
        internal double X { get; set; }
        internal double Y { get; set; }
        internal double Width { get; set; }
        internal double Height { get; set; }
    }
}
