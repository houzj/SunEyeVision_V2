using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using WpfCanvas = System.Windows.Controls.Canvas;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 画布批注交互。原件：<c>CommentBox</c>（拖动移动、双击编辑）+ <c>VmCommentDecorator</c>
/// （上移/下移/删除）+ <c>Delete</c> 键删除；字段与默认文案见 <c>CommentBox.cs:87/291-303</c>。
/// 所有修改都提交到方案会话，投影只读。
/// </summary>
public partial class WorkflowCanvasControl
{
    private CanvasCommentProjection? _commentDrag;
    private Point _commentDragStart;
    private double _commentOriginX, _commentOriginY;
    private FrameworkElement? _commentDragElement;

    /// <summary>
    /// 从画布右键“添加批注”创建默认尺寸批注。
    /// 说明：原件是“批注模式 + 框选创建”（ItemsPage.cs:630-641，最小 20x20），
    /// 本条用点击位置 + 默认尺寸代替框选，差异已记入台账待对齐。
    /// </summary>
    internal void AddCommentAt(Point point)
    {
        if (!CanEditCanvas) return;
        try
        {
            var created = CurrentWorkflowTab?.DocumentCanvas?.AddComment(Math.Max(0, point.X), Math.Max(0, point.Y), 180, 60);
            if (created is not null) _viewModel?.AddLog($"已添加批注「{created.Name}」，双击可编辑。");
        }
        catch (Exception error) { _viewModel?.AddLog("添加批注未完成：" + error.Message); }
    }

    private void CommentItems_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // 空白处按下交给画布自身处理（框选/平移），这里只处理批注内部。
        if (e.OriginalSource is not FrameworkElement { DataContext: CanvasCommentProjection }) return;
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
        _commentDrag = comment; _commentDragElement = element;
        _commentDragStart = e.GetPosition(WorkflowCanvas);
        _commentOriginX = comment.X; _commentOriginY = comment.Y;
        element.CaptureMouse();
        e.Handled = true;
    }

    private void Comment_MouseMove(object sender, MouseEventArgs e)
    {
        if (_commentDrag is null || _commentDragElement is null || e.LeftButton != MouseButtonState.Pressed) return;
        var point = e.GetPosition(WorkflowCanvas);
        var x = Math.Max(0, _commentOriginX + (point.X - _commentDragStart.X));
        var y = Math.Max(0, _commentOriginY + (point.Y - _commentDragStart.Y));
        // 拖动期间只移动视觉元素，松手才提交到方案（可撤销）。
        WpfCanvas.SetLeft(_commentDragElement, x);
        WpfCanvas.SetTop(_commentDragElement, y);
        e.Handled = true;
    }

    private void Comment_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_commentDrag is null) return;
        var comment = _commentDrag; var element = _commentDragElement;
        _commentDrag = null; _commentDragElement = null;
        element?.ReleaseMouseCapture();
        if (element is null || CurrentWorkflowTab?.DocumentCanvas is not { } canvas) return;
        var x = Math.Max(0, WpfCanvas.GetLeft(element));
        var y = Math.Max(0, WpfCanvas.GetTop(element));
        if (double.IsNaN(x) || double.IsNaN(y) || (x == comment.X && y == comment.Y)) { RefreshCommentLayout(); e.Handled = true; return; }
        try { canvas.MoveComment(comment, x, y); }
        catch (Exception error) { _viewModel?.AddLog("批注移动未完成：" + error.Message); RefreshCommentLayout(); }
        e.Handled = true;
    }

    private void Comment_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: CanvasCommentProjection comment }) return;
        var menu = new ContextMenu();
        void Add(string header, Action action)
        {
            var item = new MenuItem { Header = header };
            item.Click += (_, _) => { try { action(); } catch (Exception error) { _viewModel?.AddLog($"批注{header}未完成：{error.Message}"); } };
            menu.Items.Add(item);
        }
        Add("上移一层", () => CurrentWorkflowTab?.DocumentCanvas?.RaiseComment(comment));
        Add("下移一层", () => CurrentWorkflowTab?.DocumentCanvas?.LowerComment(comment));
        menu.Items.Add(new Separator());
        Add("删除", () => CurrentWorkflowTab?.DocumentCanvas?.DeleteComment(comment));
        menu.PlacementTarget = (FrameworkElement)sender;
        menu.IsOpen = true;
        e.Handled = true;
    }

    private void BeginCommentEdit(FrameworkElement element, CanvasCommentProjection comment)
    {
        if (!CanEditCanvas) return;
        comment.EditBuffer = comment.Text;
        comment.IsEditing = true;
        element.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
        {
            if (FindDescendant<TextBox>(element) is { } box) { box.Focus(); box.SelectAll(); }
        }));
    }

    private void CommentEdit_KeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not TextBox { DataContext: CanvasCommentProjection comment } box) return;
        if (e.Key == Key.Escape)
        {
            comment.EditBuffer = comment.Text;
            comment.IsEditing = false;
            RefreshCommentLayout();
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0)
        {
            CommitCommentEdit(comment);
            e.Handled = true;
        }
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
        catch (Exception error) { _viewModel?.AddLog("批注文本未保存：" + error.Message); }
        RefreshCommentLayout();
    }

    /// <summary>提交失败或拖动取消时把视觉位置退回模型值。</summary>
    private void RefreshCommentLayout()
    {
        if (CurrentWorkflowTab?.DocumentCanvas is not { } canvas) return;
        foreach (var comment in canvas.Comments)
        {
            if (CommentItemsContainer(comment) is { } element)
            {
                WpfCanvas.SetLeft(element, comment.X);
                WpfCanvas.SetTop(element, comment.Y);
            }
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
}
