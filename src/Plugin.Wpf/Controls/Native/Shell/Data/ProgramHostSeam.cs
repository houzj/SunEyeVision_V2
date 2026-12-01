using System;
using SunEyeVision.SourceCommon.Log;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;

/// <summary>
/// 原厂 <c>VisionMaster.Program</c> 的宿主接缝。
///
/// 原厂 Program 同时承担进程启动、单实例、命令行参数、授权、服务启动与主窗数据装配；
/// 本平台的对应职责分别归：宿主引导（src/UI）、加密/授权占位（PlatformKernel.Protection）、
/// 内核与插件加载。此处只保留主窗控制器层实际引用的成员，不重复实现宿主职责。
///
/// 未迁移范围：授权提醒、授权激活、CPU 配置、服务端启动等（主窗控制器层不引用，暂不提供）。
/// </summary>
internal static class Program
{
    /// <summary>主窗数据上下文（原厂 <c>Program.MainData</c>），由宿主在主窗装配时赋值。</summary>
    internal static MainWindowData MainData;

    /// <summary>品牌启动页提供者（原厂为 GuideWindow），由宿主注册；未注册时调用方直接失败。</summary>
    internal static Func<object> StartPageProvider;

    /// <summary>主窗显示入口（原厂 <c>App.ShowMainWindow</c>），由宿主注册。</summary>
    internal static Action ShowMainWindowHandler;

    /// <summary>原厂 <c>App.ShowMainWindow</c>：把主窗显示出来（宿主负责实例化与显示）。</summary>
    internal static void ShowMainWindow()
    {
        if (ShowMainWindowHandler == null)
        {
            throw new NotSupportedException("主窗显示未接入：宿主须先注册 Program.ShowMainWindowHandler。");
        }

        ShowMainWindowHandler();
    }

    private static string[] s_arguments = Array.Empty<string>();

    /// <summary>宿主传入的启动参数（原厂由 Main(string[] args) 保存）。</summary>
    internal static void SetArguments(string[] args)
    {
        s_arguments = args ?? Array.Empty<string>();
    }

    /// <summary>原厂 Program.IsSdkMode：命令行首参为 tcp:// 连接串时按 SDK 模式处理。</summary>
    internal static bool IsSdkMode()
    {
        return s_arguments.Length != 0 && s_arguments[0].Contains("tcp://", StringComparison.Ordinal);
    }

    /// <summary>
    /// 原厂 Program.SetAuthToolLanguage：设置独立授权工具的界面语言。
    /// 本平台授权走加密占位，无独立授权工具可设语言，此处只记录调用，不静默改行为。
    /// </summary>
    internal static void SetAuthToolLanguage(bool isChinese)
    {
        LogHelper.Info($"授权工具语言设置跳过：本平台无独立授权工具（isChinese={isChinese}）");
    }

    /// <summary>原厂 Program.WecPage：打开启动引导页；本平台使用自研品牌启动页。</summary>
    internal static object WecPage()
    {
        if (StartPageProvider == null)
        {
            throw new NotSupportedException("启动引导页未接入：宿主须先注册 Program.StartPageProvider。");
        }

        return StartPageProvider();
    }
}
