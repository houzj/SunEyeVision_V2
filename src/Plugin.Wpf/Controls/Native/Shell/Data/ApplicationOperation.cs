using System;
using System.Windows;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;

/// <summary>
/// 原厂 <c>ApplicationOperation</c> 接口 <see cref="IApplicationOperation"/> 的实现。
///
/// 取证状态：原厂实现类未在 <c>VM.Controls</c> / <c>VMControls.WPF</c> / <c>Apps.XmlUI</c> / <c>VM.PcUI</c>
/// 四个主要程序集中找到（接口在本方 <c>SourceContracts/IApplicationOperation.cs</c>，4 个成员）。
/// 此处按接口语义做最小实现：只维护"当前主窗"引用，供服务定位后统一替换/注销；
/// 若后续取得原厂实现，按证据补齐其余行为（不在此处臆造窗口管理逻辑）。
/// </summary>
internal sealed class ApplicationOperation : IApplicationOperation
{
    private Window? _mainWindow;
    private bool _disposed;

    public void RegisterMainWindow(Window win)
    {
        ArgumentNullException.ThrowIfNull(win);
        _mainWindow = win;
    }

    public void ReplaceMainWindow(Window newWindow)
    {
        ArgumentNullException.ThrowIfNull(newWindow);
        _mainWindow = newWindow;
    }

    public void UnRegisterMainWindow(Window win)
    {
        if (ReferenceEquals(_mainWindow, win))
        {
            _mainWindow = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _mainWindow = null;
    }
}
