using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;
using SunEyeVision.Plugin.Wpf.Native.Shell.User;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂 <c>VisionMaster.App</c>（<c>App.cs</c>）的整类翻译件。
///
/// 迁移约定：
/// 1. 类/方法/字段名与原厂一致（<c>OnStartup</c>、<c>ShowMainWindow</c>、<c>EnableTimerGC</c>、
///    <c>mWaitEvent</c>、<c>mWaitEventBefore</c>、<c>_subThreadException</c>），便于逐行对照；
/// 2. 启动顺序、线程模型、同步事件、加载页只创建不显示，全部保留原厂形态；
/// 3. 依赖替换：原厂 <c>Program.*</c> → 本方 <c>ProgramHostSeam.Program.*</c>，视图 → 本方迁移视图；
/// 4. 本方需要插入初始化（插件准入/HALCON/服务）时，override 三个虚方法，不在宿主里重写启动流程；
/// 5. 原厂不存在于本平台的依赖（<c>IsCancelClose</c>、<c>IsShowProgressMask</c> 绑定、授权提醒、
///    <c>IUnRedoService</c>、前端 UI）按"缺失即显式"处理：能跳过的记日志，语义必需的抛异常。
/// </summary>
public class AppBoot : IDisposable
{
    public string[] args = Array.Empty<string>();

    private static DispatcherTimer? dispatcherTimer;

    private readonly AutoResetEvent mWaitEvent = new(false);

    private readonly AutoResetEvent mWaitEventBefore = new(false);

    private Exception? _subThreadException;

    private WelcomeDialog? _splash;

    private readonly Application _app;

    public AppBoot(Application app)
    {
        _app = app;
        CultureInfo currentCulture = CultureInfo.CurrentCulture;
        LogHelper.Info($"CurrentSystemLanguage: {currentCulture.Name}");
        if (!currentCulture.Name.StartsWith("zh"))
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
            LogHelper.Info($"The program's global culture environment is set to: {Thread.CurrentThread.CurrentCulture.Name}");
        }

        _app.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        EnableTimerGC();
    }

    /// <summary>原厂 <c>App.EnableTimerGC</c>。</summary>
    public static void EnableTimerGC()
    {
        try
        {
            if (!Convert.ToBoolean(ConfigurationHelper.GetConfig("IsStartTimerGC")))
            {
                return;
            }

            dispatcherTimer = new DispatcherTimer
            {
                Interval = new TimeSpan(0, 0, 0, 5, 0)
            };
            dispatcherTimer.Tick += (_, _) =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            };
            dispatcherTimer.Start();
        }
        catch (Exception ex)
        {
            LogHelper.Info("EnableTimerGC 失败：" + ex.Message);
        }
    }

    /// <summary>
    /// 原厂 <c>App.OnStartup</c>（<c>App.cs:92-231</c>）逐段翻译。
    /// 三个虚方法对应原厂的三处调用点，宿主在此注入本方初始化，不重写顺序。
    /// </summary>
    /// <summary>入口：等价原厂 <c>App.OnStartup</c>。宿主在自身 OnStartup 中调用。</summary>
    public void Run(StartupEventArgs e)
    {
        Step("run-begin");
        Program.SetArguments(e.Args);
        args = e.Args;

        // 原厂 App.cs:96-117：ShowEnable 为真 → 后台 STA 线程显示闪屏，主流程完成后由 mWaitEvent 关闭。
        WelcomeDialog? animatedSplashScreenWindow = null;
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("ShowEnable")))
        {
            Thread thread = new(() =>
            {
                LogHelper.Info("WelcomeDialog----begin");
                animatedSplashScreenWindow = new WelcomeDialog();
                _splash = animatedSplashScreenWindow;
                animatedSplashScreenWindow.Show();
                // 原厂写法是 Show() → mWaitEvent.WaitOne() → Dispatcher.InvokeShutdown()。
                // 纯 WPF 下该线程没有消息循环，InvokeShutdown 只是排队不执行，且 Set() 可能早于窗口创建（竞态）。
                // 这里补两件 WPF 必需的事：跑起消息循环 + 用定时器轮询信号，关闭后退出循环。
                Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
                DispatcherTimer? closeWatch = null;
                closeWatch = new DispatcherTimer(
                    TimeSpan.FromMilliseconds(50),
                    DispatcherPriority.Background,
                    (_, _) =>
                    {
                        if (!mWaitEvent.WaitOne(0))
                        {
                            return;
                        }

                        closeWatch?.Stop();
                        _splash = null;
                        animatedSplashScreenWindow.Close();
                        animatedSplashScreenWindow = null;
                        dispatcher.InvokeShutdown();
                    },
                    dispatcher);
                closeWatch.Start();
                Dispatcher.Run();
                LogHelper.Info("WelcomeDialog----closed");
                LogHelper.Info("WelcomeDialog----end");
            })
            {
                IsBackground = true
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        // 原厂 App.cs:118-137：后台最高优先级线程执行 BeforeStartPart。
        Thread thread2 = new(() =>
        {
            try
            {
                LogHelper.Info("BeforeStartPart-----begin");
                Step("before-BeforeStartPart");
                OnBeforeStartPart();
                Step("after-BeforeStartPart");
                LogHelper.Info("BeforeStartPart-----end");
            }
            catch (Exception subThreadException)
            {
                _subThreadException = subThreadException;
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
        thread2.SetApartmentState(ApartmentState.STA);
        thread2.Start();

        // 原厂 App.cs:145-158：主线程 BeforeStartMian + 加载页（只创建，不显示）。
        PreLoadPage? preLoadPage = null;
        try
        {
            LogHelper.Info("Main-----begin");
            Step("before-BeforeStartMian");
            OnBeforeStartMian();
            Step("after-BeforeStartMian");
            LogHelper.Info("PreLoadPage-----begin");
            preLoadPage = new PreLoadPage();
            LogHelper.Info("PreLoadPage-----end");
            LogHelper.Info("初始化完成");
        }
        catch (Exception ex)
        {
            DoneException(ex);
        }

        // 原厂 App.cs:159-169
        Step("wait-before");
        mWaitEventBefore.WaitOne();
        Step("wait-after");
        LogHelper.Info("初始化完成---线程前---waitone后");
        if (_subThreadException != null)
        {
            DoneException(_subThreadException);
        }

        mWaitEvent.Set();
        LogHelper.Info("thread----start后---AppAfterStart前");
        Step("before-AppAfterStart");
        OnAppAfterStart();
        Step("after-AppAfterStart");
        LogHelper.Info("thread----start后---AppAfterStart后");

        // 原厂 App.cs:171-183：登录用户与前端开关决定界面形态。
        var loginUser = CodeManager.GetInstance().GetLoginUser();
        LogHelper.Info("GetLoginUser后");
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("FrontendFirst")))
        {
            ShowFrontendUI();
        }
        else
        {
            LogHelper.Info("ShowMainWindow------begin");
            Step("before-ShowMainWindow");
            ShowMainWindow();
            Step("after-ShowMainWindow");
            LogHelper.Info("ShowMainWindow------end");
        }

        LogHelper.Info("MainWindow----display---end");

        // 原厂 App.cs:187-195：最近方案恢复。
        OnRestoreRecentSolution();

        // 原厂 App.cs:196-212：授权提醒（原厂在此起线程判断并弹框）。
        OnLicenseRemind();

        // 原厂 App.cs:213-217：IUnRedoService 由外部 dll 注入；本平台未提供实现，显式记录。
        LogHelper.Info("IUnRedoService 注入：本平台未提供实现（原厂 App.cs:213-217），跳过");

        // 原厂 App.cs:218-231：标题绑定与窗口最大化/全屏。
        ApplyWindowPresentation();
    }

    // ---------- 三处注入点（宿主 override，不重写顺序） ----------

    private static void Step(string text)
    {
        try
        {
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-appboot2-steps.txt"),
                DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
        }
        catch
        {
        }
    }

    /// <summary>原厂 <c>Program.BeforeStartPart()</c> 的注入点（后台最高优先级线程）。未注入时走原厂实现。</summary>
    public Action? BeforeStartPartHook { get; set; }

    /// <summary>原厂 <c>Program.BeforeStartMian()</c> 的注入点（主线程）。未注入时走原厂实现。</summary>
    public Action? BeforeStartMianHook { get; set; }

    /// <summary>原厂 <c>Program.AppAfterStart()</c> 的注入点。未注入时走原厂实现。</summary>
    public Action? AppAfterStartHook { get; set; }

    private void OnBeforeStartPart() => (BeforeStartPartHook ?? Program.BeforeStartPart)();

    private void OnBeforeStartMian() => (BeforeStartMianHook ?? Program.BeforeStartMian)();

    private void OnAppAfterStart() => (AppAfterStartHook ?? Program.AppAfterStart)();

    /// <summary>原厂 <c>App.cs:187-195</c>：最近方案恢复。</summary>
    protected virtual void OnRestoreRecentSolution()
    {
        LogHelper.Info("最近方案启动恢复：本平台由方案管理器流程处理（原厂 App.cs:187-195）");
    }

    /// <summary>原厂 <c>App.cs:196-212</c>：授权到期提醒。</summary>
    protected virtual void OnLicenseRemind()
    {
        LogHelper.Info("授权到期提醒：本平台授权为占位实现（原厂 App.cs:196-212）");
    }

    /// <summary>原厂 <c>App.ShowFrontendUI</c>（<c>App.cs:233-247</c>）：HMI 前端，本平台未迁移。</summary>
    protected virtual void ShowFrontendUI()
    {
        throw new NotSupportedException("FrontendFirst=True 需要前端 UI（原厂 FrontendUI），本平台尚未迁移该模块。");
    }

    /// <summary>
    /// 原厂 <c>App.ShowMainWindow</c>（<c>App.cs:354-366</c>）。
    ///
    /// 迁移适配：
    /// - 主窗由宿主通过 <see cref="Program.ShowMainWindowHandler"/> 提供（本方主窗创建在 UI 层）；
    /// - 原厂的主窗进度遮罩绑定（<c>IsShowProgressMask</c>/<c>MaskMessage</c>）在本方主窗上不存在，
    ///   本方以 <c>UpdateSolutionLoadingOverlay</c> 承担，故不绑定；
    /// - <c>ConfigZoomIndex</c>/<c>RecoverMainWindowState</c> 在本方位于 <c>MainWindowData</c>。
    /// </summary>
    internal void ShowMainWindow()
    {
        Program.ShowMainWindow();

        MainWindowData? data = Program.MainData;
        Window? window = _app.MainWindow;
        if (data == null || window == null)
        {
            return;
        }

        _ = data.ConfigZoomIndex;
        data.RecoverMainWindowState(window);
    }

    internal void RemoveMainWindowClosingHandle()
    {
        if (_app.MainWindow != null)
        {
            _app.MainWindow.Closing -= MainWindow_Closing;
        }
    }

    internal void AddMainWindowClosingHandle()
    {
        if (_app.MainWindow != null)
        {
            _app.MainWindow.Closing -= MainWindow_Closing;
            _app.MainWindow.Closing += MainWindow_Closing;
        }
    }

    /// <summary>原厂 <c>App.MainWindow_Closing</c>；<c>Program.IsCancelClose</c> 本平台无对应，按不拦截处理。</summary>
    private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        LogHelper.Info("Main Window close.");
        if (!e.Cancel)
        {
            LogHelper.Info("Window close process start.");
            Ioc.Get<IApplicationOperation>()?.Dispose();
            LogHelper.Info("Window close process end.");
        }
    }

    private void ApplyWindowPresentation()
    {
        Window? mainWindow = _app.MainWindow;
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

    /// <summary>原厂 <c>App.DoneException</c>：启动异常收尾。授权分支本平台无对应，直接记录并关闭。</summary>
    private void DoneException(Exception ex)
    {
        LogHelper.objLog?.Error("启动失败:" + ex.Message);
        LogHelper.Info("启动失败：" + ex);
        _app.Shutdown(-1);
    }

    /// <summary>原厂 <c>App.DeEventWait</c>：释放两个同步事件。</summary>
    public void Dispose()
    {
        mWaitEvent.Dispose();
        mWaitEventBefore.Dispose();
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("DispatcherUnhandledException:" + e.Exception);
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("UnhandledException:" + e.ExceptionObject);
    }

    private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("UnobservedTaskException:" + e.Exception);
    }
}
