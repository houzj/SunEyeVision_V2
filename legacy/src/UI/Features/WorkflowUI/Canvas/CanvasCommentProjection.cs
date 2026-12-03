using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SunEyeVision.Domain.Workflows;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 画布批注的只读投影。一条批注对应原件一个 <c>CommentBox</c>
/// （字段见 <c>CommentBox.cs:291-303</c>：Name/Text/Width/Height/ZIndex/OriginPoint）。
/// 所有修改都回到方案会话提交，投影本身不持有编辑真值。
/// </summary>
public sealed class CanvasCommentProjection : INotifyPropertyChanged
{
    private WorkflowComment _definition;
    private bool _isEditing;
    private string _editBuffer;

    public CanvasCommentProjection(WorkflowComment definition)
    {
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
        _editBuffer = definition.Text;
    }

    public WorkflowComment Definition => _definition;
    public string Name => _definition.Name;
    public string Text => _definition.Text;
    public double X => _definition.X;
    public double Y => _definition.Y;
    public double Width => _definition.Width;
    public double Height => _definition.Height;
    public int ZIndex => _definition.ZIndex;

    /// <summary>原件 CommentBox.cs:368-380：层级 1 不透明、层级 0 半透明 0.3。</summary>
    public double LayerOpacity => _definition.ZIndex >= 1 ? 1.0 : 0.3;

    /// <summary>原件双击进入编辑（CommentSetting 的 IsEditComment）。</summary>
    public bool IsEditing
    {
        get => _isEditing;
        set => Set(ref _isEditing, value);
    }

    /// <summary>编辑中的草稿文本；提交时才回写方案。</summary>
    public string EditBuffer
    {
        get => _editBuffer;
        set => Set(ref _editBuffer, value ?? string.Empty);
    }

    internal void Rebind(WorkflowComment definition)
    {
        _definition = definition;
        if (!_isEditing) _editBuffer = definition.Text;
        Raise(nameof(Definition)); Raise(nameof(Text)); Raise(nameof(X)); Raise(nameof(Y));
        Raise(nameof(Width)); Raise(nameof(Height)); Raise(nameof(ZIndex)); Raise(nameof(LayerOpacity));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (Equals(field, value)) return;
        field = value;
        Raise(name);
    }

    private void Raise(string? name)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
