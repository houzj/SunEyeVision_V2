using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.UI.Services.Editing;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 真实节点会话的参数页探针：打开工具的调试窗口，枚举页签/行，并执行真实编辑。
/// 参数页的“能用”只能这样验——结构断言证明不了控件点得动（宿主写入链的异常会被转成行级红框）。
/// 用法见 <c>DivideImageParameterInteractionTests</c>。
/// </summary>
internal static class ParameterPageProbe
{
    public static void WithParameters(string toolType, Action<ProbeSession> body,
        Action<DocumentUiFixture>? configure = null)
    {
        if (System.Windows.Application.Current is null) SunEyeVision.TestShared.WpfTestDispatcher.RequireHiddenDesktop();
        UiRuntime.Run(() =>
        {
            using var fixture = new DocumentUiFixture();
            var node = fixture.Add(toolType, 320, 240);
            configure?.Invoke(fixture);
            fixture.Main.SelectedNode = node;
            fixture.Main.OpenDebugWindowCommand.Execute(node);
            UiRuntime.Pump();
            var window = System.Windows.Application.Current.Windows.OfType<RuntimeToolEditorWindow>().SingleOrDefault()
                ?? throw new InvalidOperationException(
                    $"{toolType} 调试窗口未创建；状态={fixture.Main.StatusText}");
            try
            {
                UiRuntime.AwaitEditorReady(window);
                using var session = new ProbeSession(window);
                session.Reload();
                body(session);
            }
            finally { window.Close(); }
        });
    }
}

/// <summary>一次参数页探针会话；行集合在每次真实编辑后重新读取。</summary>
internal sealed class ProbeSession : IDisposable
{
    private DeclaredFieldRow[] _rows = Array.Empty<DeclaredFieldRow>();

    internal ProbeSession(RuntimeToolEditorWindow window) => Window = window;

    public RuntimeToolEditorWindow Window { get; }

    public IReadOnlyList<string> TabHeaders { get; private set; } = Array.Empty<string>();

    public IReadOnlyList<DeclaredFieldRow> Rows => _rows;

    /// <summary>重新布局并重读页签与行（编辑后必须调用）。</summary>
    public void Reload()
    {
        Window.UpdateLayout();
        UiRuntime.Pump();
        // 原厂页签壳用 ItemsSource 绑定桥接项，Items 里是 ParamTabHostItem 而不是 TabItem 容器。
        TabHeaders = UiRuntime.Visuals<TabControl>(Window.Editor).First()
            .Items.Cast<object>()
            .Select(item => item switch
            {
                SunEyeVision.Plugin.Wpf.Fields.ParamTabHostItem host => host.NameA,
                TabItem container => container.Header?.ToString() ?? "",
                _ => item?.ToString() ?? ""
            })
            .ToArray();
        _rows = UiRuntime.Visuals<DeclaredFieldRow>(Window.Editor).ToArray();
    }

    /// <summary>切到指定页签并重新读取（懒构建页在此物化）。</summary>
    public void SelectPage(int index)
    {
        var tabs = UiRuntime.Visuals<TabControl>(Window.Editor).First();
        tabs.SelectedIndex = index;
        Reload();
    }

    public DeclaredFieldRow Row(string fieldId)
        => _rows.SingleOrDefault(row => row.FieldId == fieldId)
           ?? throw new InvalidOperationException($"参数页没有字段 {fieldId}；现有：{string.Join(",", _rows.Select(row => row.FieldId))}");

    /// <summary>对一行执行真实编辑并重新读取；返回该行登记的错误文本（成功为空）。</summary>
    public string TrySet(string fieldId, object value)
    {
        var row = Row(fieldId);
        bool accepted;
        try { accepted = row.TrySetConstant(value); }
        catch (Exception error) { return error.GetType().Name + ":" + error.Message; }
        Reload();
        var error2 = Row(fieldId).Error;
        if (!accepted && error2.Length == 0) return "编辑未被接受（宿主未给出原因）";
        return error2;
    }

    /// <summary>断言一次编辑被接受（值落库且没有行错误）。</summary>
    public void AssertEditAccepted(string fieldId, object value)
    {
        var error = TrySet(fieldId, value);
        Assert.True(error.Length == 0, $"{fieldId} 编辑被拒绝：{error}");
    }

    public void Dispose() { }
}
