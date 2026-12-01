using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;
using SunEyeVision.Plugin.Wpf.Native.Shell.User;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Log;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂 <c>VisionMaster.App</c>（<c>App.cs</c>，565 行）的启动编排迁移件。
///
/// 迁移原则（与对标规则一致）：
/// 1. **结构照抄**：<c>OnStartup</c> 的线程、两个同步事件、闪屏关闭时机、加载页只创建不显示，全部保留原厂形态；
/// 2. **只换依赖**：原厂 <c>Program.*</c> → 本方 <c>ProgramHostSeam.Program.*</c>，视图 → 本方迁移视图；
/// 3. **未迁项显式标注**：授权提醒、<c>IUnRedoService</c> 注入、前端 UI（<c>FrontendFirst</c>）在本平台无对应实现，
///    这里记录日志后跳过，不伪造行为（见各处 <c>原厂未迁</c> 注释）。
///
/// 宿主（<c>src/UI/App.xaml.cs</c>）只负责：构造该对象、注入本方准入/服务初始化钩子、调用 <see cref="Run"/>。
/// </summary>
public sealed class AppBoot
{
    private readonly AutoResetEvent mWaitEvent = new(false);
    private readonly AutoResetEvent mWaitEventBefore = new(false);
    private Exception? _subThreadException;
    private DispatcherTimer? _gcTimer;

    /// <summary>启动参数（原厂 <c>App.args</c>）。</summary>
    public string[] Args { get; set; } = Array.Empty<string>();

    /// <summary>
    /// 原厂 <c>Program.BeforeStartPart</c> 的替代实现（后台最高优先级线程执行）。
    /// 宿主在此注入本方插件/HALCON 准入，注入后**不再**调用默认实现。
    /// </summary>
    public Action? BeforeStartPartHook { get; set; }

    /// <summary>
    /// 原厂 <c>Program.BeforeStartMian</c> 的替代实现（主线程执行）。
    /// </summary>
    public Action? BeforeStartMianHook { get; set; }

    /// <summary>
    /// 迁移件入口：等价原厂 <c>App.OnStartup</c>（<c>App.cs:92-231</c>）。
    /// 返回后主窗已显示（或被引导页替代）。
    /// </summary>
    public void Run()
    {
        Step("begin");
        Program.SetArguments(Args);

        // 原厂 App.cs:96-117：ShowEnable 为真时，另起 STA 线程显示闪屏，主流程完成后由 mWaitEvent 关闭。
        WelcomeDialog? splash = null;
        Thread? splashThread = null;
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("ShowEnable")))
        {
            splashThread = new Thread(() =>
            {
                LogHelper.Info("WelcomeDialog----begin");
                splash = new WelcomeDialog();
                splash.Show();
                mWaitEvent.WaitOne();
                splash.Dispatcher.InvokeShutdown();
                splash = null;
                LogHelper.Info("WelcomeDialog----end");
            })
            {
                IsBackground = true
            };
            splashThread.SetApartmentState(ApartmentState.STA);
            splashThread.Start();
            Step("splash-thread-started");
        }

        // 原厂 App.cs:118-137：后台最高优先级线程执行 BeforeStartPart，完成后 mWaitEventBefore.Set()。
        Exception? subThreadException = null;
        Thread partThread = new(() =>
        {
            try
            {
                LogHelper.Info("BeforeStartPart-----begin");
                (BeforeStartPartHook ?? Program.BeforeStartPart)();
                LogHelper.Info("BeforeStartPart-----end");
            }
            catch (Exception ex)
            {
                subThreadException = ex;
            }
            finally
            {
                mWaitEventBefore.Set();
            }
        })
        {
            IsBackground = true,
            Priority = ThreadPriority.Highest
        };
        partThread.SetApartmentState(ApartmentState.STA);
        partThread.Start();
        Step("part-thread-started");

        // 原厂 App.cs:145-158：主线程 BeforeStartMian + 加载页（只创建，不显示）。
        PreLoadPage? preLoad = null;
        try
        {
            LogHelper.Info("Main-----begin");
            Step("before-BeforeStartMian");
            (BeforeStartMianHook ?? Program.BeforeStartMian)();
            Step("after-BeforeStartMian");
            LogHelper.Info("PreLoadPage-----begin");
            preLoad = new PreLoadPage();
            LogHelper.Info("PreLoadPage-----end");
            LogHelper.Info("初始化完成");
        }
        catch (Exception ex)
        {
            _subThreadException = ex;
        }

        // 原厂 App.cs:159-169：等后台初始化完成，再关闭闪屏。
        Step("wait-before");
        mWaitEventBefore.WaitOne();
        Step("wait-after");
        LogHelper.Info("初始化完成---线程前---waitone后");
        if (_subThreadException != null)
        {
            throw new InvalidOperationException("启动初始化失败：" + _subThreadException.Message, _subThreadException);
        }

        mWaitEvent.Set();
        LogHelper.Info("thread----start后---AppAfterStart前");

        // 原厂 App.cs:170
        Step("before-AppAfterStart");
        Program.AppAfterStart();
        Step("after-AppAfterStart");
        LogHelper.Info("thread----start后---AppAfterStart后");

        // 原厂 App.cs:171-183：登录用户/前端开关决定主界面形态。
        var loginUser = CodeManager.GetInstance().GetLoginUser();
        LogHelper.Info($"GetLoginUser后：{loginUser}");
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("FrontendFirst")))
        {
            // 原厂未迁：FrontendUI（HMI 前端）在本平台无对应实现，显式失败而不是假装显示主窗。
            throw new NotSupportedException("启动配置 FrontendFirst=True 需要前端 UI（原厂 FrontendUI），本平台尚未迁移该模块。");
        }

        Step("before-ShowMainWindow");
        ShowMainWindow();
        Step("after-ShowMainWindow");

        // 原厂 App.cs:187-195：打开最近方案（本项目由宿主的目标方案流程处理，这里不重复实现）。
        // 原厂未迁：ProjectManager.OpenRecentSolutionInfo 的启动期恢复，见 TASK_BOARD P0-2 之后补齐。
        LogHelper.Info("最近方案启动恢复：未迁移（原厂 App.cs:187-195）");

        // 原厂 App.cs:196-212：授权提醒线程。本平台授权为占位实现（PlatformKernel.Protection），无到期提醒。
        LogHelper.Info("授权到期提醒：未迁移（原厂 App.cs:196-212）");

        // 原厂 App.cs:213-217：IUnRedoService 由外部 dll 注入；本平台未提供该实现，跳过并留痕。
        LogHelper.Info("IUnRedoService 注入：未迁移（原厂 App.cs:213-217）");

        // 原厂 App.cs:218-231：标题绑定与窗口最大化/全屏。
        ApplyWindowPresentation();
        LogHelper.Info("MainWindow----display---end");
    }

    private static void Step(string text)
    {
        try
        {
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-appboot-steps.txt"),
                DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
        }
        catch
        {
        }
    }

    /// <summary>原厂 <c>App.ShowMainWindow</c>（<c>App.cs:354-366</c>）：主窗由宿主创建并显示。</summary>
    private static void ShowMainWindow()
    {
        Program.ShowMainWindow();
    }

    /// <summary>
    /// 原厂 <c>App.cs:218-231</c>：<c>UpdateTitleBinding</c> + 按 <c>IsMaximizedForVM</c>/<c>IsFullScreenForVM</c> 调整窗口。
    /// </summary>
    private static void ApplyWindowPresentation()
    {
        Window? mainWindow = System.Windows.Application.Current?.MainWindow;
        if (mainWindow == null)
        {
            return;
        }

        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("IsMaximizedForVM"))
            && mainWindow.WindowState != WindowState.Maximized)
        {
            mainWindow.WindowState = WindowState.Maximized;
        }

        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("IsFullScreenForVM")))
        {
            mainWindow.Left = 0;
            mainWindow.Top = 0;
            mainWindow.Width = SystemParameters.PrimaryScreenWidth;
            mainWindow.Height = SystemParameters.PrimaryScreenHeight;
        }
    }

    /// <summary>原厂 <c>App.EnableTimerGC</c>：按配置开启定时 GC（默认关闭）。</summary>
    public void EnableTimerGC()
    {
        try
        {
            if (!Convert.ToBoolean(ConfigurationHelper.GetConfig("IsStartTimerGC")))
            {
                return;
            }

            _gcTimer = new DispatcherTimer { Interval = new TimeSpan(0, 0, 5) };
            _gcTimer.Tick += (_, _) =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            };
            _gcTimer.Start();
        }
        catch (Exception ex)
        {
            LogHelper.Info("EnableTimerGC 失败：" + ex.Message);
        }
    }

    /// <summary>原厂 <c>App.DeEventWait</c>：释放两个同步事件。</summary>
    public void Dispose()
    {
        mWaitEvent.Dispose();
        mWaitEventBefore.Dispose();
        _gcTimer?.Stop();
        _gcTimer = null;
    }
}
