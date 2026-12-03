using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SunEyeVision.Tool.PixelCount.Wpf.Views;

/// <summary>
/// 原厂 <c>RangeConfigListPanel</c> 的命令条（decompiled/…/IMVSPixelCountModuVAControl.UI/RangeConfigListPanel.xaml:26-39）：
/// 标题「阈值范围」→ 区间行列表 → 底部一排「＋」（加一条）与「⊗」（删一条，DelEnable 才显示）。
/// 命令条自己不带草稿：条数由工具经宿主通道读写（<c>range.count</c>），
/// 可见区间行数由工具按条数切换槽位行显隐。
/// </summary>
public sealed class PixelCountRangeCommands : UserControl
{
    private readonly Func<long> _readCount;
    private readonly Action<long> _applyCount;
    private readonly Button _delete;
    private long _lastCount = -1;

    public PixelCountRangeCommands(Func<long> readCount, Action<long> applyCount)
    {
        _readCount = readCount ?? throw new ArgumentNullException(nameof(readCount));
        _applyCount = applyCount ?? throw new ArgumentNullException(nameof(applyCount));
        var add = IconButton("add_normal.png", new Thickness(7, 6, 0, 0), 20);
        add.Click += (_, _) => Step(1);
        AutomationProperties.SetName(add, "增加阈值区间");
        _delete = IconButton("delete_normal.png", new Thickness(4, 4, 0, 0), 24);
        _delete.Click += (_, _) => Step(-1);
        AutomationProperties.SetName(_delete, "删除阈值区间");
        var commands = new StackPanel { Orientation = Orientation.Horizontal };
        commands.Children.Add(add);
        commands.Children.Add(_delete);
        Content = new StackPanel { Margin = new Thickness(0, 4, 0, 4), Children = { commands } };
        Refresh();
    }

    private void Step(int delta)
    {
        var current = _readCount();
        var next = current + delta;
        // 原厂 DelEnable：只剩一条时删除按钮不可用（命令条自身不出错态）。
        if (next < 1) return;
        _applyCount(next);
        Refresh();
    }

    /// <summary>按当前条数刷新删除按钮可见性（原厂 DelEnable）。</summary>
    public void Refresh()
    {
        var count = _readCount();
        _lastCount = count;
        _delete.Visibility = count > 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 图标命令按钮：外观取自公共层 <c>IconCommandButtonStyle</c>，图标资源同样来自平台；
    /// 工具只决定“用哪个图标、放在哪”，不自绘按钮样式（原厂规则）。
    /// </summary>
    private static Button IconButton(string name, Thickness margin, double size) => new()
    {
        Style = Application.Current?.TryFindResource("IconCommandButtonStyle") as Style,
        Margin = margin,
        Width = size,
        Height = size,
        Content = new Image
        {
            Stretch = Stretch.None,
            Source = new BitmapImage(new Uri(
                $"/SunEyeVision.Plugin.Wpf;component/Themes/Assets/Native/Composition/ParameterPresentation/resources/{name}",
                UriKind.Relative))
        }
    };
}
